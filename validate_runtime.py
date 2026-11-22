"""Validate registered Windows Forms applications using explicit optional runtime profiles."""
from pathlib import Path
import json, subprocess, re, shutil, concurrent.futures

root = Path(__file__).resolve().parent
harness = root / 'tooling/MigrationValidationSystem/bin/Release/net10.0-windows/MigrationValidationSystem.dll'


def output_for(parent, entry):
    output = parent / 'bin/Release' / entry.get('targetFramework', 'net10.0-windows')
    rid = entry.get('runtimeIdentifier')
    if rid:
        output = output / rid
    elif entry['name'] == 'RealEstateManagementSystem':
        output = output / 'win-x86'
    return output


def modes_for(entry):
    if entry.get('validationProfile') == 'practice':
        return ['resources', 'startup', '--practice-config', '--feature-tests']
    modes = ['resources', 'startup', '--database-config', '--dataset-xml', '--feature-tests']
    if entry['name'] == 'CafePointOfSaleSystem':
        modes += ['--ef-model']
    if entry['name'] == 'HumanResourceManagementSystem':
        modes += ['--sql-adapters', 'MainMenu', 'Emp_RPT', 'Pay_RPT']
    return modes


def startup_for(entry, source):
    if entry.get('startupForm'):
        return entry['startupForm']
    source = re.sub(r'//[^\n]*', '', source)
    match = re.search(r'Application.Run\(services.GetRequiredService<(\w+)>\(\)\)', source)
    if match is None:
        match = re.search(r'Application.Run\(new (\w+)\(', source)
    if match is None:
        raise ValueError('Missing explicit startupForm for ' + entry['name'])
    return entry['name'] + '.' + match[1]


def run(entry):
 project=root/entry['project'];out=output_for(project.parent,entry)
 dll=out/(entry['name']+'.dll');test=out/harness.name
 shutil.copy2(harness,test)
 config=out/(entry['name']+'.dll.config')
 if config.exists():shutil.copy2(config,out/(harness.name+'.config'))
 dotnet='C:/Program Files (x86)/dotnet/dotnet.exe' if entry['name']=='RealEstateManagementSystem' else 'dotnet'
 cmd=[dotnet,'exec','--runtimeconfig',str(out/(entry['name']+'.runtimeconfig.json')),'--depsfile',str(out/(entry['name']+'.deps.json')),str(test),str(dll)]
 logs=[];success=True
 modes=modes_for(entry)
 if entry.get('validationProfile')=='practice':logs.append('NOT APPLICABLE legacy typed datasets and external provider configuration')
 for mode in modes:
  call=cmd[:]
  if mode=='startup':
   call.append(startup_for(entry,(project.parent/'Program.cs').read_text()))
  elif mode.startswith('--'):call.append(mode)
  elif mode!='resources':call.append(entry['name']+'.'+mode)
  try:
   result=subprocess.run(call,capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=180 if entry.get('validationProfile')=='practice' else (60 if entry['name']=='RealEstateManagementSystem' and mode=='--feature-tests' else 25),cwd=out)
   logs.append(mode+'\n'+result.stdout+result.stderr);success=success and result.returncode==0
  except subprocess.TimeoutExpired:logs.append(mode+': TIMEOUT');success=False
 (root/'migration-logs'/(entry['name']+'-runtime.log')).write_text('\n'.join(logs),encoding='utf-8')
 print(entry['name']+': '+('PASS' if success else 'FAIL'),flush=True)
 test.unlink(missing_ok=True);(out/(harness.name+'.config')).unlink(missing_ok=True)
 return dict(name=entry['name'],success=success,skippedChecks=[line for line in '\n'.join(logs).splitlines() if line.startswith('SKIP ')])


def main():
    projects = json.loads((root / 'migration-projects.json').read_text())
    with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:
        results = list(pool.map(run, projects))
    (root / 'migration-logs/runtime-results.json').write_text(json.dumps(results, indent=2))
    return 0 if all(entry['success'] for entry in results) else 1


if __name__ == "__main__":
    raise SystemExit(main())

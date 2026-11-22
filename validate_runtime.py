from pathlib import Path
import json,subprocess,re,shutil,concurrent.futures
root=Path.cwd();harness=root/'tooling/MigrationValidationSystem/bin/Release/net10.0-windows/MigrationValidationSystem.dll'
projects=json.loads(Path('migration-projects.json').read_text())
def run(entry):
 project=root/entry['project'];out=project.parent/'bin/Release/net10.0-windows'
 if entry['name']=='RealEstateManagementSystem':out=out/'win-x86'
 dll=out/(entry['name']+'.dll');test=out/harness.name
 shutil.copy2(harness,test)
 config=out/(entry['name']+'.dll.config')
 if config.exists():shutil.copy2(config,out/(harness.name+'.config'))
 dotnet='C:/Program Files (x86)/dotnet/dotnet.exe' if entry['name']=='RealEstateManagementSystem' else 'dotnet'
 cmd=[dotnet,'exec','--runtimeconfig',str(out/(entry['name']+'.runtimeconfig.json')),'--depsfile',str(out/(entry['name']+'.deps.json')),str(test),str(dll)]
 logs=[];success=True
 modes=['resources','startup','--database-config','--dataset-xml','--feature-tests']
 if entry['name']=='CafePointOfSaleSystem':modes += ['--ef-model']
 if entry['name']=='HumanResourceManagementSystem':modes += ['--sql-adapters','MainMenu','Emp_RPT','Pay_RPT']
 for mode in modes:
  call=cmd[:]
  if mode=='startup':
   source=(project.parent/'Program.cs').read_text();source=re.sub(r'//[^\n]*','',source)
   match=re.search(r'Application.Run\(services.GetRequiredService<(\w+)>\(\)\)',source)
   form=match[1] if match else re.search(r'Application.Run\(new (\w+)\(',source)[1]
   call.append(entry['name']+'.'+form)
  elif mode.startswith('--'):call.append(mode)
  elif mode!='resources':call.append(entry['name']+'.'+mode)
  try:
   result=subprocess.run(call,capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=60 if entry['name']=='RealEstateManagementSystem' and mode=='--feature-tests' else 25,cwd=out)
   logs.append(mode+'\n'+result.stdout+result.stderr);success=success and result.returncode==0
  except subprocess.TimeoutExpired:logs.append(mode+': TIMEOUT');success=False
 (root/'migration-logs'/(entry['name']+'-runtime.log')).write_text('\n'.join(logs),encoding='utf-8')
 print(entry['name']+': '+('PASS' if success else 'FAIL'),flush=True)
 test.unlink(missing_ok=True);(out/(harness.name+'.config')).unlink(missing_ok=True)
 return dict(name=entry['name'],success=success,skippedChecks=[line for line in '\n'.join(logs).splitlines() if line.startswith('SKIP ')])
with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:results=list(pool.map(run,projects))
(root/'migration-logs/runtime-results.json').write_text(json.dumps(results,indent=2))

if not all(entry["success"] for entry in results): raise SystemExit(1)

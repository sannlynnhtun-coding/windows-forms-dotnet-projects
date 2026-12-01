"""Build all registered applications sequentially and return a failing exit code on failure."""
from pathlib import Path
import argparse
import json
import subprocess

root=Path(__file__).resolve().parent
parser=argparse.ArgumentParser()
parser.add_argument('--configuration',choices=['Debug','Release'],default='Release')
parser.add_argument('--solutions',action='store_true',help='Build each individual .slnx instead of its application project.')
parser.add_argument('--rebuild',action='store_true')
args=parser.parse_args()
projects=json.loads((root/'migration-projects.json').read_text())
logs=root/'migration-logs';logs.mkdir(exist_ok=True)
results=[]
for project in projects:
    target=project['solution'] if args.solutions else project['project']
    command=['dotnet','build',str(root/target),'-c',args.configuration,'--no-restore','--nologo','-v','minimal','-warnaserror']
    if args.rebuild:command.append('-t:Rebuild')
    completed=subprocess.run(command,cwd=root,capture_output=True,text=True,encoding='utf-8',errors='replace')
    (logs/(project['name']+'.log')).write_text(completed.stdout+completed.stderr,encoding='utf-8')
    success=completed.returncode==0
    print(project['name']+': '+('PASS' if success else 'FAIL'),flush=True)
    results.append(dict(name=project['name'],success=success,configuration=args.configuration,target=target,rebuild=args.rebuild))
(logs/'build-results.json').write_text(json.dumps(results,indent=2),encoding='utf-8')
raise SystemExit(0 if all(result['success'] for result in results) else 1)

"""Windows only. Fail closed. The watcher and supervisor never join the worker job."""
import ctypes as c, datetime as dt, json, os, pathlib, queue, subprocess as sp, sys, threading, time
from ctypes import wintypes as W
scripts=pathlib.Path(__file__).resolve().parent
D=pathlib.Path(sys.argv[2]).resolve()
os.chdir(scripts.parents[1])
if sys.argv[1] not in ('synthetic-event','synthetic-loss','live'):raise ValueError('Invalid mode')
mode=sys.argv[1]
live=mode=='live'
dest=D/mode
dest.mkdir(parents=True)
if c.sizeof(c.c_void_p)!=8:raise RuntimeError('64-bit Windows Python required')
k=c.WinDLL('kernel32',use_last_error=True)
def api(name,result,*args):
 f=getattr(k,name);f.restype=result;f.argtypes=args;return f
P,H,I=c.c_void_p,W.HANDLE,W.DWORD
def check(ok):
 if not ok: raise c.WinError(c.get_last_error())
 return ok
job=check(api('CreateJobObjectW',H,P,P)(None,None))
limits=c.create_string_buffer(144)
I.from_buffer(limits,16).value=0x2000
check(api('SetInformationJobObject',W.BOOL,H,I,P,I)(job,9,limits,len(limits)))
def active():
 a=c.create_string_buffer(48)
 check(api('QueryInformationJobObject',W.BOOL,H,I,P,I,P)(job,1,a,len(a),None))
 return I.from_buffer(a,40).value
def stop():
 check(api('TerminateJobObject',W.BOOL,H,I)(job,19))
def utc():return dt.datetime.now(dt.timezone.utc).isoformat()
def stage():
 try:return (dest/'stage.txt').read_text().strip()
 except OSError:return 'preflight'
def record(name,obj):
 with (dest/name).open('a',encoding='utf8') as f:print(json.dumps(obj),file=f)
def feed(proc):
 try:
  for line in proc.stdout:q.put(json.loads(line))
 finally:q.put(None)
q=queue.Queue()
flags=dict(creationflags=sp.CREATE_NO_WINDOW)
watch=worker=None
assigned=False
reason='interrupted'
first=last=None
events=[]
ticks=0
drain=None
try:
 if live:
  for name in ('synthetic-event','synthetic-loss'):
   res=json.loads((D/name/'result.json').read_text())
   if res['activeAfter'] or not res['verified'] or res['peakObserved']<3:raise RuntimeError('Synthetic guard failed')
  watch=sp.Popen([os.environ['SystemRoot']+r'\System32\WindowsPowerShell\v1.0\powershell.exe','-NoProfile','-NonInteractive','-Command',(scripts/'watch-security.ps1').read_text()],stdout=sp.PIPE,stderr=(dest/'watch.err').open('xb'),**flags)
  threading.Thread(target=feed,args=(watch,),daemon=True).start()
 peak=0
 while True:
  if live:
   try:msg=q.get(timeout=5)
   except queue.Empty:raise RuntimeError('Security heartbeat timeout')
   if msg is None:raise RuntimeError('Security reader exited')
   age=(dt.datetime.now(dt.timezone.utc)-dt.datetime.fromisoformat(msg['utc'])).total_seconds()
   if not -1<=age<=5:raise RuntimeError('stale Security heartbeat')
  else:
   time.sleep(.15)
   if peak>=3 and mode=='synthetic-loss':raise RuntimeError('synthetic Security reader loss')
   msg=dict(utc=utc(),high=ticks,failed=0,locked=0,events=[dict(id=4625,record=ticks,utc=utc(),synthetic=True)] if peak>=3 else [])
  ticks+=1
  last=msg
  if first is None:first=msg
  events+=msg['events']
  if events or first['failed'] or first['locked']:
   if assigned:stop()
   reason='new event' if events else 'nonzero preflight'
   record('security.jsonl',dict(**msg,stage=stage()))
   break
  record('security.jsonl',dict(**msg,stage=stage()))
  if worker is None:
   # The gate cannot spawn any child before the OS confirms job membership.
   gate="import sys,subprocess as s;sys.exit(s.call(sys.argv[1:]) if sys.stdin.readline().strip()=='GO' else 99)"
   dummy="import sys,subprocess as s,time;p=s.Popen([sys.executable,'-c','import time;time.sleep(60)']);time.sleep(60)"
   cmd=['node',str(scripts/'check-regressions.cjs'),'--worker',str(dest)] if live else [sys.executable,'-c',dummy]
   worker=sp.Popen([sys.executable,'-u','-c',gate,*cmd],stdin=sp.PIPE,stdout=(dest/'run.log').open('xb'),stderr=sp.STDOUT,**flags)
   check(api('AssignProcessToJobObject',W.BOOL,H,H)(job,int(worker._handle)))
   assigned=True
   worker.stdin.write(b'GO\n');worker.stdin.close()
   print('Started',mode,first,worker.pid,flush=True)
  peak=max(peak,active())
  if worker.poll() is not None:
   if drain is None:
    if active():stop()
    drain=time.monotonic()+10
   if time.monotonic()>=drain:
    reason='finished'
    break
except BaseException as exc:
 reason=repr(exc)
finally:
 if assigned and active():stop()
 if worker and not assigned:worker.kill()
 if worker:worker.wait(timeout=8)
 deadline=time.monotonic()+8
 while active() and time.monotonic()<deadline:time.sleep(.05)
 remaining=active()
 if watch:
  if watch.poll() is None:watch.terminate()
  watch.wait(timeout=5)
 api('CloseHandle',W.BOOL,H)(job)
 verified=not remaining and ((live and reason=='finished' and worker.returncode==0) or
   (mode=='synthetic-event' and reason=='new event') or
   (mode=='synthetic-loss' and 'synthetic Security reader loss' in reason))
 result=dict(mode=mode,end=utc(),first=first,last=last,ticks=ticks,events=events,reason=reason,stage=stage(),worker=worker.pid if worker else None,exit=worker.returncode if worker else None,peakObserved=locals().get('peak',0),activeAfter=remaining,watchExited=watch is None or watch.poll() is not None,verified=verified)
 record('result.json',result);print(result,flush=True)
sys.exit(0 if verified else 1)

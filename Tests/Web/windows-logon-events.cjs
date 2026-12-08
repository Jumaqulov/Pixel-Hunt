'use strict';
// Read only. Match the target account, not the process that reported the event.
// In particular a 4740 can be reported by a different process than the 4625.
const {execFileSync}=require('node:child_process');
const path=require('node:path');

const query=String.raw`
$ErrorActionPreference = 'Stop'
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$user = ($identity.Name -split '\\')[-1]
if (!$user -or !$identity.User) { throw 'Cannot identify current account' }
$end = Get-Date
$start = $end.AddMinutes(-10)
# Distinguish a quiet log from a missing or inaccessible Security log.
$null = Get-WinEvent -LogName Security -MaxEvents 1 -ErrorAction Stop
$events = @()
try {
  $events = @(Get-WinEvent -FilterHashtable @{LogName='Security'; Id=4625,4740; StartTime=$start; EndTime=$end} -ErrorAction Stop)
} catch {
  if ($_.FullyQualifiedErrorId -notlike 'NoMatchingEventsFound,*') { throw }
}
$failed = 0
$locked = 0
$last = $null
foreach ($e in $events) {
  $data = @{}
  foreach ($item in ([xml]$e.ToXml()).Event.EventData.Data) { $data[$item.Name] = [string]$item.'#text' }
  $target = (($data.TargetUserName -split '\\')[-1] -split '@')[0]
  if ($target -ne $user -and $data.TargetUserSid -ne $identity.User.Value -and $data.TargetSid -ne $identity.User.Value) { continue }
  if ($e.Id -eq 4625) { $failed++ } else { $locked++ }
  if (!$last) { $last = $e.TimeCreated.ToUniversalTime().ToString('o') }
}
@{from=$start.ToUniversalTime().ToString('o'); to=$end.ToUniversalTime().ToString('o'); failed=$failed; locked=$locked; last=$last} | ConvertTo-Json -Compress
`;

function counts(){
 if(process.platform!=='win32')throw Error('Windows Security log required');
 const ps=path.join(process.env.SystemRoot,'System32','WindowsPowerShell','v1.0','powershell.exe');
 return JSON.parse(execFileSync(ps,['-NoLogo','-NoProfile','-NonInteractive','-Command',query],
  {encoding:'utf8',windowsHide:true,timeout:30000,stdio:['ignore','pipe','pipe']}));
}
function requireQuiet(result){
 if(result.failed!==0 || result.locked!==0)
  throw Error('Stop browser tests. Current account, last 10 minutes: '+JSON.stringify(result));
}
module.exports={counts,requireQuiet,query};
if(require.main===module)console.log(JSON.stringify(counts()));

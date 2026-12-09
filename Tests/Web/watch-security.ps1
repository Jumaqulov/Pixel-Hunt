$ErrorActionPreference='Stop'
$identity=[Security.Principal.WindowsIdentity]::GetCurrent()
$user=($identity.Name -split '\\')[-1]
if(!$user -or !$identity.User){throw 'Missing current account'}
function Reader([string]$xpath){
 $q=[System.Diagnostics.Eventing.Reader.EventLogQuery]::new('Security',[System.Diagnostics.Eventing.Reader.PathType]::LogName,$xpath)
 $q.ReverseDirection=$true
 return [System.Diagnostics.Eventing.Reader.EventLogReader]::new($q)
}
$cursor=$null
while($true){
 $r=Reader '*'
 $found=@()
 try {
  $e=$r.ReadEvent()
  if(!$e -or $null -eq $e.RecordId){throw 'Security unavailable'}
  $high=[long]$e.RecordId
  $stamp=[DateTime]::UtcNow
  $msg=@{utc=$stamp.ToString('o');high=$high}
  if($null -eq $cursor){
   $e.Dispose()
   $from=$stamp.AddMinutes(-10)
   $msg.from=$from.ToString('o')
   $msg.failed=0
   $msg.locked=0
   $recent=Reader "*[System[(EventID=4625 or EventID=4740) and EventRecordID <= $high and TimeCreated[@SystemTime >= '$($from.ToString('o'))']]]"
   try{
    while($null -ne ($v=$recent.ReadEvent())){
     $d=@{}
     foreach($x in ([xml]$v.ToXml()).Event.EventData.Data){$d[$x.Name]=[string]$x.'#text'}
     if((($d.TargetUserName -split '\\')[-1] -split '@')[0] -eq $user -or $d.TargetSid -eq $identity.User.Value -or $d.TargetUserSid -eq $identity.User.Value){
      if($v.Id -eq 4625){$msg.failed++}else{$msg.locked++}
     }
     $v.Dispose()
    }
   }finally{$recent.Dispose()}
  }else{
   while($e -and $e.RecordId -gt $cursor){
    if($e.Id -in 4625,4740){
     $found+=@{id=$e.Id;record=$e.RecordId;utc=$e.TimeCreated.ToUniversalTime().ToString('o')}
     $msg.events=$found
     [Console]::WriteLine(($msg | ConvertTo-Json -Depth 4 -Compress))
     [Console]::Out.Flush()
     return
    }
    $e.Dispose()
    $e=$r.ReadEvent()
   }
   if(!$e -or $e.RecordId -ne $cursor){throw 'Security record boundary lost'}
   $e.Dispose()
  }
  $msg.events=$found
  $cursor=$high
 }finally{$r.Dispose()}
 [Console]::WriteLine(($msg | ConvertTo-Json -Depth 4 -Compress))
 [Console]::Out.Flush()
 Start-Sleep -Milliseconds 450
}

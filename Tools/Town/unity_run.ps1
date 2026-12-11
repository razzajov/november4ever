# Runs one Unity batch method on this checkout, holding the shared .unity-busy lock of the main game folder meanwhile.
#   powershell -File Tools\Town\unity_run.ps1 <method after NovemberForever.Town.Editor.> <log name> [more Unity arguments]
param([string]$Method, [string]$Log, [Parameter(ValueFromRemainingArguments = $true)]$More)
$lock = "D:\Projects\November-Forever\.unity-busy"; $me = "look pass thread"
$repo = (Resolve-Path "$PSScriptRoot\..\..").Path
while ((Test-Path $lock) -and ((Get-Content $lock -TotalCount 1) -ne $me)) { Start-Sleep 10 }
Set-Content $lock $me
try {
  New-Item -ItemType Directory -Force "$repo\Logs" | Out-Null
  if ($null -eq $More) { $More = @() }
  $a = @("-batchmode", "-projectPath", "`"$repo`"", "-executeMethod", "NovemberForever.Town.Editor.$Method", "-logFile", "`"$repo\Logs\$Log.log`"") + $More
  $p = Start-Process "C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor\Unity.exe" -ArgumentList $a -WorkingDirectory $repo -PassThru -Wait
  "$Method exit $($p.ExitCode)"
} finally { Remove-Item -LiteralPath $lock -Force -ErrorAction SilentlyContinue }

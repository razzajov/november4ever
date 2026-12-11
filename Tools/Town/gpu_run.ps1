# Waits for the shared GPU lock, takes it as "town art thread", runs the asset pipeline with the given
# arguments, then releases the lock.
#   powershell -File Tools\Town\gpu_run.ps1 <toml> <args...>
$lock = "D:\Projects\November-Forever\.gpu-busy"
$me = "town art thread"
$tries = 0
while ($true) {
  if (-not (Test-Path $lock)) { Set-Content $lock $me; Start-Sleep 3; if ((Get-Content $lock -TotalCount 1) -eq $me) { break } }
  elseif ((Get-Content $lock -TotalCount 1) -eq $me) { break }
  $tries++; if ($tries -gt 360) { "GPU LOCK STILL HELD after 90 min"; exit 2 }
  Start-Sleep 15
}
try {
  try { Invoke-RestMethod -Method Post -Uri http://127.0.0.1:8188/free -ContentType 'application/json' -Body '{"unload_models":true,"free_memory":true}' | Out-Null } catch {}
  Set-Location D:\Projects\Asset-Pipeline
  python -m assetpipe run @args 2>&1 | ForEach-Object { $s = "$_"; $s.Substring(0, [Math]::Min(220, $s.Length)) }
  "assetpipe exit $LASTEXITCODE"
} finally { Remove-Item -LiteralPath $lock -Force -ErrorAction SilentlyContinue }

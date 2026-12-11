# Takes the shared GPU lock as "town art thread", generates the town's textures, releases the lock.
#   powershell -File Tools\Town\gpu_textures.ps1 [kinds...]
$lock = "D:\Projects\November-Forever\.gpu-busy"
$me = "town art thread"
$tries = 0
while ($true) {
  if (-not (Test-Path $lock)) { Set-Content $lock $me; Start-Sleep 3; if ((Get-Content $lock -TotalCount 1) -eq $me) { break } }
  elseif ((Get-Content $lock -TotalCount 1) -eq $me) { break }
  $tries++; if ($tries -gt 360) { "GPU LOCK STILL HELD after 90 min"; exit 2 }
  Start-Sleep 15
}
try { python D:\Projects\November-Forever\Tools\Town\gen_textures.py @args 2>&1 | ForEach-Object { "$_" } }
finally { Remove-Item -LiteralPath $lock -Force -ErrorAction SilentlyContinue }

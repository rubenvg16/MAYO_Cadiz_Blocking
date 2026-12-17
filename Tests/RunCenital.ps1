# Run in a disposable copy: the probe must never write the real game's achievement.
$ErrorActionPreference = 'Stop'
$version = ((Get-Content ProjectSettings/ProjectVersion.txt -First 1) -split ': ')[1]
$editor = "C:\Program Files\Unity\Hub\Editor\$version\Editor\Unity.exe"
if (!(Test-Path $editor)) { throw "Missing $editor" }
$testId = 'cv' + [guid]::NewGuid().ToString('N').Substring(0,8)
$tempProject = New-Item -ItemType Directory -Path (Join-Path $env:TEMP $testId)
Write-Output "Test folder: $($tempProject.FullName)"
Copy-Item -LiteralPath Assets,Packages,ProjectSettings -Destination $tempProject.FullName -Recurse
Copy-Item -LiteralPath 'Tests/CenitalProbe.cs' -Destination "$tempProject/Assets"
$settings = "$tempProject/ProjectSettings/ProjectSettings.asset"
$content = (Get-Content $settings -Raw) -replace '(?m)^  productName: .+$', "  productName: $testId"
if (!$content.Contains("productName: $testId")) { throw 'Test settings not isolated' }
Set-Content -LiteralPath $settings -Value $content -Encoding utf8NoBOM
$log = "$tempProject/play.log"
$arguments = @('-batchmode','-nographics','-projectPath',('"' + $tempProject.FullName + '"'),
    '-logFile',('"' + $log + '"'),'-executeMethod','CenitalProbe.Run','-disableManagedDebugger')
$process = Start-Process -FilePath $editor -ArgumentList $arguments -WindowStyle Hidden -PassThru
if (!$process.WaitForExit(420000)) {
    $process.Kill()
    $process.WaitForExit()
    Write-Output 'Unity test timeout'
}
"Exit code $($process.ExitCode)"
Select-String -Path $log -Pattern 'error CS|NullReferenceException|MissingReference|Exception:|PROBE ' |
    Select-Object -Last 35 | ForEach-Object { $_.Line.Substring(0,[Math]::Min(250,$_.Line.Length)) }
if ($process.ExitCode -ne 0 -or !(Select-String $log -Pattern 'PROBE END: failures=0' -Quiet)) {
    throw 'Play Mode validation failed'
}

# Run from the Unity project root with pwsh -File Tests/CheckCenital.ps1
$ErrorActionPreference = 'Stop'
$root = 'Assets/_Project'
$scene = Get-Content "$root/Scenes/Cenital.unity" -Raw
$map = Get-Content "$root/Data/cenital.json" -Raw | ConvertFrom-Json
$tree = Get-Content "$root/Animations/Manolo/manolo_cenital_walk_HD_18.controller" -Raw
$inputs = Get-Content "$root/Settings/InputSystem_Actions.inputactions" -Raw | ConvertFrom-Json
$bindings = ($inputs.maps | Where-Object name -eq 'Player').bindings
$ids = [regex]::Matches($scene, '(?m)^--- !u!\d+ &(\d+)') | ForEach-Object { $_.Groups[1].Value }
foreach ($ref in [regex]::Matches($scene, '\{fileID: (\d+)\}')) {
    if ($ref.Groups[1].Value -ne '0' -and $ref.Groups[1].Value -notin $ids) { throw "Dangling: $ref" }
}
if ($scene -notmatch 'CenitalLevel' -or $scene -notmatch 'player: \{fileID: (\d+)\}' -or
    $scene -notmatch "--- !u!50 &$($Matches[1])\r?\nRigidbody2D:" -or $scene -notmatch 'm_GravityScale: 0') {
    throw 'Missing overhead player body'
}
foreach ($key in 'w','a','s','d','upArrow','leftArrow','downArrow','rightArrow') {
    if (($bindings | Where-Object action -eq 'Move').path -notcontains "<Keyboard>/$key") { throw "Missing $key" }
}
if ($tree -notmatch 'm_BlendParameter: MoveX' -or $tree -notmatch 'm_BlendParameterY: MoveY') { throw 'Blend axes' }
$directions = @{'1,1'='UpRight';'-1,1'='UpLeft';'0,1'='Up';'1,-1'='RigtDown';'1,0'='Right';'-1,0'='Left';'-1,-1'='DownLeft';'0,-1'='Down'}
foreach ($pair in $directions.GetEnumerator()) {
    $clip = "$root/Animations/Manolo/manolo$($pair.Value).anim"
    $guid = ((Get-Content "$clip.meta" | Select-String '^guid: ') -split ' ')[1]
    $x,$y = $pair.Key -split ','
    if ($tree -notmatch "guid: $guid, [^\n]+\n[^\n]+\n    m_Position: \{x: $x, y: $y\}" -or
        !(Select-String -Path $clip -Pattern 'm_LoopTime: 1' -Quiet)) { throw "Invalid clip $clip" }
}
if ($map.title -ne 'El vestuario' -or $map.mapa.celdas.x -lt 38.4 -or $map.mapa.celdas.y -lt 21.6 -or
    $map.papers.Count -ne 5 -or $map.mapa.percheros.x.Count -ne 4 -or $map.entrance.y -ge $map.corridor) {
    throw 'Map does not match figure 7'
}
'PASS: room data, local scene references, player, keyboard and eight directions'

$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
& .\build.cmd
if($LASTEXITCODE){throw 'Build failed'}
foreach($flag in '--unit','--test'){
  & .\release\WordLens.exe $flag | Out-Null
  if($LASTEXITCODE){throw "Tests failed: $flag"}
  Write-Host "Passed $flag"
}
New-Item -ItemType Directory -Force dist | Out-Null
Copy-Item PRIVACY.md release
$zip='dist/WordLens-win-x64.zip'
$stage=Join-Path '.cache' ([guid]::NewGuid().ToString())
New-Item -ItemType Directory "$stage/ui/fonts","$stage/licenses" -Force | Out-Null
foreach($file in @(
  'WordLens.exe','Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll','WebView2Loader.dll',
  'LICENSE','THIRD_PARTY.md','PRIVACY.md','licenses/LICENSE.txt','licenses/NOTICE.txt','licenses/React-LICENSE.txt',
  'ui/wordlens.svg','ui/dom.js','ui/react.js','ui/index.html','ui/view.js','ui/rp.js','ui/style.css',
  'ui/fonts/Garamond.ttf','ui/fonts/Italic.ttf','ui/fonts/Inter.ttf','ui/fonts/Sans.otf','ui/fonts/Serif.otf',
  'ui/fonts/Garamond.txt','ui/fonts/Inter.txt','ui/fonts/Sans.txt','ui/fonts/Serif.txt'
)){
  Copy-Item "release/$file" "$stage/$file"
}
Compress-Archive "$stage/*" $zip -Force
(Get-FileHash $zip).Hash.ToLowerInvariant() + '  WordLens-win-x64.zip' | Set-Content "$zip.sha256" -Encoding ascii


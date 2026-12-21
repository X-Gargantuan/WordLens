$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force .cache,tools/tts,release/licenses | Out-Null
foreach($item in (Get-Content -Raw dependencies.json | ConvertFrom-Json)){
  $file=".cache/"+$item.file
  if(!(Test-Path $file)){Invoke-WebRequest -UseBasicParsing $item.url -OutFile $file}
  if((Get-FileHash $file).Hash -ne $item.sha256){throw "Checksum mismatch: $file"}
}
tar.exe -xf .cache/compiler.tgz -C tools --strip-components 1
if($LASTEXITCODE){throw 'esbuild extraction failed'}
tar.exe -xf .cache/tts.tgz -C tools/tts
if($LASTEXITCODE){throw 'meSpeak extraction failed'}
Expand-Archive .cache/sdk.zip .cache/sdk -Force
Copy-Item .cache/sdk/lib/net462/Microsoft.Web.WebView2.*dll .
Copy-Item .cache/sdk/runtimes/win-x64/native/WebView2Loader.dll .
Copy-Item .cache/react.js,.cache/dom.js ui
Copy-Item .cache/sdk/LICENSE.txt,.cache/sdk/NOTICE.txt,docs/React-LICENSE.txt release/licenses
Copy-Item LICENSE,THIRD_PARTY.md release

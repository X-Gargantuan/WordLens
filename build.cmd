@echo off
cd /d "%~dp0"
pwsh.exe -NoProfile -ExecutionPolicy Bypass -File restore.ps1 || exit /b 1
set "fx=%WinDir%\Microsoft.NET\Framework64\v4.0.30319"
if not exist release\ui mkdir release\ui
for %%a in (Microsoft.Web.WebView2.Core.dll Microsoft.Web.WebView2.WinForms.dll WebView2Loader.dll) do copy /Y %%a release\ >nul || exit /b 1
for %%a in (react.js dom.js) do copy /Y ui\%%a release\ui\ >nul || exit /b 1
xcopy /I /E /Y ui\fonts release\ui\fonts >nul || exit /b 1
copy /Y brand\wordlens.svg release\ui\ >nul || exit /b 1
copy /Y frontend\style.css release\ui\ >nul || exit /b 1
copy /Y frontend\index.html release\ui\ >nul || exit /b 1
tools\esbuild.exe frontend\App.jsx --bundle --outfile=release\ui\view.js || exit /b 1
tools\esbuild.exe frontend\speech.js --bundle --minify --outfile=release\ui\rp.js || exit /b 1
"%fx%\csc.exe" /nologo /out:release\WordLens.exe /target:winexe /win32icon:brand\wordlens.ico /resource:brand\wordlens.ico,WordLens.ico /platform:x64 /codepage:65001 /lib:"%fx%\WPF",release /r:Microsoft.Web.WebView2.Core.dll,Microsoft.Web.WebView2.WinForms.dll,System.Speech.dll,UIAutomationClient.dll,UIAutomationTypes.dll,WindowsBase.dll,System.Net.Http.dll,System.Web.Extensions.dll,System.Security.dll /recurse:backend\*.cs Tests\*.cs


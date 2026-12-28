![WordLens — Learn English while reading AI replies.](brand/banner.png)

[简体中文](README.zh-CN.md) · [Download for Windows x64](https://github.com/X-Gargantuan/WordLens/releases/latest/download/WordLens-win-x64.zip) · English / 中文

Learn English while reading AI replies. When Codex suggests you **roll back** a change, select the phrase to see what it means in plain English. Switch to Chinese if you need it, listen, or save the phrase for later.

## Start reading

1. On Windows 10/11 x64, install the [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) if missing. Extract the entire Windows ZIP and launch WordLens.exe, or build from source below.
2. Enter your own DeepSeek API key in Settings. API usage can incur charges. Review [privacy](PRIVACY.md) before selecting sensitive text.
3. Select text in Codex for Windows and release the mouse. In Settings → Selection scope, keep Codex only (default), choose all compatible apps with exclusions, or list specific processes such as Codex, chrome, msedge. Browser rules cover every tab. Use manual lookup if the app does not expose selected text.

WordLens is an independent desktop app. It does not use your ChatGPT or Codex subscription.

## From a lookup to a collection

- Read simple definitions and examples, switch to concise Chinese meanings or use English immersion. Look up unfamiliar words inside the popup.
- Explore collocations in context, hear British or American pronunciation and translate whole sentences.
- Save words, phrases and sentences separately. Track repeat lookups, mark mastery and review your learning overview and daily token usage.

## WordLens v1.2.0

Select **switch** in “We decided to switch off the lights.” The popup explains **switch off** first. Select a word in a definition or example to look it up in that sentence, then go back to the previous result.

<img src="docs/popup.png" width="420" alt="Contextual meaning of switch off followed by dictionary definitions" />

![WordLens desktop library with saved words, phrases and sentences](docs/home.png)

[Release notes](CHANGELOG.md)

## Build and test

Use Windows x64 with PowerShell 7, .NET Framework 4.8, Git and tar.exe. Clone the repository and run from its root in PowerShell 7.

    ./build.cmd
    ./release/WordLens.exe

Run the following to rebuild, run both offline test suites and generate a ZIP and SHA-256 file in dist.

    ./package.ps1

First build retrieves pinned dependencies listed in dependencies.json. Later builds can reuse .cache. No API key is needed for builds or tests.

[Contributing](CONTRIBUTING.md) · [Changes](CHANGELOG.md) · [GPL-3.0-only](LICENSE) · [Third-party notices](THIRD_PARTY.md)

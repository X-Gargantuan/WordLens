![WordLens — Learn English while reading AI replies.](brand/banner.png)

[English](README.md) · [下载 Windows x64 免安装版](https://github.com/X-Gargantuan/WordLens/releases/latest/download/WordLens-win-x64.zip) · 中英双语界面

读 Codex 或 ChatGPT 的英文回复时，顺手学英语。比如看到 “We can roll back the change.”，查一下 **roll back**，先读简单的英文解释，看不懂再切换到中文。

## 开始使用

1. 在 Windows 10/11 x64 上完整解压 Windows 发行包，运行 WordLens.exe。缺少运行时请安装 [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)。也可以按下方步骤自行编译。
2. 在设置里填入自己的 DeepSeek API Key。接口按用量计费，无法使用 ChatGPT 或 Codex 订阅抵扣。划取敏感内容前请阅读[隐私说明](PRIVACY.md)。
3. 在 Windows 版 Codex 里选中文字，松手查看浮窗。进入「设置 → 划词范围」，可保留默认的「仅 Codex」、选择全局并排除部分应用，或自定义进程名单，例如 Codex, chrome, msedge。浏览器规则覆盖所有标签页。无法取词时可使用首页主动查词。

WordLens 是独立桌面应用，与 OpenAI 无隶属关系。

## 读懂，再记住

- **英文优先**。单词和短语默认显示简明英文释义和例句，可切换中文简明释义。解释里遇到生词，还可以继续划词。
- **结合语境**。识别固定搭配，听英美发音。选中整句可直接查看中文翻译，或设置为简单英文改写。
- **分类收藏**。单词、短语、句子分开保存。按掌握程度筛选，按查询次数或时间排序，查看学习概览和每日 Token 用量。

## WordLens v1.2.0

在 “We decided to switch off the lights.” 中选中 **switch**，浮窗会先解释 **switch off** 在这里表示「关掉」。遇到不懂的释义或例句，可继续划词，查完再返回上一级。

<img src="docs/popup.png" width="420" alt="浮窗分别展示 switch off 的语境义和 switch 的常用义" />

![WordLens 桌面版收藏页，按单词、短语和句子分类复习](docs/home.png)

[查看更新日志](CHANGELOG.md)

## 从源码构建

准备 Windows x64、PowerShell 7、.NET Framework 4.8、Git 和 tar.exe。在仓库根目录用 PowerShell 7 运行以下命令。

    ./build.cmd
    ./release/WordLens.exe

要重新编译、执行两组离线测试并生成 ZIP 和 SHA-256 校验文件，运行以下命令。

    ./package.ps1

首次构建会下载 dependencies.json 指定的依赖并校验哈希。之后可复用 .cache 缓存。构建和测试无需 API Key。

[贡献指南](CONTRIBUTING.md) · [更新记录](CHANGELOG.md) · [GPL-3.0-only](LICENSE) · [第三方声明](THIRD_PARTY.md)

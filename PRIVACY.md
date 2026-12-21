# Privacy / 隐私说明

WordLens reads selected text in supported windows via Windows UI Automation. If clipboard fallback is enabled, it may simulate Copy and temporarily change clipboard contents. Disable fallback in Settings if needed.

Queries can send the selected or entered text and, when context is enabled and available, surrounding text to DeepSeek. Saving or regenerating a dictionary entry may make another paid request. Avoid selecting confidential data. Review the provider’s data policies before use.

Settings, saved entries, usage information and WebView data use %LOCALAPPDATA%\WordLens-OpenSource. The app supports DEEPSEEK_API_KEY and Windows-protected key storage. To erase local data, exit WordLens from the tray and delete that folder. Remove the environment variable separately if configured.

## 中文

应用通过 Windows 辅助功能接口读取受支持窗口中的选区。开启剪贴板回退后，可能模拟复制并临时改变剪贴板内容，可在设置里关闭。

查询时，选中或输入的文字会按需发送给 DeepSeek。开启语境功能后还可能附带附近的文本。收藏或重新生成释义可能产生额外付费请求。请避免划取私密信息，并了解服务商的数据政策。

设置、收藏、用量和 WebView 数据存放在 %LOCALAPPDATA%\WordLens-OpenSource。应用支持 Windows 加密保存密钥，也会读取 DEEPSEEK_API_KEY 环境变量。要彻底清理本地数据，请先从托盘退出，再删除该目录。若配置过环境变量，需另行移除。

## Selection scope / 划词范围

Codex only is the default. Global and custom modes can send selections from other apps to DeepSeek. Rules match process names, including all browser tabs. Password detection depends on app support. Exclude sensitive apps or pause selection. Clipboard fallback outside Codex is off by default.

默认仅在 Codex 取词。全局和自定义模式可能将其他应用的选区发送给 DeepSeek。规则按进程名匹配，覆盖浏览器所有标签页。密码框识别依赖应用支持，请排除敏感应用或暂停划词。其他应用的剪贴板回退默认关闭。

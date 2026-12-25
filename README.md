ShadowPuppetAR / 皮影文化与 AR 展演项目
本仓库是 Unity 工程 E:\UNITY\AR 的本地 Git 仓库完整源码快照（Stage11，2026-12-25）。 origin 已配置为 
https://github.com/she666666/AR.git
，本地 main 已提交并领先 origin/main 一个提交；按用户选择暂未推送到 GitHub。将来授权后可执行 git push -u origin main。 主入口为 Assets/ShadowPuppetAR/Scenes/00_Start.unity；历史 AR/拼图/文化场景位于 Assets/Scenes/，均保留在 Build Settings 的 9 个启用的场景中。

环境与打开方式
Unity：2022.3.53f1c1（Android 构建目标；不要使用 Unity 6）。

以后从远程克隆时首次准备（Git LFS 需要处理两个 Door FBX 大文件）：

powershell


git lfs install
git clone https://github.com/she666666/AR.git
cd AR
git lfs pull
用 Unity Hub 打开本文件夹，或指定上面版本打开；打开 Assets/ShadowPuppetAR/Scenes/00_Start.unity 后按 Play。

Culture 新界面在旧的 Assets/Scenes/04_Culture.unity 运行时安装，场景资产本身 没有删除旧控制器；旧 01_Menu 的设置徽章已改为 AR，点击进入新版 Start。

仓库内容
路径	说明
Assets/	脚本、场景、Prefab、字体、美术/音频、Editor 构建工具、自动化测试与 Culture 数据 JSON
Packages/、ContentPackages/、ProjectSettings/	Unity 包清单、嵌入式 MCP 包与工程设置
Tools/	内容生成脚本、质量检查、参考 OCR、修复记录脚本等（MCP 安装包下载缓存不入库）
Datasets/	皮影公开领域参考资料、元数据与复核记录
Docs/	设计/数据/测试/修复记录、实测截图与校验清单
不提交的本机生成目录
Library/、Temp/、Builds/、BuildTemp/、Logs/、obj/、UserSettings/、.vs/ 以及自动生成的 .sln/.csproj 均由 .gitignore 排除；APK 与构建日志保留在本机 Builds//Docs/logs/，需要时可按修复记录用 Editor 批处理重建。 两个大体积 FBX 按 .gitattributes 使用 Git LFS。

验证/说明
Stage11：EditMode 46/46、PlayMode 6/6 通过，注释覆盖率 30.23%，Android APK 构建成功。
Culture 的素材仍为 Level 图片占位，界面已按要求移除可见 Demo 文案；内部文档保留 来源与替换说明。未提供截图的子页仍为“待补充”。
Android 真机触控/输入法尚未在本机实测；截图识别/网页同源补文的来源见 Docs/06_修复记录/05_Culture标题精简_传播与后续朝代_菜单AR跳转.md。

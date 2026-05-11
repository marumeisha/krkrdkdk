# krkrdkdk

一个基于 .NET 8 WinForms 的安全邮件客户端示例，支持：
- SMTP/IMAP 普通账号密码模式
- Outlook/Office365 OAuth2 登录（Microsoft Graph）
- 多账号切换与邮件缓存清理
- 邮件正文加密、签名与解密
- Windows 安装包打包（Inno Setup）

## 1. 当前仓库结构

- krkrdkdk.sln：主解决方案
- SecureEmailApp/：主项目源码（项目文件 krkrdkdk.csproj）
- SecureEmailApp-clean/：简洁版副本（同样已改名）
- installer.iss：主项目安装包脚本
- scripts/publish.ps1：主项目发布脚本

## 2. 运行环境

- Windows 10/11
- .NET SDK 8.x
- 可选：Inno Setup 6（用于生成安装包）

## 3. 快速开始（主项目）

1) 还原与构建

   dotnet restore .\krkrdkdk.sln
   dotnet build .\krkrdkdk.sln -c Debug

2) 运行

   dotnet run --project .\SecureEmailApp\krkrdkdk.csproj

3) Release 构建

   dotnet build .\krkrdkdk.sln -c Release

## 4. 快速开始（简洁版）

1) 还原与构建

   dotnet restore .\SecureEmailApp-clean\krkrdkdk.sln
   dotnet build .\SecureEmailApp-clean\krkrdkdk.sln -c Debug

2) 运行

   dotnet run --project .\SecureEmailApp-clean\SecureEmailApp\krkrdkdk.csproj

## 5. 邮件配置说明

### 5.1 Outlook / Office365（OAuth2）

设置页建议填写：
- SMTP Host: smtp.office365.com
- SMTP Port: 587
- IMAP Host: outlook.office365.com
- IMAP Port: 993
- SMTP User / IMAP User: 你的 Outlook 邮箱
- 勾选 使用 OAuth2
- ClientId: 你的 Azure 应用注册客户端 ID
- OAuthTenant: consumers（个人账号）或 common（混合账号）

Azure 应用注册需配置：
- Authentication 平台：移动和桌面应用程序
- Redirect URI：
  - http://localhost
  - https://login.microsoftonline.com/common/oauth2/nativeclient
- API 权限（委托）：
  - Mail.Read
  - Mail.Send
  - offline_access

### 5.2 QQ 邮箱（非 OAuth2）

- 取消勾选 使用 OAuth2
- SMTP Host: smtp.qq.com, Port: 465, SSL 开启
- IMAP Host: imap.qq.com, Port: 993, SSL 开启
- User: 你的 QQ 邮箱
- Password: QQ 邮箱授权码（不是登录密码）

## 6. 关键功能

### 6.1 切换账号

设置页有 切换账号 按钮：
- 保存当前配置
- 关闭已打开窗口（写邮件/收件箱）
- 清理 OAuth token 缓存
- 重置账号跟踪

### 6.2 清除邮件缓存

设置页有 清除邮件缓存 按钮：
- 清理 OAuth token 缓存
- 重置账号跟踪
- 关闭已打开窗口，避免旧会话影响

### 6.3 当前登录账号显示

状态栏会显示当前 OAuth 登录账号（未登录时显示未登录）。

## 7. 配置存储位置（已修复权限问题）

程序不再把设置写到 Program Files 下的安装目录配置文件。

当前用户配置写入：
- %LOCALAPPDATA%\SecureEmailApp\SecureEmailApp.user.config

这样普通用户安装后也能保存设置，不需要管理员权限。

## 8. 发布与打包

### 8.1 发布可执行文件

   dotnet publish .\SecureEmailApp\krkrdkdk.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

发布输出目录示例：
- SecureEmailApp\bin\Release\net8.0-windows\win-x64\publish

### 8.2 通过脚本发布

   .\scripts\publish.ps1 -Rid win-x64 -SelfContained -SingleFile

### 8.3 生成安装包（Inno Setup）

1) 先发布

   dotnet publish .\SecureEmailApp\krkrdkdk.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

2) 编译安装脚本

   "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" .\installer.iss

安装包输出：
- dist\krkrdkdk-Setup.exe

## 9. Git 提交建议

建议不要提交以下目录：
- bin
- obj
- dist
- publish

仓库已包含 .gitignore 与 .editorconfig（统一 UTF-8 编码规则），可减少乱码问题。

## 10. 常见问题

### Q1: 登录成功后网页提示可以关闭，但程序仍报错

通常是权限或账号范围不匹配：
- 检查 Azure Redirect URI 是否已保存
- 检查 Mail.Read / Mail.Send / offline_access 权限
- 检查 ClientId 与应用注册是否一致

### Q2: 界面出现中文乱码

请确保编辑器按 UTF-8 打开保存，并保留仓库根目录 .editorconfig。

### Q3: 安装后保存设置失败

新版本已将配置改为 LocalAppData 用户目录；如仍异常，确认运行的是最新安装包。

## 11. 许可证

本项目为学习与演示用途，可按你的团队规范补充许可证。

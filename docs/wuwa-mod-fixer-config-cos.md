# Wuwa Mod Fixer 配置同步（COS）

浮窗「修复」页的 `config.json` 现在**优先从 COS 拉取**，运维替换远端文件即可让已发布客户端拿到新配置，不需要发新版 JASM。

## 远端位置

```
cos://jasm-modenv-1327973389/modenv/wuwa-mod-fixer/config.json
https://jasm-modenv-1327973389.cos.ap-guangzhou.myqcloud.com/modenv/wuwa-mod-fixer/config.json
```

客户端更新源顺序（`WuwaConfigUpdateSources`）：

1. **COS**（首选）
2. Gitee（上游镜像，回退）
3. GitHub raw（回退）

## 更新步骤

1. 取上游最新配置（或本地已同步的）：

   ```powershell
   curl.exe -sSL https://raw.githubusercontent.com/Moonholder/Wuwa_Mod_Fixer/main/config.json `
       -o .\config.json
   ```

2. 校验：`version.current_version` / `version.min_required_version` 必须存在，`characters` 非空；
   `min_required_version` **不能高于内置 CLI**（当前 `WuwaModFixerProtocol.CliVersion = 3.8.0`），
   否则客户端会判定配置无效并保留旧版本。

3. 上传 COS（coscli 在 `F:\Tools\coscli`，凭证在仓库 `.env`）：

   ```powershell
   .\F:\Tools\coscli\coscli.exe cp .\config.json `
       cos://jasm-modenv-1327973389/modenv/wuwa-mod-fixer/config.json `
       --meta "Content-Type:application/json#Cache-Control:no-cache"
   ```

4. 浏览器打开公网地址确认返回 JSON（`version.current_version` 已是新值），而不是 COS 的 XML 包装。

## 客户端何时拿到

- 进入浮窗「修复」页时静默检查一次（`WuwaConfigCheckPolicy` 限频）；发现新版本亮橙点。
- 用户点「更新配置」：下载 → 校验 → 备份旧文件为 `config.json.bak` → 原子替换。
- 本地配置始终保留：下载/校验失败不会破坏当前可用配置。

## 回滚

把旧版 `config.json` 重新上传到同一路径即可；客户端下次检查会认为「远端更旧/相同」，继续用本地版本，不会自动降级。需要强制降级时，先把本地 `%LOCALAPPDATA%\JASM\WuwaModFixer\config.json` 删除再检查。

## 构建期

`Build/FetchWuwaModFixer.py` 也优先从 COS 下载配置（其次 Gitee / GitHub），并把它内嵌进主程序作为离线兜底；CLI 版本与 SHA256 固定在 `WuwaModFixerProtocol`，升级 CLI 仍需发版。

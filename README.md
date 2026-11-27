# ClashBadge

在 Windows 桌面查看 Clash Verge Rev 的代理模式，点击徽章即可切换。

## 快速上手

1. **下载。** 安装 Rainmeter，再下载并解压 ClashBadge。[Rainmeter 官方下载](https://www.rainmeter.net/#downloads) · [下载 ClashBadge ZIP](https://github.com/cc652464876/clashbadge-rainmeter/archive/refs/heads/main.zip)
2. **放入皮肤目录。** 把解压后的整个 `clashbadge-rainmeter-main` 文件夹放进 `文档\Rainmeter\Skins`，保持 `ClashMode` 和 `ClashBadge.example.ini` 在同一层。
3. **填写连接配置。** 在 Clash Verge 打开「设置 → Clash 设置 → 外部控制」，启用外部控制器并保存。把同一目录里的 `ClashBadge.example.ini` 复制为 `ClashBadge.ini`，将监听地址（如 `127.0.0.1:9097`）填入 `ControllerAddress`，将 API 访问密钥填入 `ControllerSecret`。
4. **加载徽章。** 打开 Rainmeter 管理器，点「刷新全部」，展开 `clashbadge-rainmeter-main\ClashMode`，加载 `ClashMode20.ini` 或 `ClashMode28.ini`。**单击右侧色块切换全局和直连，按住左侧拖动。** 无需绑定热键或重新编译。

<table>
  <tr>
    <td valign="top" width="50%">
      <strong>在 Rainmeter 官网点 Download</strong><br>
      <a href="docs/rainmeter-download.png"><img src="docs/rainmeter-download.png" alt="Rainmeter 官网和稳定版下载区域" width="420"></a>
    </td>
    <td valign="top" width="50%">
      <strong>在项目根目录放置 ClashBadge.ini</strong><br>
      <a href="docs/clashbadge-config-location.png"><img src="docs/clashbadge-config-location.png" alt="配置文件和 ClashMode 文件夹位于同一层" width="420"></a>
    </td>
  </tr>
  <tr>
    <td valign="top" width="50%">
      <strong>在 Clash Verge 设置中打开「外部控制」</strong><br>
      <a href="docs/clash-verge-settings.png"><img src="docs/clash-verge-settings.png" alt="Clash Verge 设置页，红框标出外部控制入口" width="420"></a>
    </td>
    <td valign="top" width="50%">
      <strong>启用控制器，复制监听地址和 API 密钥</strong><br>
      <a href="docs/clash-verge-controller.png"><img src="docs/clash-verge-controller.png" alt="Clash Verge 外部控制器对话框，API 密钥已遮盖" width="420"></a>
    </td>
  </tr>
</table>

## 自定义模式

在 `ClashBadge.ini` 中用 `yes` 或 `no` 设置参与循环的模式。默认在全局和直连之间切换。

```ini
CycleRule=no
CycleGlobal=yes
CycleDirect=yes
```

三项均为 `yes` 时，点击按 **规则 → 全局 → 直连 → 规则** 循环。只启用一项时，点击会切到该模式。三项均为 `no` 时，徽章只显示当前模式。保存配置后刷新 Rainmeter 皮肤。

徽章通过 Mihomo 外部控制器切换内核运行模式。Clash Verge 的主界面和托盘可能有刷新延迟，重启后以 Clash Verge 保存的模式为准。

[查看 ClashBadge 桌面效果](docs/desktop-preview.png)

## 常见问题

- **显示 Offline。** 确认 Clash Verge 正在运行且外部控制器已启用。核对 `ClashBadge.ini` 中的监听地址和密钥。监听地址应取自「外部控制」对话框，填写主机和端口即可。
- **点击无反应。** 确认加载的是 `ClashMode20.ini` 或 `ClashMode28.ini`，右键皮肤并取消「点击穿透」，检查至少一个 `Cycle` 选项为 `yes`。`ClashMode.ini` 是仅显示版。
- **找不到皮肤。** 将整个项目文件夹放进实际使用的 Rainmeter `Skins` 目录，然后在管理器里点「刷新全部」。
- **无法拖动。** 在皮肤右键菜单的「设置」中启用「允许拖动」，从徽章左侧开始拖动。

## 使用说明与源码

验证环境为 Windows、Rainmeter 4.5.28.3936（64 位）和 Clash Verge Rev 2.5.10。[详细使用说明](使用说明.txt) · [Clash Verge Rev](https://github.com/clash-verge-rev/clash-verge-rev)

仓库附带 `ClashBadgeControl.exe` 和 C# 源码。修改 C# 后可运行 `重新编译.cmd`。升级时保留你自己的 `ClashBadge.ini`，该文件已被 Git 忽略。

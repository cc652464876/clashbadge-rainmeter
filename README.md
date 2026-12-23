# ClashBadge

在 Windows 桌面查看 Clash Verge Rev 的代理模式，点击徽章即可切换。

## 快速上手

1. **下载。** 安装 Rainmeter，再下载并解压 ClashBadge。[Rainmeter 官方下载](https://www.rainmeter.net/#downloads) · [下载 ClashBadge ZIP](https://github.com/cc652464876/clashbadge-rainmeter/archive/refs/heads/main.zip)
2. **放入皮肤目录。** 把解压后的整个 `clashbadge-rainmeter-main` 文件夹放进 `文档\Rainmeter\Skins`，保持 `ClashMode` 和 `ClashBadge.example.ini` 在同一层。
3. **填写连接配置。** 在 Clash Verge 打开「设置 → Clash 设置 → 外部控制」，启用外部控制器并保存。把弹窗中的监听地址和 API 访问密钥复制到 `ClashBadge.ini`。[查看完整配置步骤](#配置-clashbadgeini)
4. **设置热键。** 在 Clash Verge 中启用全局热键，分别给规则、全局和直连分配 `Ctrl + Alt + Shift + 1 / 2 / 3`。[查看热键配置](#配置-clash-全局热键)
5. **加载徽章。** 打开 Rainmeter 管理器，点「刷新全部」，展开 `clashbadge-rainmeter-main\ClashMode`，按尺寸加载 `ClashMode20.ini`、`ClashMode28.ini` 或 `ClashMode30.ini`。[查看徽章操作](#操作徽章)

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
      <a href="docs/clash-verge-controller.png"><img src="docs/clash-verge-controller.png" alt="Clash Verge 外部控制器对话框，显示监听地址和 API 访问密钥示例" width="420"></a>
    </td>
  </tr>
</table>

## 配置 ClashBadge.ini

1. 在项目根目录复制 `ClashBadge.example.ini`，将副本命名为 `ClashBadge.ini`。用记事本打开，确认它和 `ClashMode` 文件夹在同一层。
2. 在上图右下角的 Clash Verge 弹窗里，点「外部控制器监听地址」右侧的复制图标，粘贴到 `ControllerAddress=` 后面。截图中的值是 `127.0.0.1:9097`。
3. 点「API 访问密钥」右侧的复制图标，粘贴到 `ControllerSecret=` 后面。`set-your-secret` 是截图中的示例，请填你自己的 Clash Verge 弹窗显示的值。
4. 保存文件，在 Rainmeter 管理器点「刷新全部」。

按截图中的示例值填写，完整文件如下。

```ini
; Copy to ClashBadge.ini and enter the Clash Verge controller settings.
[Variables]
ControllerAddress=127.0.0.1:9097
ControllerSecret=set-your-secret
CycleRule=no
```

`CycleRule=no` 是白色猫头像，`CycleRule=yes` 是粉紫渐变猫头像。点击头像时，徽章会把选择保存到 `ClashBadge.ini`。

## 配置 Clash 全局热键

在 Clash Verge 的「设置」中打开「热键设置」，开启「启用全局热键」。在对应的输入框中按下组合键，然后点「保存」。

| Clash 模式 | 全局热键 |
| --- | --- |
| 规则 | `Ctrl + Alt + Shift + 1` |
| 全局 | `Ctrl + Alt + Shift + 2` |
| 直连 | `Ctrl + Alt + Shift + 3` |

## 操作徽章

**点击左侧猫头像**选择循环方式，**点击右侧色块**按所选顺序切换代理模式。拖动位置时按住 `Clash` 文字。

| 同一猫头像的两种配色 | 右侧色块的切换顺序 |
| --- | --- |
| ![白色猫头像](docs/badge-white.png) | 全局 ↔ 直连 |
| ![粉紫渐变猫头像](docs/badge-gradient.png) | 规则 → 全局 → 直连 → 规则 |

徽章读取当前模式，触发下一档的 Clash 全局热键，并读取实际结果。色块显示的是代理模式，Global 为绿色，Direct 为灰色，Rule 为蓝色。在 Clash 主界面修改模式后，徽章也会同步显示。

## 常见问题

- **显示 Offline。** 确认 Clash Verge 正在运行且外部控制器已启用。核对 `ClashBadge.ini` 中的监听地址和密钥。监听地址应取自「外部控制」对话框，填写主机和端口即可。
- **点击无反应。** 确认加载的是 `ClashMode20.ini`、`ClashMode28.ini` 或 `ClashMode30.ini`，右键皮肤并取消「点击穿透」。手动按下对应热键确认 Clash 有响应，也可在 Rainmeter 日志里查看 `Clash badge` 信息。`ClashMode.ini` 是仅显示版。
- **找不到皮肤。** 将整个项目文件夹放进实际使用的 Rainmeter `Skins` 目录，然后在管理器里点「刷新全部」。
- **无法拖动。** 在皮肤右键菜单的「设置」中启用「允许拖动」，从 `Clash` 文字开始拖动。

## 使用说明与源码

验证环境为 Windows、Rainmeter 4.5.28.3936（64 位）和 Clash Verge Rev 2.6.0-rc。[详细使用说明](使用说明.txt) · [Clash Verge Rev](https://github.com/clash-verge-rev/clash-verge-rev)

仓库附带 `ClashBadgeControl.exe` 和 C# 源码。修改 C# 后可运行 `重新编译.cmd`。升级时保留你自己的 `ClashBadge.ini`，该文件已被 Git 忽略。

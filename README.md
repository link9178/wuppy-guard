# 站在妈妈身后！【瓦皮替换mod】

![封面](preview/cover.jpg)

在《杀戮尖塔 2》里救下瓦皮后，让德蕾琪娜来帮你举盾。她会挡伤、打盹，血量归零时趴在盾旁。到了火堆，她就坐在你身边。你也可以揪她的呆毛，松手会弹回来。

[Steam 创意工坊订阅](https://steamcommunity.com/sharedfiles/filedetails/?id=3863480819)

## 怎么玩

安装 [RitsuLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295) 后，在它的模组设置里打开「站在妈妈身后！【瓦皮替换mod】」。原始装扮和晴夜闲游在重启后切换。低血量动画默认低于 20% 触发，阈值可以即时调整。

在战斗或火堆里，按住呆毛往上拉。短拉是脸红，拉得更长会冒爱心。打开地图或牌堆时她会暂时隐藏。瓦皮的数值、事件流程和伤害结算照旧。

## 安装

Steam 玩家可以订阅创意工坊版，再按提示订阅 RitsuLib。Windows 玩家也可以将安装包里的 WuppyGuard 文件夹放进游戏目录的 mods，并启用 RitsuLib 0.6.27 或更新版本。同一个模组安装一份即可。详见[使用说明](使用说明.txt)。

v1.0.0 已在 0.115.0 的 Windows 单人模式实测。旧版本和联机等后续验证。

## 实机演示

| 举盾 | 火堆 |
| --- | --- |
| ![战斗中举盾](preview/01-battle.png) | ![晴夜闲游火堆坐姿](preview/02-camp.png) |
| ![火堆拉呆毛](preview/03-cowlick.png) | ![遗物详情页](preview/04-relic.png) |

## 从源码编译

使用 .NET 9 SDK。将路径替换为自己的游戏目录以及 RitsuLib 安装目录。

~~~powershell
./build.ps1 -GameDir 'C:/Games/Slay the Spire 2' -RitsuLibDir 'C:/Mods/STS2-RitsuLib'
~~~

安装包生成在 dist 中。

角色来自《绝区零》。本作为非官方同人模组。

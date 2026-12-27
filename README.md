# 站在妈妈身后！【瓦皮替换mod】

![封面](preview/cover.jpg)

在《杀戮尖塔 2》救下瓦皮后，德蕾琪娜会举着四叶盾陪你走下去。战斗里她会挡伤、打盹，生命值归零时会趴在盾旁。到了火堆，她会坐到你身边。你也能揪她的呆毛，松手就会弹回去。

[Steam 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3863480819) · [下载安装包](https://github.com/link9178/wuppy-guard/releases/tag/v1.1.2)

## 1.1.2 更新

- 战斗里轻点德蕾琪娜，她会用建筑师同款对话框说「站在妈妈身后!」。破晓残昼是蓝字，晴夜闲游是棕字。想拉呆毛，还是按住头顶向上拖。
- 新版形象的两套遗物头像换成了无盾糖霜饼干。遗物栏和详情页会随所选装扮切换。饼干美术使用了 AI 辅助。

## 1.1.1 更新

- 新增 AI 辅助制作的 Q 版德蕾琪娜。原始装扮「破晓残昼」和「晴夜闲游」都有各自的遗物栏头像，遗物详情页也会一起换。
- 改了从举盾到趴倒、从火堆趴倒到重新坐好的衔接。角色的比例在动作之间保持一致，两套装扮共用小呆毛。
- 在 RitsuLib 里可以选择「新版1.1.1」或「旧版1.0.0」。形象和装扮在下次启动时生效。低血量阈值默认 20%，调整后即时生效。

打开地图、牌堆或其他覆盖界面时，她会暂时隐藏。瓦皮的生命值、事件和伤害结算照旧。

## 安装

Steam 玩家可以订阅创意工坊条目，同时订阅 [RitsuLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295)。手动安装时，将安装包里的 `WuppyGuard` 文件夹放进游戏目录的 `mods`，再启用 RitsuLib 0.6.27 或更新版本。本地安装与工坊订阅选一种即可。细节见[使用说明](使用说明.txt)。

1.1.2 已在 Windows 版 0.115.0 单人实测，覆盖两套装扮的点击台词、遗物栏和详情页。

## 实机演示

| 破晓残昼 · 蓝字 | 晴夜闲游 · 棕字 |
| --- | --- |
| ![破晓残昼点击彩蛋](preview/06-quote-sun.png) | ![晴夜闲游点击彩蛋](preview/07-quote-moon.png) |

| 破晓残昼 · 举盾 | 晴夜闲游 · 火堆 |
| --- | --- |
| ![破晓残昼举盾](preview/01-battle.png) | ![晴夜闲游火堆休息](preview/02-camp.png) |
| ![原皮遗物详情](preview/04-relic.png) | ![晴夜闲游遗物详情](preview/05-relic-moon.png) |

## 从源码编译

使用 .NET 9 SDK，并把路径替换成自己的游戏和 RitsuLib 安装目录。

~~~powershell
./build.ps1 -GameDir 'C:/Games/Slay the Spire 2' -RitsuLibDir 'C:/Mods/STS2-RitsuLib'
~~~

安装包生成在 `dist` 中。角色来自《绝区零》，本作为非官方同人模组。

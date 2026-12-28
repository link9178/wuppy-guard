# 站在妈妈身后！【瓦皮替换mod】

![封面](preview/cover.jpg)

在《杀戮尖塔 2》救下瓦皮后，德蕾琪娜会举着四叶盾陪你走下去。战斗里她会挡伤、打盹，生命值归零时会趴在盾旁。到了火堆，她会坐到你身边。你也能揪她的呆毛，松手就会弹回去。

[Steam 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3863480819) · [下载安装包](https://github.com/link9178/wuppy-guard/releases/tag/v1.1.3)

## 1.1.3 · 倒地和火堆起身

这次重做了德蕾琪娜从举盾到趴下、再从地上坐起来的动作。「破晓残昼」和「晴夜闲游」都能看到这套新动画。

- 战斗中血量归零时，她的双膝会先后落地，脚跟顺势抬起，再慢慢放下。
- 到火堆选瓦皮的「回复」，她会一手撑地，一手扶住木桩，等坐稳了再把手收回膝上。
- RitsuLib 里继续选「新版1.1.1」就行。旧版形象和瓦皮的数值、事件规则都没改。

### 往期实机截图

| 破晓残昼 | 晴夜闲游 |
| --- | --- |
| ![战斗台词 · 蓝字](preview/06-quote-sun.png) | ![战斗台词 · 棕字](preview/07-quote-moon.png) |
| ![原皮饼干遗物](preview/04-relic.png) | ![晴夜闲游饼干遗物](preview/05-relic-moon.png) |
| ![战斗举盾](preview/01-battle.png) | ![火堆休息](preview/02-camp.png) |

![拉呆毛彩蛋](preview/03-cowlick.png)

## 从源码编译

使用 .NET 9 SDK，并把路径替换成自己的游戏和 RitsuLib 安装目录。

~~~powershell
./build.ps1 -GameDir 'C:/Games/Slay the Spire 2' -RitsuLibDir 'C:/Mods/STS2-RitsuLib'
~~~

安装包生成在 `dist` 中。角色来自《绝区零》，本作为非官方同人模组。

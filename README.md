# 站在妈妈身后！【瓦皮替换mod】

在「落难瓦皮」事件里救下瓦皮，德蕾琪娜就会举着四叶盾陪你爬塔。战斗时点点她，她会告诉你「站在妈妈身后!」。如果她倒下了，到了火堆记得选瓦皮的「回复」，等她撑着木桩坐稳了，再跟她聊两句吧。

战斗和火堆里都能长按她头顶的呆毛。至于松手后会发生什么……可以试着拉远一点。

[Steam 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3863480819) · [下载 1.1.4 安装包](https://github.com/link9178/wuppy-guard/releases/download/v1.1.4/WuppyGuard-1.1.4.zip) · [使用说明](使用说明.txt)

## 1.1.4 · 火堆旁聊两句

• 在火堆旁点点德蕾琪娜，她会随机说「嗯？」「怎么了？」或「好好休息吧！」。
• 战斗中或火堆旁，趴下的她只会回一句「zzz......」。
• 长按呆毛后可以往任意方向拉。拉长时发梢会跟着转向，发丝顺着弧线延伸。她会睁着眼睛脸红，松手后呆毛会弹回去。
• 移除了 1.0.0 的旧形象和切换选项。老存档自动使用新版，两套装扮和低血量设置都保留。

这次在 Windows 版 0.115.0 单人模式下，用静默猎手实测了两套装扮。

## 实机演示

两段录像分别记录了战斗、倒地、火堆回复和互动。点击装扮名称查看 720p、60 帧的无声录像。

| [破晓残昼](https://github.com/link9178/wuppy-guard/releases/download/v1.1.4/WuppyGuard-1.1.4-sun.mp4) | [晴夜闲游](https://github.com/link9178/wuppy-guard/releases/download/v1.1.4/WuppyGuard-1.1.4-moon.mp4) |
| --- | --- |
| ![火堆对话](preview/08-camp-sun.png) | ![火堆对话](preview/09-camp-moon.png) |
| ![战斗里拉呆毛](preview/10-hair-sun.png) | ![火堆旁拉呆毛](preview/11-hair-moon.png) |
| ![战斗中倒地](preview/12-sleep-sun.png) | ![趴在火堆旁](preview/13-sleep-moon.png) |
| ![松开呆毛](preview/14-heart-sun.png) | ![横向拉动](preview/15-side-moon.png) |
| ![原皮饼干遗物](preview/04-relic.png) | ![晴夜闲游饼干遗物](preview/05-relic-moon.png) |

## 安装和设置

请同时启用 [RitsuLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295) 0.6.27 或更新版本。在 Steam 订阅本模组，或将安装包里的 WuppyGuard 文件夹放进游戏目录的 mods 下。两种方式选一种即可。

在 RitsuLib 的模组设置中找到「站在妈妈身后！【瓦皮替换mod】」，在「下次启动时的装扮」里选原始装扮（破晓残昼）或晴夜闲游。重启游戏后，角色、遗物栏和详情页的饼干头像会一起换。低血量动画默认在生命值低于 20% 时触发，可调范围为 1% 至 100%，调整后立即生效。

本模组只改变瓦皮的外观和互动，事件规则和数值照旧。角色来自《绝区零》，本作为非官方同人作品，美术由 AI 辅助制作。

## 从源码编译

使用 .NET 9 SDK，并把路径替换成自己的游戏和 RitsuLib 安装目录。

~~~powershell
./build.ps1 -GameDir 'C:/Games/Slay the Spire 2' -RitsuLibDir 'C:/Mods/STS2-RitsuLib'
~~~

安装包生成在 `dist` 中。

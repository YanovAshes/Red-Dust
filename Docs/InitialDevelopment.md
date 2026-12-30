# Red Dust · 初期目标与学习路线

**2026-12-30 · 第二阶段第 4 课已实现，下一课接入 E 键。**

在 [TestLevel](../Assets/Scenes/TestLevel.unity) 里已经能走到门前，瞄准门时辅助线变绿。现在按 E 还没有反应。[下一课的操作步骤和验收表](第二阶段笔记.md) 从这里接着做。

## 下次打开项目

1. 用 Unity **6000.6.0f1** 打开工程，进入 `Assets/Scenes/TestLevel.unity`。换设备前先确认本机的场景、脚本、图层配置和新增的 `.meta` 都已同步，避免只拿到旧版本。
2. 进入 Play，点击 Game 视图。用 WASD 移动，按住 Shift 奔跑，鼠标环绕。走过走廊，绕过障碍，把画面中心对准门。看门、看墙、看向空处时，依次应为绿、黄、红。辅助线开关在 `Player → Player Interaction → Show Game Ray`。
3. 退出 Play，打开 [Assets/Input/Player.inputactions](../Assets/Input/Player.inputactions)，在 `Player` 动作表中添加 `Interact`。角色使用这个资源，Assets 下的 `Assets/InputSystem_Actions.inputactions` 保持原样。
4. **第 5 课只验证输入和调用。** 对准门短按 E，Console 应打印一次「玩家尝试打开门」。按住不重复，松开再按才触发第二次。门板暂时保持静止。

每次只做一小节。先理解设计取舍，再改代码和 Inspector，最后进入 Play 验收。只勾选已验证的项目。

## 第一轮目标

用白盒场景完成一次第三人称越肩探索。玩家从出生点出发，穿过走廊，绕过障碍，在转角找到门。靠近并看向门时出现「按 E 开门」，按 E 后门绕侧边铰链打开，玩家可以穿过。

移动手感和室内压迫感参考《生化危机 2 重制版》。首轮先完成探索，暂缓敌人、战斗、背包和正式美术。

## 第一阶段 · 探索控制器

- [x] 拆分输入、移动与镜头控制。方向标记在 `Player/Model/Direction`，`CameraTarget` 与 `Model` 同级。
- [x] 根据镜头朝向计算水平移动，限制斜向速度，用 `Quaternion.RotateTowards` 平滑转动模型。静止时保留最后朝向。
- [x] 用 `Mathf.MoveTowards` 处理起步、加速和跑步转行走。**松开 WASD 立即停止水平位移**，保留重力。以后用动画表现收步，避免松键后继续冲向悬崖。
- [x] 搭建走廊、直角转弯、障碍和门框。Cinemachine Deoccluder 已配置环境、地面、墙和可交互物体，排除玩家。
- [ ] 后续回归时，原地转镜头 90° 再按 W，比较平视、抬头、低头及斜走速度。检查急停、反向和松开 Shift 的手感。
- [ ] 开门动作完成后，同一路线走三次，检查顶墙、贴墙转镜头、过转角和穿门框。每次只调一个参数，记录遮挡和镜头恢复情况。

## 第二阶段 · 第一次交互

| 课次 | 当前进度与验收目标 |
| --- | --- |
| 1–2 · 射线与图层 | 已实现。主相机从画面中心检测，命中墙体会阻挡后方目标。 |
| 3 · 门的旋转轴 | 已搭好。父节点 `Door` 在铰链处，门板沿局部 Z 偏移半个门宽。开门方向和通行空间留到第 6 课验证。 |
| 4 · 接口与目标 | 已实现。碰撞体变化时查找 `IInteractable`，移开视线或停用检测时清空目标。只观察不会开门。 |
| **5 · E 键交互** | **下次先做。** 接好 `Interact` 和 `TryInteract()`，一次按下只调用一次当前目标。 |
| 6 · 门绕轴旋转 | 手动测试父节点 Y 轴的 ±90°，选好方向。用协程和四元数平滑开门，开门中和已开启时拒绝重复触发。 |
| 7 · 距离、遮挡与提示 | 检查玩家到门的距离与视线。让 TextMeshPro 提示与按键执行共用同一判断，防止远程或隔墙开门。 |
| 8 · 完整验收 | 从出生点找到门、开门并通过。退出 Play 再进入，完整走两遍，记录参数和复现步骤，确认 Console 无新增错误。 |

## 当前实现与调参记录

下表取自保存的 `TestLevel` 和项目依赖。已有场景的 Inspector 数值可能与脚本默认值不同。

| 入口 | 关键配置与职责 |
| --- | --- |
| 工程依赖 | URP 17.6.0、Input System 1.20.0、Cinemachine 6.6.0 |
| [PlayerInputReader](../Assets/Scripts/Player/PlayerInputReader.cs) | 管理动作表。已有 `Move`、`Look`、`Sprint`。鼠标使用 `<Mouse>/delta`。 |
| [PlayerMovement](../Assets/Scripts/Player/PlayerMovement.cs) | 行走 4 m/s，奔跑 7 m/s，加速 15 m/s²，跑转走减速 30 m/s²，转向 360°/s，重力 −10 m/s²。 |
| Player 与 CharacterController | 出生点根节点世界 Y 为 0.5 m。模型局部 Y 为 0.9 m，缩放 (1, 0.9, 1)。碰撞体高 1.8 m，半径 0.5 m，Center Y 为 0.93 m，Skin Width 为 0.03 m。 |
| [PlayerCameraController](../Assets/Scripts/Player/PlayerCameraController.cs) | 驱动 Orbital Follow。灵敏度 0.1，CameraTarget 局部 Y 为 1.8 m，轨道半径 3 m。Rotation Composer 控制构图，主相机上的 Brain 输出画面。 |
| [PlayerInteraction](../Assets/Scripts/Player/PlayerInteraction.cs) | 主相机更新后在 `LateUpdate` 发射 10 m 射线。检测与镜头避障均选择 Environment、Ground、Wall、Interactable，排除 Player。 |
| [IInteractable](../Assets/Scripts/Interaction/IInteractable.cs) 和 [Door](../Assets/Scripts/Interaction/Door.cs) | Door 根节点同时挂 BoxCollider 和脚本，属于 Interactable 层。门当前只实现了打印日志的 `Interact()`。 |

## 验证记录

2026-12-30 在独立项目副本中进入 Play，15 项检查通过，覆盖组件初始化、掩码、门的命中点、重复检测、墙体遮挡、移开后重新识别、地面、空处和组件停用。首次测试把自身的通过提示计入命中次数，修正计数后已复测。副本启动时 Unity Search 索引另有一次越界异常，未阻断交互检查。画面手感与整段开门流程仍需人工验收。

## 后续路线（可调整）

| 阶段 | 可玩的目标 | 主要学习内容 |
| --- | --- | --- |
| 第三阶段 · 人物与动画 | 用人物替换胶囊，待机、走、跑自然过渡 | Humanoid、Avatar、Animator、Blend Tree、动画过渡。对比脚本位移与 Root Motion，再按需学习动画事件和 IK |
| 第四阶段 · 钥匙与锁门 | 找到钥匙，检查背包，打开锁门 | 物品数据、拾取、背包、门的状态与交互提示 |
| 第五阶段 · 敌人与生存 | 被发现后躲避追击，抵达出口 | NavMesh、巡逻与追击状态、潜行、生命值与伤害 |
| 更长期 | 按试玩结果选择枪械、近战和存档的顺序 | 瞄准与镜头切换、攻击判定、游戏状态保存与恢复 |

## 每日收尾

- 记录今天已验证的结果、仍有问题的操作、下次第一步。同步更新文首的当前进度。
- 用 `git status` 和 `git diff` 检查改动，包含场景、脚本、输入资源、必要的包配置和对应的 `.meta`。将本文与当天改动一起提交并推送到 GitHub。

| 日期 | 进展与验证 | 下次从哪里开始 |
| --- | --- | --- |
| 2026-12-29 | 已接通基础移动与鼠标环绕，已写入镜头相对移动逻辑。此前贴地和撞墙测试通过，调整半径后仍需复测窄门通行。 | 在 `Player/Model` 下添加红色朝向标记，练习平滑转向。 |
| 2026-12-30 | 镜头与移动拆分，门、射线和接口识别已接通。已验证门与墙之间的目标切换，E 键仍待绑定。 | 第二阶段第 5 课，添加 Interact，验证按一次只触发一次。 |

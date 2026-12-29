# Red Dust · 初期目标与学习路线

**更新于 2026-12-29 · 当前进度：基础移动与鼠标环绕已实现，下一课做角色平滑转向。**

第一轮用白盒走完一段完整的探索流程。玩家从出生点出发，以第三人称越肩视角走过狭窄走廊，绕过障碍，在转角找到一扇门。靠近并看向门时出现「按 E 开门」，按下 E 后门绕铰链打开，玩家能顺利穿过。

操作手感参考《生化危机 2 重制版》的移动分量和室内压迫感。第一轮暂缓敌人、战斗、背包和正式美术。

## 换设备后从这里开始

1. 先检查本地改动，拉取 GitHub 最新提交。用 Unity **6000.6.0f1** 打开工程，等待资源导入和脚本编译完成。
2. 打开 [TestLevel.unity](../Assets/Scenes/TestLevel.unity)。当前测试场景有地面、一面墙和绿色胶囊角色，原始 `SampleScene` 仍保留。
3. 进入 Play 模式，点击 Game 视图。用 WASD 移动、按住 Shift 奔跑、移动鼠标环绕。先确认 Console 无编译错误，再开始下一课。E 键交互尚未接入。
4. 每次只做一个小节。先讲原理和设计取舍，再写代码、配置 Inspector，最后在 Play 模式验证。**清单只勾选已通过的验收项。**

## 当前实现

| 入口 | 已有功能 |
| --- | --- |
| [Player.inputactions](../Assets/Input%20System/Player.inputactions) | 角色实际引用的输入资源。`Player` 动作表中有 `Move`、`Sprint`、`Look`。鼠标直接绑定 `<Mouse>/delta`，保留位移幅度。 |
| [PlayerInputReader.cs](../Assets/Scripts/Player/PlayerInputReader.cs) | 管理动作表的启用和停用，提供移动、观察和奔跑输入。 |
| [PlayerMovement.cs](../Assets/Scripts/Player/PlayerMovement.cs) | 每帧读取输入。将主摄像机前方和右方投影到水平面，分别归一化，合成移动方向并限制长度。合并重力后调用 `CharacterController.Move`。 |
| `Camera/CinemachineCamera` | `Look()` 驱动 `Orbital Follow` 的水平和垂直轴，`Rotation Composer` 调整构图，`Main Camera` 上的 `Cinemachine Brain` 输出画面。 |

项目另有全局输入资源 `Assets/InputSystem_Actions.inputactions`。后续给角色添加 `Interact` 时，打开上表里的 **Player.inputactions**，并在 `PlayerInputReader` 中读取。

### 调参起点

以下是当前保存的场景值，方便在不同设备上复现。最终参数等走廊测试后再定。

| 项目 | 当前值 |
| --- | --- |
| 工程依赖 | URP 17.6.0、Input System 1.20.0、Cinemachine 6.6.0 |
| 脚底与模型 | 地面顶部与 Player 根节点世界 Y 均为 0.5 m。Model 局部 Y 为 0.9 m，缩放为 (1, 0.9, 1) |
| CharacterController | 高 1.8 m，半径 0.5 m，Center Y 为 0.93 m，Skin Width 为 0.03 m |
| 移动 | 行走 3 m/s，奔跑 6 m/s，重力 −10 m/s² |
| 镜头 | CameraTarget 局部 Y 为 1.8 m，轨道半径 3 m，FOV 60°，Screen Position 为 (−0.15, 0) |
| 鼠标 | 灵敏度 0.1，水平轴循环，垂直轴范围 −10° 至 45° |

## 第一阶段 · 完善探索控制器

### 1. 角色平滑转向（下一课）

绿色胶囊绕 Y 轴旋转时看不出正面。先给外观添加方向标记，再观察转身是否符合预期。

- [ ] 在 `Player/Model` 下添加红色小方块 `ForwardIndicator`，放在本地 +Z 一侧，移除它的 Collider。
- [ ] 在 `Move()` 算出水平 `moveDirection` 后，只在有有效移动输入时用 `Quaternion.LookRotation` 求目标朝向。用 `Quaternion.RotateTowards` 按每秒角速度逐帧旋转 `Model`，将转速暴露到 Inspector。可对比 `Slerp` 的手感。
- [ ] 保持 `CameraTarget` 与 `Model` 同级。站定时环绕一圈，红色标记保持原朝向。移动时标记转向行进方向，松键后保持最后朝向。
- [ ] 镜头水平转过 90° 后按 W，角色向画面前方走。再按 A、D、S，确认能向侧面或后方转身，持续按住单个方向不会绕圈。
- [ ] 抬头和低头分别走同一段平地，确认速度一致。比较 W 与 W+D，确认斜走不会更快。

### 2. 起步、奔跑与刹车

- [ ] 当前速度会在静止、行走和奔跑间瞬间切换。先用 `Vector3.MoveTowards` 让水平速度逐渐接近目标速度，单独保留垂直重力。将加速、减速参数暴露到 Inspector。
- [ ] 依次测试起步、按住 Shift、松开 Shift、松开 WASD、反向急转。松键后能停稳，连续两次进入 Play 模式不会重复响应输入。

### 3. 走廊与镜头避障

- [ ] 在现有地面上用 Cube 补出狭窄走廊、直角转弯、障碍和门框，保留碰撞体。当前控制器直径为 1 m，门框净宽要留出通行余量。
- [ ] 学习 Layer、LayerMask 和 Cinemachine Deoccluder。让墙体参与镜头避障，排除玩家自身。
- [ ] 持续顶墙不穿透。贴墙转动镜头、绕过转角、穿过门框时，镜头不穿墙，玩家不会被墙持续遮住，离开障碍后镜头平稳恢复。
- [ ] 同一路线走三次，记录急停、转身和靠墙时的感受。每次只调一个参数，再走同一路线比较。

## 第二阶段 · 第一次交互与第一轮验收

- [ ] 在门框放置带碰撞体的门。将 `Door` 根节点放在侧边铰链处，门板作为子物体，先手动旋转验证开门方向和通行空间。
- [ ] 在角色输入资源中添加 `Interact`，类型为 Button，绑定 E，单次按下触发。让 `PlayerInputReader` 提供本帧按下状态。
- [ ] 用 `Physics.Raycast` 从画面中心选中目标，结合 `LayerMask`、`TryGetComponent` 和 `IInteractable` 获取交互对象，再检查玩家到门的距离及遮挡。
- [ ] 用 TextMeshPro 显示「按 E 开门」。移开视线、走远或被墙挡住时隐藏提示，按 E 也不能开门。
- [ ] 用协程和四元数让门绕铰链平滑打开，开门过程中防止重复触发。以后拾取物品、搜柜子、读文件可复用同一个交互接口。

**第一轮通过标准**：从出生点走过走廊，绕过障碍，看到提示后按 E 开门并穿过。退出再进入 Play 模式，能重复完成全程，Console 无新增错误。

- [ ] 完成两次全程测试，记录最终移动、镜头和门框参数，以及遗留问题的复现步骤。

## 后续路线（可调整）

| 阶段 | 可玩的目标 | 主要学习内容 |
| --- | --- | --- |
| 第三阶段 · 人物与动画 | 用人物替换胶囊，待机、走、跑自然过渡 | Humanoid、Avatar、Animator、Blend Tree、动画过渡。对比脚本位移与 Root Motion，再按需学习动画事件和 IK |
| 第四阶段 · 钥匙与锁门 | 找到钥匙，检查背包，打开锁门 | 物品数据、拾取、背包、门的状态与交互提示 |
| 第四阶段 · 敌人与生存 | 被发现后躲避追击，抵达出口 | NavMesh、巡逻与追击状态、潜行、生命值与伤害 |
| 更长期 | 按试玩结果选择枪械、近战和存档的顺序 | 瞄准与镜头切换、攻击判定、游戏状态保存与恢复 |

## 每日收尾

- 记录今天已验证的结果、仍有问题的操作、下次第一步。同步更新文首的当前进度。
- 用 `git status` 和 `git diff` 检查改动，包含场景、脚本、输入资源、必要的包配置和对应的 `.meta`。将本文与当天改动一起提交并推送到 GitHub。

| 日期 | 进展与验证 | 下次从哪里开始 |
| --- | --- | --- |
| 2026-12-29 | 已接通基础移动与鼠标环绕，已写入镜头相对移动逻辑。此前贴地和撞墙测试通过，调整半径后仍需复测窄门通行。 | 在 `Player/Model` 下添加红色朝向标记，练习平滑转向。 |

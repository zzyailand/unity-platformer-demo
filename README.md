# Unity 2D 平台跳跃关卡 Demo · 导入与搭建说明

## 兼容版本
- Unity 2021.3 LTS 及以上（2022.3 / Unity 6 均可），使用经典 Input Manager，不依赖新 Input System 包。
- 模板选择：新建项目时选 **2D Core / 2D** 模板。

## 目录说明
```
unity-platformer-demo/
├─ Assets/
│  ├─ Scripts/
│  │  ├─ GameManager.cs        全局管理：计数、生命、重生、通关判定、UI
│  │  ├─ PlayerController2D.cs 玩家移动、跳跃、地面检测、朝向翻转
│  │  ├─ Collectible.cs        可收集晶体
│  │  ├─ Hazard.cs             尖刺 / 危险物
│  │  ├─ Checkpoint.cs         检查点
│  │  ├─ GoalTrigger.cs        终点触发器
│  │  ├─ CameraFollow2D.cs     相机平滑跟随
│  └─ Design/
│     ├─ 关卡设计案_郑中一.md    关卡方案、分段、难度曲线与反馈设计
│     └─ 关卡配置表.csv          平台 / 晶体 / 尖刺 / 检查点 / 终点清单
└─ README.md
```

## 搭建步骤（约 15 分钟跑通）

1. **新建项目**：Unity Hub 新建 2D 项目，把 `Assets/Scripts` 整个文件夹复制进项目的 `Assets` 目录。
2. **地面与平台**：用精灵或白色方块搭建平台，每个加 `BoxCollider2D`，层级（Layer）归入 `Ground`。
3. **玩家**：
   - 建一个方块精灵，加 `Rigidbody2D`（冻结旋转 Gravity 设 3）、`BoxCollider2D`，Tag 设为 `Player`；
   - 挂 `PlayerController2D`，`Ground Layer` 选 Ground；
   - 在玩家下建一个子物体作为 `groundCheck`（脚底位置），拖到脚本的 Ground Check 字段。
4. **晶体**：精灵 + `CircleCollider2D`（勾选 Is Trigger）+ `Collectible` 脚本，按配置表摆放。
5. **尖刺**：精灵 + `Collider2D`（Is Trigger）+ `Hazard` 脚本。
6. **检查点**：物体 + `Collider2D`（Is Trigger）+ `Checkpoint` 脚本。
7. **终点**：旗帜物体 + `Collider2D`（Is Trigger）+ `GoalTrigger` 脚本。
8. **全局管理**：场景里建空物体命名 `GameManager`，挂 `GameManager` 脚本，把玩家拖到 Player 字段。
9. **相机**：主相机挂 `CameraFollow2D`，Target 拖入玩家。
10. **UI**：Canvas 下建 3 个 `Text`（晶体进度、生命、提示），拖到 GameManager 对应字段；在 GameManager 设 `Required Collectibles = 5`、`Max Health = 3`。

## 操作
- A / D 或方向键：左右移动
- 空格：跳跃

## 调试要点
- 玩家跳不起来：检查 `groundCheck` 是否在脚底、Ground Layer 是否选对、`isGrounded` 是否为真。
- 触发器不生效：确认碰撞体勾选 Is Trigger，且玩家 Tag 为 `Player`。
- 编译报错：优先核对组件是否齐全（玩家需 Rigidbody2D + Collider2D + SpriteRenderer）。

## 简历可用素材
- 运行画面截图、通关录屏；
- 本设计案与配置表作为关卡策划作品附件；
- 可在简历中写：使用 Unity 独立完成 2D 平台跳跃关卡原型，含平台动线、收集物、危险物、检查点与终点判定，完成参数调试与 UI 反馈。

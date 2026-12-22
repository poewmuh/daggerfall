# Архитектура

## Слои

| Слой | Где | Что делает |
|---|---|---|
| Application | `Scripts/Game/Application` | DI-скоупы, загрузка сцен (Addressables), сохранения, GUI (окна, оверлеи, загрузка), обёртка над Input System |
| Gameplay (ECS) | `Scripts/Game/Gameplay` | Вся игровая логика на Morpeh: компоненты, трейты, системы, фичи |
| View | `Gameplay/View`, binds в фичах | Связь сущности с GameObject: `EntityInitializer`, `IEntityBind`, `AgentAuthoring` |
| UI | `Scripts/Game/Overlays`, `Scripts/Game/Windows` | Canvas-оверлеи и окна. Данные из ECS получают через MessagePipe |

## DI-скоупы (VContainer)

- **`SystemLifetimeScope`** — корневой, живёт всё время (DontDestroyOnLoad). Регистрирует: MessagePipe (+ `GlobalMessagePipe`), `IInputSystem`, `ISceneSystem`, `IAssetLoader` (Addressables), `IGUISystem`, `IWindowSystem`, `IOverlaySystem`, `ILoadingSystem`, сохранения, аудио, основную `Camera`, `ScenesConfig`.
- **`GameplayLifetimeScope`** — на сцене геймплея. Автоинъекция в `[INITIALIZATION]`, `[MANAGERS]`, `[ACTORS]`. Собственных регистраций пока нет.
- MessagePipe зарегистрирован открытыми generic'ами: `IPublisher<T>` / `ISubscriber<T>` резолвятся для любого `T` без отдельной регистрации.

## Поток запуска

1. Сцена `Bootstrap` → `IntroShower` → `ISceneSystem.LoadMainMenu()`.
2. `MainMenuWindow` → загрузка или создание сейва → `ISceneSystem.LoadGameplay(levelIndex)`. Сцены берутся из `ScenesConfig` по индексу уровня; уровень 0 — `TestGameplay`.
3. На сцене геймплея `GameplayEntry : SceneEntryPoint` в `Start` ждёт `ISceneSystem.WaitUntilLoaded` (основная и дополнительные сцены уровня) и вызывает `Initialize`:
   - берёт оверлеи сцены в аренду (`_usingOverlays`, через `IOverlaySystem`); порядок в списке = порядок отрисовки;
   - `_world = World.Create(); _world.UpdateByUnity = true;`;
   - находит агентов, расставленных на сцене (`FindObjectsByType<AgentAuthoring>`);
   - регистрирует фичи в порядке `GameplayOrder`;
   - подписывается на `PlayerDiedMessage` и вызывает `ISceneSystem.ReloadGameplay()`.
4. `GameplayEntry.OnDestroy` → `_world.Dispose()`: системы освобождаются, подписки на ввод снимаются, view удаляются. Затем `SceneEntryPoint.OnDestroy` освобождает аренды оверлеев, и они уничтожаются.

Если запустить `TestGameplay` прямо из редактора, сейва нет. Тогда `ReloadGameplay` грузит уровень 0 и ничего не сохраняет.

## Мир ECS и порядок групп

`GameplayOrder` задаёт порядок групп. Внутри фазы Unity (FixedUpdate / Update / LateUpdate / cleanup) группы выполняются по возрастанию order, системы внутри группы — в порядке добавления.

| Order | Группа | Fixed | Update | Late | Cleanup |
|---|---|---|---|---|---|
| 0 | Spawn | | инициализаторы: игрок, агенты сцены | | |
| 100 | View | | CreateView, ViewToPosition | Billboard | DestroyView |
| 200 | Input | | инициализаторы-подписчики на `InputEvents` | | |
| 210 | Perception | | Perception | | |
| 220 | Ai | | Context, Scoring, Selection, Aim, Wander/Chase/Attack executors, cleanup `AiActivated` | | AiActionOwnerDestroy |
| 230 | Navigation | | NavPath, NavFollow, NavIdle | | |
| 300 | VelocityReset | ResetVelocity | | | |
| 400 | Dash | Cooldown, Start, Velocity, End, cleanup `DashRequest` | | | |
| 500 | Movement | MovementAvailability, MoveDirectionToVelocity | CameraRelativeInput, CameraFacing, FaceMoveDirection | | |
| 550 | Grounding | GroundProbe, GroundedVelocity | | | |
| 600 | VelocityApply | FallVelocity, VelocityToRigidbody | | | |
| 700 | Combat | | CameraAim, AttackInterrupt, Recovery, Swing, MeleeHit, Charge, Start, WeaponPresentation, cleanup `AttackHit`/`AttackRequest` | | WeaponOwnerDestroy |
| 750 | Interaction | | Reveal, Focus, Interact, cleanup `InteractRequest` | Marker | cleanup `Interacted` |
| 755 | Objectives | | BonfireIgnite, BonfireObjective, LevelExit | | |
| 760 | Mechanisms | | Lever, SecretButton, ActivationConditions, двери, cleanup запросов двери, SecretWall, PoseMotion | | |
| 800 | Damage | | Immunity, FactionFilter, Apply, Death, DestroyOnDeath, PlayerDeathNotify | | DamageEventCleanup, cleanup `Died`/`DamageTaken` |
| 900 | Feedback | | PlayerHealthNotify, PlayerDamageNotify, DeathPresentation, ModelFacing, AgentAnimation | HitFlash | |
| 910 | Footsteps | | Footstep | | |
| 10000 | Destroy | | | | DestroyEntities |

Ключевые инварианты:
- Конвейер скорости: Reset (300) → источники скорости (Dash 400, Movement 500) → вертикаль от земли (Grounding 550) → Apply (600). Новый источник скорости (отбрасывание, рывок) — отдельная группа между 300 и 600.
- `DashStart` идёт до `MovementAvailability`, иначе в первый тик даша примешается обычное движение.
- Восприятие → ИИ → навигация идут в Update до Movement. `MoveDirection`, записанный в Update, читается в следующем fixed-тике.
- Удаление сущностей: `DestroySelfRequest` → DestroyView (100) → удаление детей (220, 700) → DestroyEntities (10000). Всё в cleanup-фазе того же кадра.

## Модель сущностей

```
Агент (игрок или враг)
├─ Position, View, [AssetPath]
├─ Movement:   MoveSpeed, Velocity, MoveDirection, FacingDirection, MovementBlockers, RigidbodyComponent (bind)
├─ Control:    PlayerControlled + InputMoveDirection  |  AiBrain + AiContext
├─ Faction:    Faction (FactionDefinition)
├─ Dash:       DashParameters, [Dashing], [DashCooldown], [DashRequest]
├─ Combat:     EquippedWeapon → (оружие), AttackIntent, AimRay, ActionBlockers, [AttackRequest]
├─ Damage:     Health, DamageImmunity, [DamageTaken], [Dead], [Died], [DestroyOnDeath]
├─ Feedback:   [PublishedHealth] (игрок), [HitFlashView] или [AgentAnimationParameters + AgentAnimationView]
├─ Perception: PerceptionParameters, PerceivedTarget
└─ Navigation: NavAgent, NavPath, [NavDestination], [NavArrived]

Оружие (отдельная сущность)
├─ WeaponOwner → агент
├─ AttackTiming, WeaponDamage, [ChargeAttack], [MeleeHit], WeaponPresentationRef
└─ фазы: [AttackCharging] | [AttackSwing] | [AttackRecovery], одноразовый [AttackHit]

Действие ИИ (отдельная сущность на каждое действие агента)
├─ AiAction { Owner, Weight, Considerations, Score }
├─ WanderAction | ChaseAction | AttackAction | ...
└─ [AiActive], одноразовый [AiActivated]

DamageEvent (сущность-событие, живёт один кадр)
```

## Конфиги и создание сущностей

- `EntityConfig<TTrait> : ScriptableObject` — список `[SerializeReference] TTrait[]` с валидацией TriInspector (пустые слоты, дубли) и методом `Install(entity, world)`.
  - `AgentConfig : EntityConfig<IAgentTrait>`
  - `WeaponConfig : EntityConfig<IWeaponTrait>` + id, отображаемое имя, `WeaponType`.
- `world.CreateAgent(config, position)` (`AgentFactory`) создаёт сущность, ставит `Position` и устанавливает трейты.
- Игрок создаётся из `GameplayEntry._playerConfig` (`AgentSpawnInitializer`, пока в `Vector3.zero`).
- Агенты, расставленные на сцене, — это GameObject с `AgentAuthoring` (ссылка на `AgentConfig`) и `EntityInitializer`. `SceneAgentSpawnInitializer` создаёт им сущности и привязывает существующий GameObject как view.
- Интерактивные объекты на сцене — GameObject с `SceneEntityAuthoring` и `EntityInitializer`. `SceneEntitySpawnInitializer` создаёт им сущности, все данные приходят из binds.
- Агенты из префабов: `ViewTrait` кладёт `AssetPath`, `CreateViewSystem` инстанцирует префаб через Addressables.

## Мост ECS → UI

Правило: **состояние** публикуется только при изменении, **событие** — один раз в момент события. Последнее опубликованное состояние хранится компонентом на сущности (`PublishedWeaponPresentation`, `PublishedHealth`), поэтому новый мир после перезапуска публикует начальное состояние в первый же кадр.

| Сообщение | Вид | Кто публикует | Кто слушает |
|---|---|---|---|
| `WeaponPresentationMessage` | состояние | `WeaponPresentationSystem` | `WeaponOverlay` |
| `PlayerHealthMessage` | состояние | `PlayerHealthNotifySystem` | `HealthBarView` (HUD) |
| `PlayerDamagedMessage` | событие | `PlayerDamageNotifySystem` | `DamageVignetteView` (HUD) |
| `BonfireProgressMessage` | состояние | `BonfireObjectiveSystem` | `BonfireCounterView` (HUD) |
| `LevelCompletedMessage` | событие | `LevelExitSystem` | `GameplayEntry` |
| `SubtitleMessage` | событие | `DoorLockedNotifySystem` | `SubtitleOverlay` |
| `PlayerDiedMessage` | событие | `PlayerDeathNotifySystem` | `GameplayEntry`, позже экран смерти |

### Жизнь оверлеев

- Оверлеи — префабы в Addressables (ключ = имя `OverlayType`), инстанцируются через `IObjectResolver` корневого скоупа (инъекция во всю иерархию) в контейнер `OverlaysGUI` корневого Canvas.
- `IOverlaySystem.CreateOverlay(type)` возвращает **аренду** (`IDisposable`). `OverlaySystem` считает ссылки: первая аренда создаёт экземпляр, освобождение последней уничтожает его и отпускает ассет. Повторное освобождение аренды безопасно.
- `SceneEntryPoint` берёт аренды на оверлеи из `_usingOverlays` и освобождает их в `OnDestroy`, поэтому оверлеи живут ровно столько, сколько сцена. После перезапуска создаются новые экземпляры с новыми подписками.
- Порядок отрисовки задаётся порядком в `_usingOverlays` (порядок соседей в `OverlaysGUI`).

## Структура папок

```
Assets/_Project/
  Configs/Gameplay/        AgentConfig игрока и врагов, Weapons/ (WeaponConfig, WeaponPresentation), Factions/
  Configs/System/          ScenesConfig
  Prefabs/Gameplay/Actors/ PlayerAvatar (Rigidbody, капсула, CinemachineCamera на оси капсулы)
  Prefabs/GUI/Overlays/    оверлеи (Addressables-ключ = имя OverlayType)
  Scenes/                  Bootstrap, MainMenu, TestGameplay (NavMeshSurface, Skeleton), TestGameplay_LevelArt
  Scripts/Game/Application
  Scripts/Game/Gameplay/<Feature>
  Scripts/Game/Overlays, Windows
Docs/
```

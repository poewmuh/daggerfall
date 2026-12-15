# Взаимодействие и механизмы

## Поток

```
E → InteractRequest (игрок) → InteractSystem → Interacted (объект в фокусе) → LeverSystem / SecretButtonSystem / двери
Activated (рычаг, кнопка) → ActivationConditionsSystem → ConditionsMet (дверь, секретная стена) → реакция
```

- `Gameplay/Interaction` (750) — точки, фокус, нажатие. Не знает, что именно произойдёт.
- `Gameplay/Mechanisms` (760) — двери, рычаги, кнопки, стены. Источники не знают о целях, цель хранит список своих условий.

## Точки

- `InteractableBind` — ссылки на маркер и `InteractionConfig`.
- `InteractionConfig` (`Configs/Gameplay/Interaction`): `Reveal Radius` (видна точка), `Use Radius` (можно нажать E), `Focus Angle`. Радиусы считаются от камеры до маркера. Новый тип взаимодействия — новый ассет: Create → _Project → Gameplay → Interaction Config.
- Точка видна у всех объектов в радиусе, если маркер не закрыт геометрией. На объекте в фокусе точка сменяется на «E».
- Фокус — ближайший к центру взгляда маркер в пределах `Use Radius` и `Focus Angle`. E срабатывает только на нём.
- Маркер (`Prefabs/Gameplay/Interaction/InteractionMarker`) — объект мира, а не UI. Размер на экране постоянный, рисуется поверх геометрии.

| Конфиг | Объекты | Точка | E | Угол |
|---|---|---|---|---|
| `DefaultInteractionConfig` | `DOOR`, `DOOR_LOCKED`, `LEVER_FULL` | 5 м | 1.5 м | 35° |
| `SecretInteractionConfig` | `SECRET_BUTTON` | 1.5 м | 1 м | 35° |

## Механизмы

- **Дверь** (`DoorBind`) открывается в сторону от игрока, в том числе когда её открывает рычаг.
- **Запертая дверь** — дверь с `ActivationConditionsBind`. Пока условия не выполнены — `DoorLocked`, E показывает субтитр. Условия выполнились — открывается сама и работает как обычная. Перестали выполняться — закрывается и запирается.
- **Рычаг** (`LeverBind`) переключает `Activated`.
- **Секретная кнопка** (`SecretButtonBind`) утапливается, ставит `Activated` и навсегда `InteractionDisabled`.
- **Секретная стена** (`SecretWallBind`) при выполненных условиях один раз опускается до локального `y = -2`.
- Все движения — один компонент `PoseMotion`.
- Пустой список условий считается невыполненным.

## Как связать объекты

1. У цели (`DOOR_LOCKED`, `SECRET_WALL_DOOR`) в `ActivationConditionsBind` добавь `SourceActivatedCondition`.
2. В `Source` укажи `EntityInitializer` рычага или кнопки. Источник и цель должны быть в одной сцене.
3. Несколько условий — нужны все. Один источник может стоять в условиях нескольких целей.

Новое условие (ключ, убитый босс) — новый класс `IActivationCondition`.

## Субтитры

`SubtitleMessage { LocalizedString }` → `SubtitleOverlay`. Тексты — таблица `Subtitles` (Unity Localization, en и ru), текст запертой двери задаётся в `DoorBind`. Шрифт с кириллицей — `Content/Fonts/PtSerifCyrillic SDF`.

## Ограничения

- NavMesh не знает о дверях: враги их не открывают, закрытая дверь не перестраивает путь.
- Состояние механизмов не сохраняется.
- «E» — надпись в префабе маркера, для геймпада не меняется.

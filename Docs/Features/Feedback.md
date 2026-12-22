# Обратная связь и анимация агентов

Реакции на попадание используют одноразовый факт `DamageTaken { Amount, Direction }`, который ставит `DamageApplySystem` (`Damage.md`). В нём реально снятое здоровье после неуязвимости и фракций.

## Группа Feedback (900)

| Тип | Система | Что делает |
|---|---|---|
| Update | `PlayerHealthNotifySystem` | `PlayerControlled` + `Health`: публикует `PlayerHealthMessage { Current, Max }`, когда значение отличается от `PublishedHealth` |
| Update | `PlayerDamageNotifySystem` | `PlayerControlled` + `DamageTaken`: публикует `PlayerDamagedMessage { Amount, NormalizedAmount }` (доля от `Max`) |
| Update | `DeathPresentationSystem` | По `Died` запускает падение и снимает `AgentAnimationView` до следующих систем |
| Update | `ModelFacingSystem` | Поворачивает дочернюю модель по `FacingDirection` |
| Update | `AgentAnimationSystem` | Выбирает позу по горизонтальной скорости и замаху оружия |
| Late | `HitFlashSystem` | `HitFlashView`: при `DamageTaken` перезапускает таймер, затем красит `SpriteRenderer.color` от `FlashColor` к `BaseColor` |

`HitFlashSystem` — late-система: `DamageTaken` появляется в Update группы Damage (800), а группа View (100) идёт раньше.

## Анимация 3D-агента

1. Создай `_Project/Gameplay/Agent Animation Config`. Укажи контроллер, полные пути четырёх состояний первого слоя и имя float-параметра для Motion Time атаки. Переходы выполняют системы Feedback.
2. В `AgentConfig` добавь `AgentAnimationTrait` и назначь конфиг. При создании агента трейт запишет в `AgentAnimationParameters` контроллер, хеши и настройки переходов и поворота.
3. На корне поставь `AgentAnimationBind`, укажи Animator прямого потомка с выключенным root motion. Bind назначит контроллер, проверит наличие состояний и тип параметра и передаст ссылку через `AgentAnimationView`.

У `SkeletConfig` назначен `Configs/Gameplay/SkeletAnimationConfig.asset`. Смешивание занимает 0,1 с. `Turn Degrees Per Second` равен 0 для мгновенного поворота. Положительное значение ограничивает угловую скорость модели в градусах за секунду. Восприятие и луч удара от этого не меняются. Изменения конфига применяются при следующем создании агента.

- `Idle` и `Walk` зациклены. Выбор зависит от горизонтальной составляющей `Velocity`.
- `Attack` имеет приоритет при `AttackSwing` экипированного оружия. Motion Time читает float `AttackProgress`. Значение даёт `AttackSwing.GetProgress`, общий для урона, модели и оверлея оружия.
- `Death` по `Died` прерывает любую позу. При `DestroySelfRequest` система отделяет модель с сохранением мировой позы до очистки корня. Снимает `AgentAnimationView`, дальше незакольцованный клип доигрывает самостоятельно.

## Вспышка спрайта

`HitFlashBind` на view врага: `_renderer`, `_flashColor` (по умолчанию `(1, 0.2, 0.2)`), `_duration` (0.2 с). Ставит `HitFlashView { Renderer, BaseColor, FlashColor, Duration, TimeRemaining }`, при `Unbind` возвращает исходный цвет.

Цвет умножается на текстуру, поэтому работает красный тинт. Белая вспышка требует своего шейдера.

## HUD

Префаб `Prefabs/GUI/Overlays/HudOverlay` (Addressables `HudOverlay`, `OverlayType.HudOverlay`), подключён в `TestGameplay` после `WeaponOverlay` и рисуется поверх него.

```
HudOverlay            Canvas (вложенный)
├─ DamageVignette     Canvas (вложенный), Image (DamageVignette.png, красный), CanvasGroup, DamageVignetteView
└─ HealthBar          левый нижний угол, 420×28, Image-фон, HealthBarView
   └─ FillArea        отступ 4
      └─ Fill         Image; ширина = anchorMax.x
```

| View | Слушает | Поведение |
|---|---|---|
| `HealthBarView` | `PlayerHealthMessage` | `Fill.anchorMax.x = Normalized`. Работает с любым спрайтом, включая sliced |
| `DamageVignetteView` | `PlayerDamagedMessage` | Альфа `CanvasGroup` прыгает до `lerp(_minAlpha 0.35, _maxAlpha 0.85, NormalizedAmount / _fullIntensityDamage 0.25)` и гаснет за `_fadeDuration` 0.45 с (DOTween) |

Виньетка — сгенерированная радиальная текстура `Content/Sprites/UI/DamageVignette.png` (белая, прозрачный центр), цвет задаётся `Image.color`. Её можно заменить, не трогая код.

Вёрстка — рабочий каркас: внешний вид меняется в префабе, логика от него не зависит.

## Точки расширения

- Отбрасывание — источник скорости по `DamageTaken.Direction`.
- Индикатор направления удара — добавить направление в `PlayerDamagedMessage`.
- Новый элемент HUD — дочерний объект `HudOverlay` со своим view и подпиской.

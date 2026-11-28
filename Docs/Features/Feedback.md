# Обратная связь при попадании

Всё строится на одноразовом факте `DamageTaken { Amount, Direction }`, который ставит `DamageApplySystem` (`Damage.md`). В нём реально снятое здоровье после неуязвимости и фракций.

## Группа Feedback (900)

| Тип | Система | Что делает |
|---|---|---|
| Update | `PlayerHealthNotifySystem` | `PlayerControlled` + `Health`: публикует `PlayerHealthMessage { Current, Max }`, когда значение отличается от `PublishedHealth` |
| Update | `PlayerDamageNotifySystem` | `PlayerControlled` + `DamageTaken`: публикует `PlayerDamagedMessage { Amount, NormalizedAmount }` (доля от `Max`) |
| Late | `HitFlashSystem` | `HitFlashView`: при `DamageTaken` перезапускает таймер, затем красит `SpriteRenderer.color` от `FlashColor` к `BaseColor` |

`HitFlashSystem` — late-система: `DamageTaken` появляется в Update группы Damage (800), а группа View (100) идёт раньше.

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

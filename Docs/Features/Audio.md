# Звук

- `IAudioSystem` (`UnityAudioSystem`) — разовые звуки в мире, музыка, фон. Источники для разовых звуков переиспользуются.
- `SoundConfig` (`Configs/Audio`) — клипы, громкость, разброс тона, дальность. Если клипов несколько, берётся случайный. Создать: Create → _Project → Audio → Sound Config.
- Системы ECS получают `IAudioSystem` в конструктор.

| Событие | Конфиг | Где подключено |
|---|---|---|
| Шаги игрока | `FootstepSound` | `FootstepsTrait` в `PlayerConfig`, шаг каждые 1.5 м по земле |
| Дверь | `DoorOpenSound`, `DoorCloseSound`, `DoorLockedSound` | `DoorSoundsBind` |
| Рычаг | `LeverOnSound`, `LeverOffSound` | `ActivationSoundsBind` |
| Секретная кнопка | `SecretButtonSound` | `ActivationSoundsBind` |
| Костёр зажжён | `BonfireIgniteSound` | `ActivationSoundsBind` |
| Костёр горит | `BonfireLoopSound` | `LoopingSound` на `FireLight` в `BONFIRE` |
| Секретная стена | `SecretWallSound` | `SecretWallSoundBind` |
| Фон уровня | `DungeonAmbient` | `GameplayEntry` |

`ActivationSoundsBind` подходит любому объекту, который включается по E.

## Файлы

Исходники — `Content/SFX/Ambients`, нарезка — `Content/SFX/Cuts` (моно). `door_close` — перевёрнутый `door_open`.

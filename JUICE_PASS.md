# Juice Pass (Assignment 13) — что сделано и что сделать в Unity

## Уже в коде

| Событие | Частицы | Flash | Shake | Hit stop |
|---|---|---|---|---|
| Пуля попала в босса (`Bullet` → `Boss.TakeHit`) | FX_Hit (искры) | да | 0.15 s / 0.10 | 0.05 s |
| Босс побеждён (`Boss.LoadWinLater`) | FX_BossDeath | — | 0.4 s / 0.30 | 0.08 s |
| Игрок получил урон (`Health.TakeDamage`) | FX_PlayerHurt | да | 0.2 s / 0.15 | 0.05 s |
| Игрок умер (`Health.DeathRoutine`) | FX_PlayerDeath | — | 0.3 s / 0.25 | — |
| Монета (`Player2D.OnTriggerEnter2D`) | FX_Coin | — | — | — |
| Сердце / лечение (`Health.Heal`) | FX_Heart | — | — | — |
| Прыжок и приземление (`Player2D`) | FX_Dust | — | — | — |
| Экран Win (`FpsCounter.WinCelebration`) | FX_Win (конфетти) | — | — | — |

Скрипты: `Assets/Script/Juice/` — `CameraShake`, `HitStop`, `HitFlash`, `JuiceFx`, `JuiceLibrary`, `JuiceSwitch`, `FpsCounter`.
Editor-инструмент: `Assets/Editor/JuiceSetup.cs` (меню **Tools → Juice Pass**).

Как связано (для script map в видео):
```
Bullet ──hit──► Boss.TakeHit ─┬► JuiceFx.Hit / BossDeath  (Resources/JuiceLibrary → prefabs FX_*)
Enemy/Hazard ─► Health.TakeDamage ─┼► HitFlash.Flash()   (MaterialPropertyBlock → _FlashAmount в Shader Graph)
Player2D (coin, jump, land) ───────┼► CameraShake.Shake() (на Main Camera, после CameraFollow)
                                    └► HitStop.Freeze()    (Time.timeScale 0 → WaitForSecondsRealtime → 1)
PauseManager.SetPaused ──► HitStop.Cancel()  (пауза главнее заморозки)
FpsCounter (кнопка FX ON/OFF) ──► JuiceSwitch.On ──► все эффекты + все Volume
```

## Шаг 1. Запусти инструмент
Unity → **Tools → Juice Pass → Set Up Everything**. Он создаст:
- `Assets/Prefabs/FX/FX_*.prefab` — 8 эффектов (Looping off, Stop Action Destroy, Max Particles ≤ 100, burst, fade, shrink);
- `Assets/Art/FX/FX_Additive.mat`, `FX_Alpha.mat` (URP Particles Unlit, Transparent), `SoftDot.png`;
- `Assets/Resources/JuiceLibrary.asset` — ссылки на префабы;
- `Assets/Settings/JuicePostFX.asset` — Bloom (threshold 1, intensity 0.6, HQ off, Downscale Quarter), Color Adjustments (contrast +12, saturation +8, тёплый фильтр), Vignette (0.25 / 0.4);
- в каждой сцене из Build Settings: объект **Juice Volume** (Global) и галочка **Post Processing** на камере.

Потом открой префабы в Inspector и подкрути цвета под свой стиль — это твоё решение.

## Шаг 2. Shader Graph HitFlash (собери руками, ~5 минут)
1. ПКМ на `Assets/Shaders` → **Create → Shader Graph → URP → Sprite Unlit Shader Graph**, имя **`HitFlash`** (точно так: код ищет `Shader Graphs/HitFlash`).
2. Blackboard (+):
   - **Texture2D** `MainTex`, в Graph Inspector **Reference = `_MainTex`**;
   - **Float** `FlashAmount`, **Reference = `_FlashAmount`**, Mode **Slider 0…1**, Default 0.
3. Ноды:
   - `MainTex` → **Sample Texture 2D** (Texture);
   - **Lerp**: A = RGBA из Sample Texture 2D, B = **Color** белый (1,1,1), T = `FlashAmount`;
   - Lerp Out → **Fragment Base Color**;
   - Sample Texture 2D **A** → **Fragment Alpha** (прозрачное остаётся прозрачным).
   - Чтобы работал цвет Sprite Renderer: добавь **Vertex Color** и **Multiply** (RGBA текстуры × Vertex Color) перед Lerp A, и Vertex Color A × текстура A → Alpha.
4. **Save Asset**. В превью двигай `FlashAmount` — спрайт должен белеть.
5. **Tools → Juice Pass → 4. Apply HitFlash Material** — создаст `Assets/Art/FX/HitFlash.mat` и поставит его на Player и Boss.
   До этого `HitFlash` красит спрайт в красный (fallback).

## Шаг 3. Проверь
- Play: стреляй в босса (Level3) — искры, белая вспышка, тряска, микро-заморозка.
- Пауза сразу после попадания → игра должна остаться на паузе.
- Кнопка **FX ON/OFF** сверху по центру выключает всё (для before/after). Рядом счётчик FPS (зелёный ≥ 30).
- Частицы не перекрывают врагов, джойстик и кнопки? Если перекрывают — уменьши count / size в префабе.

## Шаг 4. Доказательства (агент это не сделает)
1. File → Build Profiles → Android → **Development Build** + **Autoconnect Profiler** → Build And Run.
2. Скрин FPS-счётчика на телефоне в самый «жаркий» момент (бой с боссом).
3. Window → Analysis → **Profiler** подключён к телефону — один скрин.
4. Видео 2–3 мин на английском: одна и та же атака FX OFF (~10 s) и FX ON (~10 s), 5+ событий, Shader Graph, script map (схема выше).
5. Обнови `DECISIONS.md` своими словами, сделай коммиты.

# Unity Platformer (AITU)

2D pixel platformer на Unity: исследование подземелья, бой со скелетами, сбор монет, магазин и переключение дня/ночи с подсветкой факелов.

## Скриншот

<img width="1536" height="1024" alt="SCULLY_Transparent" src="https://github.com/user-attachments/assets/fde951e2-72a5-46c2-b973-b266b8b7760b" />

## Геймплей

- Перемещение по уровню (WASD / стрелки)
- Стрельба стрелами в сторону последнего движения
- Враги, спавнящиеся на карте
- Сбор монет и покупка улучшения у NPC (открывает телепорт по лестнице)
- Пауза и меню настроек
- Режимы **Day** / **Night** в настройках (сохраняются между запусками)

### День и ночь

| Режим | Описание |
|--------|----------|
| **Day** | Светлое небо, обычная подсветка уровня |
| **Night** | Тёмное небо, приглушённый фон, **оранжевый пол**, свечение у факелов на стенах и свечей на платформах |

Переключение: `Escape` → **Settings** → кнопки **Day** / **Night**.

## Управление

| Действие | Клавиша |
|----------|---------|
| Движение | `W` `A` `S` `D` или стрелки |
| Выстрел | `Space` |
| Взаимодействие (магазин) | `E` |
| Пауза | `Escape` |

## Сцены

| Сцена | Путь |
|--------|------|
| Главное меню | `Assets/Scenes/Main Menu.unity` |
| Игра | `Assets/Scenes/Game Scene.unity` |

## Основные скрипты

| Скрипт | Назначение |
|--------|------------|
| `PlayerController` | Движение и стрельба |
| `PlayerHealth` | Здоровье игрока |
| `Enemy` / `EnemySpawner` | Враги |
| `Coin` / `CoinManager` | Монеты и UI |
| `ShopNPC` / `LadderTeleport` | Магазин и лестница |
| `PauseMenu` | Пауза и настройки |
| `DayNightController` | День / ночь, цвет пола |
| `DayNightSettingsUI` | Кнопки Day / Night в UI |
| `TorchLightManager` / `TorchNightGlow` | Свечение факелов и свечей ночью |
| `VictoryManager` | Победа / возврат в меню |
| `MainMenu` | Старт и выход |

## Стек

- **Unity** `6000.3.12f1` (Unity 6)
- **C#**
- **2D** Tilemap, Sprite, Physics2D
- **TextMesh Pro** для UI

## Запуск проекта

### Требования

- [Unity Hub](https://unity.com/download) с редактором **6000.3.x** (или совместимой версией Unity 6)
- Git

### Установка

```bash
git clone https://github.com/bekhop2006/Unity_platformer_aitu.git
cd Unity_platformer_aitu
```

1. Открой папку проекта через **Unity Hub** → **Open**.
2. Дождись импорта ассетов.
3. Открой `Assets/Scenes/Main Menu.unity` и нажми **Play**.

## Структура проекта

```
Assets/
├── Scenes/           # Main Menu, Game Scene
├── Scripts/          # Игровая логика
├── Animations/
├── Tilepallet/       # Тайлсеты уровня
└── Downloaded/       # Pixel art ассеты (dungeon, torches, UI)
```

## Авторы

**Нариман Қайдар** и **Нұрбақыт Абдықасым**

---

Основано на pixel dungeon assets и доработано под курс / проект AITU.

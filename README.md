# Survival Horror — Лабораторная работа №4

## Описание проекта

3D-прототип Survival Horror от первого лица, разработанный на Godot Engine 4.7 с использованием C#.

Игрок исследует локацию, собирает записки, читает книги, взаимодействует с предметами и избегает Призрака.

## Запуск

1. Установить Godot Engine 4.7 .NET и .NET SDK.
2. Клонировать репозиторий:
   ```bash
   git clone https://github.com/melfdebt/surv_horror_lab4.git
   ```
3. Открыть файл `project.godot` через Godot Project Manager.
4. Запустить проект клавишей F5.

## Управление

| Клавиша | Действие |
|---|---|
| WASD | Перемещение |
| Мышь | Обзор |
| E | Взаимодействие |
| Q | Закрыть панель чтения |

## Игровые механики

- **Записки:** 8 объектов. Подбор увеличивает счётчик. Сбор всех записок завершает игру победой.
- **Книги:** 3 объекта с разными текстами. При взаимодействии открывается панель чтения, движение блокируется.
- **Мебель:** 5 разрушаемых объектов с системой здоровья.
- **Ключи и замки:** ключи подбираются в инвентарь и используются для открытия двери и дневника.
- **Призрак:** патрулирует локацию, обнаруживает и преследует игрока, атакует разрушаемые предметы. При контакте с игроком наступает поражение. Получение урона временно замедляет Призрака.

## Структура проекта

```text
surv_horror_lab4/
├── resources/
├── scenes/
│   ├── Door.tscn
│   ├── book.tscn
│   ├── furniture.tscn
│   ├── ghost_enemy.tscn
│   ├── key.tscn
│   ├── locked_diary.tscn
│   ├── note.tscn
│   ├── player.tscn
│   └── scene.tscn
├── scripts/
│   ├── components/
│   │   ├── MoveComponent.cs
│   │   └── VisibilityComponent.cs
│   ├── interfaces/
│   │   ├── ICollectible.cs
│   │   ├── IDamageable.cs
│   │   ├── IInteractable.cs
│   │   ├── ILockable.cs
│   │   └── IReadable.cs
│   ├── objects/
│   │   ├── Book.cs
│   │   ├── Chair.cs
│   │   ├── Door.cs
│   │   ├── Furniture.cs
│   │   ├── Key.cs
│   │   ├── LockedDiary.cs
│   │   └── Note.cs
│   ├── GhostEnemy.cs
│   └── Player.cs
├── class_diagramm.drawio.svg
├── icon.svg
├── learning-project-4.csproj
├── learning-project-4.sln
├── project.godot
└── README.md
```

## Компоненты и интерфейсы

### Интерфейсы

| Интерфейс | Назначение |
|---|---|
| `IInteractable` | Взаимодействие с объектом |
| `ICollectible` | Подбор предмета |
| `IReadable` | Чтение текста |
| `IDamageable` | Получение урона |
| `ILockable` | Проверка замка и разблокировка |

### Реализации интерфейсов

| Класс | Интерфейсы |
|---|---|
| `Note` | IInteractable |
| `Book` | IInteractable, IReadable |
| `Furniture` | IInteractable, IDamageable |
| `Key` | IInteractable, ICollectible |
| `Door` | IInteractable, ILockable |
| `LockedDiary` | IInteractable, ILockable, IReadable |
| `GhostEnemy` | IDamageable |

### Компоненты Призрака

- `MoveComponent` — управление перемещением и выбором цели.
- `VisibilityComponent` — обнаружение объектов и проверка видимости.
- `GhostEnemy` — логика поведения, атаки, получения урона и контакта с игроком.

## UML-диаграмма

[Открыть UML-диаграмму](class_diagramm.drawio.svg)

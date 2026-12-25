# Программирование цифровых двойников

В проекте «Город у станции» восемь сцен. Каждая открывается отдельно. Для просмотра отчётов устанавливать Unity не нужно: изображения сцен приведены в самом тексте.

[Проект Unity](Station/) · [Управление](Station/README.md) · [Проверки сцен](Station/results/checks.txt) · [Проверки в режиме Play](Station/results/play.txt)

## Практические работы

| Работа | Отчёт | Сцена | Скрипты |
| --- | --- | --- | --- |
| ПР 1 | [Настройка проекта и создание первой сцены](practice/01-setup/REPORT.md) | [`01_First`](Station/Assets/Scenes/01_First.unity) | [`CityBuild.cs`](Station/Assets/Editor/CityBuild.cs) |
| ПР 2 | [Камеры и освещение](practice/02-cameras/REPORT.md) | [`02_Light`](Station/Assets/Scenes/02_Light.unity) | [`Views.cs`](Station/Assets/Scripts/Views.cs) |
| ПР 3 | [Преобразования объектов](practice/03-transforms/REPORT.md) | [`03_Transform`](Station/Assets/Scenes/03_Transform.unity) | [`Move.cs`](Station/Assets/Scripts/Move.cs) · [`Rotate.cs`](Station/Assets/Scripts/Rotate.cs) · [`Resize.cs`](Station/Assets/Scripts/Resize.cs) |
| ПР 4–5 | [Городская застройка](practice/04-05-town/REPORT.md) | [`04_City`](Station/Assets/Scenes/04_City.unity) | [`CityTown.cs`](Station/Assets/Editor/CityTown.cs) · [`Walker.cs`](Station/Assets/Scripts/Walker.cs) |
| ПР 6–7 | [Движение транспорта](practice/06-07-transport/REPORT.md) | [`06_Mobility`](Station/Assets/Scenes/06_Mobility.unity) | [`Route.cs`](Station/Assets/Scripts/Route.cs) |
| ПР 8–9 | [Переходы между сценами](practice/08-09-portals/REPORT.md) | [`08_Portal`](Station/Assets/Scenes/08_Portal.unity) | [`Portal.cs`](Station/Assets/Scripts/Portal.cs) · [`LightSwitch.cs`](Station/Assets/Scripts/LightSwitch.cs) · [`Movable.cs`](Station/Assets/Scripts/Movable.cs) |
| ПР 10–11 | [Управление механизмами](practice/10-11-mechanisms/REPORT.md) | [`10_Mechanisms`](Station/Assets/Scenes/10_Mechanisms.unity) | [`RoomMechanisms.cs`](Station/Assets/Scripts/RoomMechanisms.cs) |
| ПР 12–16 | [Моделирование строительной площадки](practice/12-16-construction/REPORT.md) | [`12_Yard`](Station/Assets/Scenes/12_Yard.unity) | [`Yard.cs`](Station/Assets/Scripts/Yard.cs) · [`CityYard.cs`](Station/Assets/Editor/CityYard.cs) |

## Запуск проекта

1. В Unity Hub добавьте папку `Station`, в которой находятся `Assets`, `Packages` и `ProjectSettings`. Версия редактора — 2022.3.16f1.
2. После импорта откройте нужную сцену из `Assets/Scenes` и нажмите Play.
3. Для проверки разгрузки откройте `12_Yard`. В исходном положении нажмите G. В контрольном запуске в кузов попало 12 из 12 частиц.

## Текущий контроль

| Работа | Отчёт | Код и материалы |
| --- | --- | --- |
| ТК 1 | [Парная линейная регрессия для спектра кукурузы](control/01-spectrum/REPORT.md) | [`spectrum.ipynb`](control/01-spectrum/spectrum.ipynb) |

В блокноте доступны исходные данные, расчёт прямой, график сходимости и сравнение остатков.

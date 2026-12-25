# ПР 1. Настройка проекта и создание первой сцены

[К списку работ](../../README.md) · [Проект Unity](../../Station/) · [Открыть сцену](../../Station/Assets/Scenes/01_First.unity) · [`CityBuild.cs`](../../Station/Assets/Editor/CityBuild.cs) · [Результаты](../../Station/results/)

Unity 2022.3.16f1. Сцена `01_First`.

## Цель работы

Создать в Unity первую сцену, разместить куб на плоскости и настроить камеру и освещение.

## Построение сцены

Для работы использована Unity 2022.3.16f1. В каталоге Assets сцены хранятся в Scenes, компоненты объектов — в Scripts, материалы — в Palette. Программы сборки и проверки вынесены в Editor.

На основании размером 9 × 6 установлен куб с ребром 1,5. Центр куба находится на высоте 0,75, поэтому нижняя грань лежит на уровне пола. Камера в точке (4; 3; −6) направлена на куб. Для освещения добавлен направленный источник.

**Таблица 1 — Основные параметры и управление**

| Параметр | Реализация |
| --- | --- |
| Редактор | Unity 2022.3.16f1 |
| Рендеринг | OpenGL Core, программный llvmpipe |
| Масштаб | 1 единица сцены принята за 1 м |
| Проверка | Сцена сохранена, куб имеет коллайдер |

## Проверка проекта

Сцена сохранена в `Assets/Scenes/01_First.unity`. В ней четыре объекта с Transform: основание, куб, камера и источник света. У куба и пола есть коллайдеры.

Для проверки сцена открыта в редакторе и получен кадр с основной камеры. Изображение сформировано программным рендерером на виртуальном экране.

## Изображение сцены

![Первый кадр из камеры ортографической проекции](../../Station/results/01_first.png)

*Рисунок 1 — Первый кадр из камеры ортографической проекции*

## Фрагмент программы

```csharp
static void Intro(){
    NewScene();
    Lamp(null,"Sun",LightType.Directional,V(0,8,2),V(53,-32,0),"FFF1CA",1.17f);
    Box(null,"Ground",0,-.1f,0,9,.2f,6,"9DBDB2",true);
    Box(null,"First cube",0,.75f,0,1.5f,1.5f,1.5f,red,true);
    var cam=Cam("Main Camera",V(4,3,-6),V(0,.5f,0),3);cam.tag="MainCamera";
    Save("01_First");Shot(cam,"01_first");
    Check(cam.orthographic && GameObject.Find("First cube").GetComponent<Collider>(),"01 camera, ground, cube");
    NewScene();
    Shape(null,"Ground",Vector3.zero,V(2.6f,1,1.6f),"CFD8D5",true,PrimitiveType.Plane);
    var cube=Box(null,"Block",-5,1,0,2.1f,2,1.6f,red,true);
    var ball=Shape(null,"Ellipsoid",V(-1.7f,.85f,.2f),V(2.4f,1.7f,1.7f),"F6BB54",true,PrimitiveType.Sphere);
    var cyl=Shape(null,"Cylinder",V(1.7f,1.42f,0),V(1.65f,1.42f,1.45f),"258A87",true,PrimitiveType.Cylinder);
```

Код построения сцены: [`Assets/Editor/CityBuild.cs`](../../Station/Assets/Editor/CityBuild.cs).

## Вывод

На изображении нижняя грань куба совпадает с полом. В сохранённой сцене есть одна камера и два коллайдера. При переносе проекта нужны папки Assets, Packages и ProjectSettings. Папку Library редактор создаёт заново.

## Источники

РТУ МИРЭА. «Программирование цифровых двойников», занятие № 1. Код: [`Assets/Editor/CityBuild.cs`](../../Station/Assets/Editor/CityBuild.cs).

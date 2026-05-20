# Compact Terrain System

Простая и мощная система процедурной генерации террейна для Unity. Система создана на основе оригинальных скриптов Rust, но оптимизирована для легкого переноса в другие проекты.

## Особенности

- **Простая настройка** - все параметры в одном ScriptableObject
- **Процедурная генерация** - многооктавный шум с деталями
- **Биомы** - автоматическое распределение текстур по высоте и уклону
- **Утилиты** - готовые функции для работы с террейном
- **Editor инструменты** - удобная настройка в инспекторе

## Быстрый старт

### 1. Создание конфигурации

1. Кликните правой кнопкой в Project window
2. Выберите `Create > Terrain > Terrain Config`
3. Настройте параметры террейна

### 2. Создание генератора

1. В меню выберите `Terrain > Create Terrain Generator`
2. Перетащите ваш TerrainConfig в поле `Config`
3. Нажмите `Generate Terrain`

### 3. Настройка текстур

1. В конфигурации добавьте текстуры в массив `Splat Textures`
2. Настройте тайлинг в `Splat Texture Tiling`
3. Перегенерируйте террейн

## Основные компоненты

### TerrainConfig

Основной скрипт с настройками:

- **Terrain Settings** - размер и разрешение террейна
- **Generation Parameters** - сид и параметры генерации
- **Height Layers** - уровни высот для биомов
- **Noise Settings** - параметры шума
- **Materials** - материалы и текстуры

### TerrainGenerator

Компонент для генерации террейна:

- Автоматическая генерация при старте
- Генерация по кнопке в инспекторе
- Поддержка нескольких биомов
- Автоматическое создание splatmap

### TerrainUtilities

Статические утилиты для работы с террейном:

```csharp
// Получить высоту в позиции
float height = TerrainUtilities.GetTerrainHeight(terrain, worldPosition);

// Получить нормаль
Vector3 normal = TerrainUtilities.GetTerrainNormal(terrain, worldPosition);

// Получить уклон
float steepness = TerrainUtilities.GetTerrainSteepness(terrain, worldPosition);

// Raycast
bool hit = TerrainUtilities.TerrainRaycast(terrain, ray, out RaycastHit hit);
```

## Настройка биомов

Биомы настраиваются через массив `Biomes` в TerrainConfig:

```csharp
new BiomeSettings { 
    name = "Grass", 
    color = Color.green, 
    minHeight = 0.4f, 
    maxHeight = 0.7f,
    steepnessThreshold = 45f 
}
```

- **minHeight/maxHeight** - диапазон высот
- **steepnessThreshold** - максимальный уклон для текстуры
- **color** - цвет для визуализации

## Параметры шума

### Primary Noise
- **Frequency** - частота основного шума
- **Amplitude** - амплитуда
- **Octaves** - количество октав
- **Persistence** - затухание амплитуды
- **Lacunarity** - изменение частоты

### Detail Noise
- **Detail Frequency** - частота детального шума
- **Detail Amplitude** - амплитуда деталей
- **Detail Octaves** - октавы деталей

## Перенос в другой проект

1. Скопируйте папку `CompactTerrainSystem`
2. Все скрипты независимы и не требуют зависимостей
3. Создайте новый TerrainConfig для вашего проекта
4. Добавьте TerrainGenerator на сцену

## Советы

- Используйте разные сиды для уникальных ландшафтов
- Экспериментируйте с параметрами шума
- Настраивайте биомы под стиль вашего проекта
- Используйте утилиты для игровых механик

## Требования

- Unity 2021.3 или выше

## Лицензия

Система основана на открытых скриптах Rust и может использоваться свободно.

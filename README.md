# MusicStore
Приложение для просмотра и управления музыкальной библиотекой, основанное на примере **Avalonia.Sample.MusicStore** с реализацией через **R3** и **Asv.Avalonia**.

## Описание
MusicStore — это кросс-платформенное приложение на базе **Avalonia UI**, которое демонстрирует:

## Установка и запуск
### Клонирование репозитория
```bash
git clone <repository-url>
cd MusicStore
```
### Восстановление зависимостей
```bash
dotnet restore
```
### Сборка проекта
```bash
dotnet build
```
### Запуск приложения
```bash
dotnet run
```

## Структура проекта
```
MusicStore/
├── Assets/              # Графические ресурсы
├── Converters/          # XAML конвертеры значений
├── Messages/            # Сообщения для MessageBus
├── Models/              # Модели данных
├── Notification/        # Сервис уведомлений
├── ViewModels/          
├── Views/               # XAML представления
└── Cache/               # Кешированные данные альбомов
```

## Лицензия
MIT

## Автор
Создано как обучающий проект на основе Avalonia.Sample.MusicStore


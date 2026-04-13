# Scool Tech

`Scool Tech` - desktop-приложение для учета школьных кабинетов, оборудования и бронирований.

Программа предназначена для администрации и сотрудников школы. С ее помощью можно:

- вести справочник кабинетов
- вести справочник оборудования и его состояний
- оформлять бронирования кабинетов
- находить свободные кабинеты
- предотвращать пересечение бронирований
- управлять списком сотрудников
- разделять доступ по ролям: администратор и сотрудник

## Что это за программа

После авторизации открывается главное окно с разделами:

- `Кабинеты`
- `Оборудование`
- `Бронирования`
- `Сотрудники` только для администратора

Поддерживаются следующие сценарии:

- вход по логину и паролю
- добавление, редактирование и удаление записей
- поиск и фильтрация кабинетов и оборудования
- проверка занятости кабинетов
- контроль конфликтов бронирования по времени

## Стек технологий

- `.NET 8`
- `Avalonia UI 11`
- `MVVM`
- `Entity Framework Core 8`
- `PostgreSQL`
- `Npgsql`

## Что нужно для запуска

Перед запуском установите:

- `.NET SDK 8.0`
- `PostgreSQL`

## Настройка базы данных

1. Запустите PostgreSQL.
2. Создайте базу данных `school_room_management`.
3. Откройте [`Scool_Tech/appsettings.json`](Scool_Tech/appsettings.json) и укажите свои параметры подключения.

Пример строки подключения:

```json
{
  "ConnectionStrings": {
    "PostgreSql": "Host=localhost;Port=5432;Database=school_room_management;Username=postgres;Password=your_password"
  }
}
```

Базу можно создать так:

```sql
CREATE DATABASE school_room_management;
```

При первом запуске приложение автоматически инициализирует схему и загружает тестовые данные из [`Scool_Tech/Database/school_audit_schema.sql`](Scool_Tech/Database/school_audit_schema.sql).

## Как запустить

Из корня репозитория выполните:

```powershell
dotnet restore
dotnet build Scool_Tech.sln
dotnet run --project .\Scool_Tech\Scool_Tech.csproj
```

## Тестовые учетные записи

Для демонстрации доступны:

- администратор: `admin / Admin123!`
- сотрудник: `teacher / School123!`

## Структура проекта

- [`Scool_Tech`](Scool_Tech) - основное desktop-приложение
- [`Scool_Tech/Models`](Scool_Tech/Models) - доменные сущности
- [`Scool_Tech/Data`](Scool_Tech/Data) - `DbContext` и репозитории
- [`Scool_Tech/Services`](Scool_Tech/Services) - бизнес-логика и авторизация
- [`Scool_Tech/ViewModels`](Scool_Tech/ViewModels) - логика представления по MVVM
- [`Scool_Tech/Views`](Scool_Tech/Views) - окна и страницы Avalonia
- [`Scool_Tech/Infrastructure`](Scool_Tech/Infrastructure) - DI и конфигурация приложения
- [`Scool_Tech/Docs`](Scool_Tech/Docs) - материалы по архитектуре и тестированию

## Возможные проблемы

- Если окно приложения открывается, но войти в систему не получается, проверьте PostgreSQL и строку подключения.
- Если `dotnet restore` или `dotnet build` завершается ошибкой, проверьте доступ к NuGet.
- Если PostgreSQL недоступен, приложение может открыться, но авторизация и загрузка данных работать не будут.

# LogHub

[![Сборка](https://github.com/Yaroslav7766/LogHub/actions/workflows/build.yml/badge.svg?branch=develop)](https://github.com/Yaroslav7766/LogHub/actions/workflows/build.yml)

Вариант 2. Учебный проект на .NET 10 для обработки журналов. Решение LogHub.slnx содержит приложение и отдельный тестовый проект. Учебные примеры преподавателя находятся в DesignPatterns.

```shell
dotnet restore LogHub.slnx
dotnet build LogHub.slnx -c Release --no-restore
dotnet test LogHub.slnx -c Release --no-build
```

## Запуск варианта 2

Из корня форка выполните одну из команд:

```shell
dotnet run --project src/LogHub -- samples/events.csv config/console.config
dotnet run --project src/LogHub -- samples/events.csv config/sqlite.config
```

Вход — CSV с заголовком date, severity, message. Поле delimiter определяет разделитель. Кавычки защищают разделители и переносы строки. Образец содержит 60 записей. Уровни ниже minSeverity и неверные записи увеличивают счётчик пропущенных. SQLite создаёт таблицу logs и добавляет строки при каждом запуске.

Без явной конфигурации используются исходные правила: ввод дата|уровень|сообщение, порог Info, формат plain и консоль. Файл loghub.config в текущем каталоге переопределяет настройки. Для сравнения с учебным примером поддержаны имена console, file и database (учебная имитация); для реальной базы используйте sqlite.

Приёмник реализует ILogSink, помечается атрибутом Sink с уникальным именем и принимает SinkContext в конструкторе. Реестр обнаруживает его при запуске. При необходимости приёмник реализует IDisposable.

### ЛР5. Конфигурация и внедрение зависимостей

Из корня решения выполните `dotnet build LogHub.slnx -c Release`, затем `dotnet src/LogHub/bin/Release/net10.0/LogHub.dll`. Файл `appsettings.json` читается при каждом запуске. Для отдельной конфигурации передайте `--settings путь.json`. Пути внутри JSON отсчитываются от самого файла. Выберите `sink`: `console`, `file` (дописать в `filePath`) или `sqlite` (база по пути `connection`). `delimiter` задаёт один разделитель входного CSV. Для тестов выполните `dotnet test LogHub.slnx`.

В `ClassicStateTests` тест B ожидает пустого состояния и намеренно пропущен. Для воспроизведения в локальной копии временно снимите Ignore и выполните `dotnet test LogHub.slnx --filter FullyQualifiedName~B_ExpectEmptyProfile`, затем `dotnet test LogHub.slnx --settings tests/classic-order.runsettings --filter FullyQualifiedName~ClassicStateTests`. Верните Ignore после опыта. Порядок A, B задан настройкой MSTest.

### ЛР6. Импорт и граф сервисов

Значение поля input выбирает стратегию: csv, json, memory или legacy.
Для JSON задайте source как samples/events.json. В JSON ожидается массив объектов
с полями date, severity, message. Неизвестный уровень и пустое сообщение дают пропуск.
Режим memory использует записи, переданные из композиционного корня, и обходится без файла.
Для просмотра графа выбранных сервисов запустите приложение с --graph; затем
можно передать --settings путь.json. Обходы следуют порядку объявления зависимостей.

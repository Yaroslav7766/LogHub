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

# LogHub

[![Сборка](https://github.com/Yaroslav7766/LogHub/actions/workflows/build.yml/badge.svg?branch=develop)](https://github.com/Yaroslav7766/LogHub/actions/workflows/build.yml)

Вариант 2. Учебный проект на .NET 10 для обработки журналов. Решение LogHub.slnx содержит приложение и отдельный тестовый проект. Учебные примеры преподавателя находятся в DesignPatterns.

```shell
dotnet restore LogHub.slnx
dotnet build LogHub.slnx -c Release --no-restore
dotnet test LogHub.slnx -c Release --no-build
```

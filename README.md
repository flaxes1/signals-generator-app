# signals-generator-app

## Связанные репозитории

https://github.com/flaxes1/signals-core

Клонируйте `signals-core` и `signals-generator-app` в один родительский каталог.
Приложение ссылается на `..\signals-core\SignalProcessing.Core\SignalProcessing.Core.csproj`.
Библиотека собирается независимо от приложения. Нужны Visual Studio с компонентом .NET Desktop Development, .NET Framework 4.8 Developer Pack и .NET SDK.

## Происхождение

Основа — предоставленный проект SignalParser прошлого семестра. Задания 3.1–3.3 реализуются сейчас; даты коммитов отражают оформление изменений.

## Проверка путей (3.1, Д.4)

При переименовании каталога `signals-core` решение приложения не находит проект библиотеки: Visual Studio показывает недоступный проект и отсутствующий файл проекта. Верните имя каталога или согласованно исправьте относительные пути в .sln и ProjectReference.

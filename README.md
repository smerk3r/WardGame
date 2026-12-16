# WardGame

WardGame — настольный Gaming Control Center для Windows 10/11 в стиле Dark Glass + Purple.

## Что уже есть
- WPF-интерфейс с навигацией по игровым инструментам.
- Анимированные кнопки: плавная смена цвета при наведении и нажатии.
- Иконка WardGame встроена в приложение и установщик.
- Локальное сохранение настроек в LocalAppData.
- Сборка self-contained Windows x64 без отдельной установки .NET.
- Inno Setup: установщик, ярлык на рабочем столе и запись деинсталляции в Windows.
- GitHub Actions автоматически собирает WardGame-Setup.exe.

## Сборка из исходников
Требуется Windows и .NET 8 SDK:

    dotnet restore WardGame/WardGame.csproj
    dotnet publish WardGame/WardGame.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o WardGame/bin/Release/net8.0-windows/win-x64/publish

Для установщика установи Inno Setup 6 и выполни:

    & "$env:ProgramFiles(x86)\Inno Setup 6\ISCC.exe" Installer/WardGame.iss

Готовый установщик: Installer/Output/WardGame-Setup.exe.

## GitHub Actions
Открой вкладку Actions репозитория и выбери последний успешный запуск Windows build. В разделе Artifacts будет WardGame-Setup-Windows-x64 с установщиком.

## Статус функций
Текущая версия — ранняя рабочая оболочка Gaming Control Center. Разделы интерфейса уже доступны, но функции, которые требуют изменения системных параметров, датчиков CPU/GPU или стороннего VPN-клиента, не должны выдавать фиктивные результаты. Их подключение требует отдельных модулей и проверки на реальном Windows-оборудовании.

## Безопасность
- Установщик работает в профиле текущего пользователя и не требует прав администратора.
- Пользовательские настройки сохраняются при удалении приложения.
- Не импортируй неизвестные VPN-конфигурации и не помещай приватные ключи в репозиторий.
- Системные твики должны иметь резервное копирование и возможность отката.

# SImulator без ведущего

Офлайн-игра для Windows x64 с готовыми паками `.siq`. Игроки могут нажимать кнопку и вводить ответы на общем компьютере или с телефонов. SImulator рассчитывает очки, а локальная модель Qwen проверяет смысл текстовых ответов. [Исходный проект VladimirKhil/SI](https://github.com/VladimirKhil/SI)

## Установка и обновление

| Если вы… | Скачайте | Что сделать |
| --- | --- | --- |
| Запускаете впервые | [Полная сборка RAR, 1,98 ГБ](https://github.com/Jewilor/SImulator-Offline/releases/download/v3.5.0-offline.3/SImulator-Local-2GB-v3.rar) и [обновление ZIP](https://github.com/Jewilor/SImulator-Offline/releases/download/v3.5.0-offline.7/SImulator-Update-v7.zip) | Распакуйте RAR, затем распакуйте ZIP в папку с `SImulator.exe` с заменой файлов. |
| Уже распаковали предыдущую офлайн-сборку этого форка | [Обновление ZIP](https://github.com/Jewilor/SImulator-Offline/releases/download/v3.5.0-offline.7/SImulator-Update-v7.zip) | Закройте SImulator, распакуйте ZIP в папку с `SImulator.exe` с заменой файлов и запустите приложение снова. На телефонах обновите страницу веб-кнопок. |

Полная сборка включает среду .NET, движок llama.cpp и Qwen3 4B. Для игры и оценки ответов достаточно локальных файлов. Подготовьте архив и пак на компьютере с интернетом и перенесите их на офлайн-ПК.

Держите папки `answer-model`, `webtable` и `wwwroot2` рядом с `SImulator.exe`. В `answer-model` должны быть `qwen.gguf` и `llama-server.exe`. Для встроенного табло Windows нужен WebView2 Runtime. Если его нет, заранее скачайте **Evergreen Standalone Installer x64** для установки без интернета. [WebView2 Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/#download)

## Как начать партию

1. На вкладке **Старт** в разделе **Игровой пакет** нажмите **Выбрать…** и откройте файл `.siq`.
2. Укажите число игроков. Если используете один монитор, выберите **Окно** в списке экранов, чтобы видеть табло и окно управления.
3. Включите **Играть без ведущего** и **Проверять ответы локальной моделью**. Если нужны штрафы, проверьте, что в **Правила игры** включено **Снимать очки за неверный ответ**.
4. Нажмите кнопку со стрелкой **Старт**. После заставки и списка тем откроется таблица. Первый игрок выбирает первый вопрос. Затем право выбора получает игрок, чей ответ засчитан. После выбора SImulator сам покажет материалы, включит таймер и покажет эталон. Если никто не подал сигнал, очки сохраняются. Если игрок подал сигнал и пропустил ответ, действует обычное правило о штрафе. Пустой ответ проходит без Qwen и ручной сверки.
5. Когда появится **Кто отвечает?**, нажмите на имя игрока, введите ответ и нажмите **Подтвердить**. Для вопроса с вариантами на общем компьютере можно нажать на сам вариант.

### Как подключить телефоны

1. До старта партии откройте **Кнопки** и выберите **Веб-доступ**. Убедитесь, что компьютер и телефоны подключены к одной локальной сети.
2. Запустите партию и откройте на каждом телефоне **Адрес для подключения**, который покажет SImulator. Используйте адрес компьютера и порт из окна игры, например `http://192.168.1.15:8080`.
3. Подключитесь к игре с разными именами. Когда наступит очередь игрока выбирать, на его телефоне появится таблица с темами и оставшимися ценами. Нажмите на цену. Когда откроется приём сигналов, можно нажать **Ответить**. На телефоне игрока, который подал сигнал первым, появится поле для ввода ответа. Скрытые ставки вводятся в окне SImulator на компьютере.
4. Если Windows запросит сетевой доступ, разрешите его для частной сети. Если страница не открывается, проверьте адрес и **Порт веб-доступа**. При конфликте порта можно установить свободный, например `8080`, и запустить партию заново.

### Как указать точку на картинке

Когда пак просит найти персонажа или объект и автор задал ответ типа «Точка», нажмите **Ответить**. На странице веб-кнопок откроется картинка. Увеличьте её кнопками **+** и **−**, прокрутите до нужного места, затем поставьте метку пальцем или мышью. Метку можно переставить до нажатия **Подтвердить точку**. SImulator сравнит её с координатами и допуском автора. Если пак просит назвать персонажа и задаёт текстовый ключ, введите имя.

## Как проверяются ответы

| Ситуация | Что делает SImulator |
| --- | --- |
| Текстовый ответ с включённой моделью | Qwen получает формулировку, ответ игрока, ключ и комментарии автора, если они есть в паке. Модель может засчитать перефразировку. |
| В паке нет текстового ключа | Для однозначного текстового вопроса модель может использовать свои знания. Если она не подтверждает ответ, SImulator применяет правила для неверного ответа. Другой игрок может оспорить результат после показа эталона. |
| В паке явно предусмотрена половина баллов | SImulator учитывает правило в тексте вопроса или комментарии. При записи «мульт — 0.5» и ключе «персонаж — мультфильм» название мультфильма даёт половину баллов, а имя персонажа — полную стоимость. Такой ключ срабатывает и при выключенной Qwen. |
| Вопрос с вариантами или числовым допуском | SImulator проверяет метку варианта или число по правилам пака. |
| Ответ неверный | SImulator сразу применяет штраф по цене вопроса или ставке, если штраф включён. Приём сигналов открывается для оставшихся игроков. После показа эталона и окна оспаривания таблица открывается автоматически. |

### Как оспорить оценку

1. Эталон показывается 8 секунд. В это время другой участник может нажать **Оспорить** рядом с ответом на странице веб-кнопок.
2. SImulator повторно проверяет исходный ответ по правилам пака. Если нужна смысловая проверка, он обращается к локальной Qwen. Результат появляется на телефоне игрока, который отправил оспаривание.
3. Через 8 секунд игра возвращается к таблице. Если проверка ещё идёт, очки будут пересчитаны после её завершения. При отсутствии нового вердикта сохраняется первоначальная оценка.

## Быстрая проверка на готовом паке

Скачайте [тестовый пак 1.siq](https://raw.githubusercontent.com/Jewilor/SImulator-Offline/v3.5.0-offline.2/test/SImulator/SImulator.ViewModel.Tests/Resources/1.siq). Для проверки веб-оспаривания подключите двух игроков.

1. Запустите пак с включённой Qwen. На телефоне первого игрока выберите **СВОЯ ИГРА → 100** в первом раунде.
2. Первый игрок нажимает кнопку и вводит `Это была телепередача «Игры разума».`. Ожидаемый результат — **+100**. Во время работы модели в окне SImulator появляется **Проверяем ответ…**.
3. После показа эталона на телефоне второго игрока рядом с ответом первого должна появиться кнопка **Оспорить**. На телефоне автора ответа её нет.
4. Нажмите **Оспорить** со второго телефона. После повторной проверки этого ответа счёт первого игрока должен остаться **+100**, а уведомление появится на втором телефоне.
5. Для отдельной проверки штрафа запустите вопрос заново в новой партии. Введите `Самый умный`. При включённых штрафах ожидается **−100**.
6. Проверьте пропуск в новой партии. Выберите вопрос и дождитесь таймера, не нажимая кнопку игрока. После показа эталона игра продолжится автоматически, счёт сохранится.

### Если проверка не сработала

- **Нет надписи «Проверяем ответ…».** Проверьте оба флажка на вкладке **Старт** перед новой партией. Для вариантов и числового допуска используются правила пака.
- **Появилось «Локальная модель не запустилась».** Проверьте, что RAR полностью распакован, а `qwen.gguf`, `llama-server.exe` и библиотеки из полной сборки находятся в `answer-model`. Сохраните текст ошибки, включая код после `llama-server exited`, если он показан.
- **Ответ получил незачёт.** Сверьте его с эталоном и комментарием пака. Другой игрок может оспорить оценку. В **Правила игры** можно включить **Сохранять логи в папку**. Ошибки локальной модели записываются строками `Local answer model:`.
- **На телефоне нет «Оспорить».** Перезагрузите страницу после обновления SImulator. Проверьте на телефоне другого игрока после показа решения и до перехода к следующему вопросу.

## Тесты из исходников

Для сборки и тестов нужен .NET 10 SDK. При первом восстановлении зависимостей требуется доступ к NuGet.

```powershell
dotnet test test/SImulator/SImulator.ViewModel.Tests/SImulator.ViewModel.Tests.csproj -c Debug -p:Platform=AnyCPU -m:1
dotnet test test/Common/SIEngine.Core.Tests/SIEngine.Core.Tests.csproj -c Debug -p:Platform=AnyCPU -m:1
```

Автотесты проверяют в том числе начисление очков, штрафы и право другого игрока оспорить ответ. Запуск GGUF на конкретном ПК проверяется игровой партией по инструкции выше.

## Другие проекты SI

Desktop applications and shared libraries for the SI family of projects:

- **SIGame** — desktop game client and host UI
- **SIQuester** — package editor
- **SImulator** — offline presentation/simulator app
- **SICore** — game/session orchestration, messaging, and runtime logic
- **Common** — reusable engines, package APIs, UI libraries, and helpers

## Requirements

- **.NET 10 SDK** is required to compile the main solutions.
- **Visual Studio 2026** is required to publish the SImulator ClickOnce application.
- **WiX Toolset** is required to build app installers.

## Start here

- [`ARCHITECTURE.md`](ARCHITECTURE.md) — repository-wide map, entry points, and common workflows
- [`NAVIGABILITY_REPORT.md`](NAVIGABILITY_REPORT.md) — assessment of code structure and documentation gaps

## Area guides

- [`src/SICore/SICore/README.md`](src/SICore/SICore/README.md) — core game/session runtime guide
- [`src/SIGame/README.md`](src/SIGame/README.md) — SIGame app and view model guide
- [`src/SIQuester/README.md`](src/SIQuester/README.md) — SIQuester editor guide
- [`src/SImulator/README.md`](src/SImulator/README.md) — SImulator guide
- [`src/Common/SIEngine/DOCUMENTATION.md`](src/Common/SIEngine/DOCUMENTATION.md) — package-level engine behavior
- [`src/Common/SIEngine.Core/DOCUMENTATION.md`](src/Common/SIEngine.Core/DOCUMENTATION.md) — question-level engine behavior
- [`src/SICore/SICore/GAME_AGENT_DOCUMENTATION.md`](src/SICore/SICore/GAME_AGENT_DOCUMENTATION.md) — game agent messaging protocol
- [`src/Common/SIPackages/README.md`](src/Common/SIPackages/README.md) — SIQ package format and APIs

## Repository layout

- `src/Common` — shared libraries used by multiple apps
- `src/SICore` — game/session runtime and network infrastructure
- `src/SIGame` — main desktop game application
- `src/SIQuester` — package editing tools
- `src/SImulator` — simulator/presentation app
- `test` — tests, generally grouped by product area
- `assets` — schemas and supporting assets
- `tools`, `deploy`, `web` — supporting infrastructure and packaging

## Solutions

- **SImulator** — SIGame offline app for hosting a game with a single computer and projector
- **SIQuester** — SIGame questions editor
- **SIGame** — SIGame desktop app

## Key projects

- `src/Common/Notions` — helper methods for working with strings
- `src/Common/SI.GameServer.Client` — client for the SIGame server
- `src/Common/SI.GameServer.Contract` — SIGame server contract
- `src/Common/SIEngine` — package-level SIGame engine
- `src/Common/SIEngine.Core` — question-level engine
- `src/Common/SIPackages` — SIQ package model and persistence APIs
- `src/Common/SIUI` — shared SIGame table UI
- `src/Common/Utils` — auxiliary shared classes
- `src/SIQuester/QTxtConverter` — text-to-package conversion
- `src/SICore/SICore` — high-level SIGame runtime
- `src/SICore/SICore.Connections` — low-level network connection abstractions
- `src/SICore/SICore.Network` — network nodes and client abstractions
- `src/SICore/SIData` — shared models for client and server

## Practical navigation tips

### If you need to change gameplay runtime behavior
Start with:

- `src/SICore/SICore/README.md`
- `src/SICore/SICore/GameRunner.cs`
- `src/SICore/SICore/Clients/Game/GameController.cs`
- `src/SICore/SICore/Clients/Game/Game.cs`

### If you need to change question or package engine behavior
Start with:

- `src/Common/SIEngine/DOCUMENTATION.md`
- `src/Common/SIEngine.Core/DOCUMENTATION.md`
- `src/Common/SIEngine/GameEngine.cs`
- `src/Common/SIEngine.Core/QuestionEngine.cs`

### If you need to change SIGame desktop UI behavior
Start with:

- `src/SIGame/README.md`
- `src/SIGame/SIGame/App.xaml.cs`
- `src/SIGame/SIGame.ViewModel/ViewModel/MainViewModel.cs`

### If you need to change package editing behavior
Start with:

- `src/SIQuester/README.md`
- `src/SIQuester/SIQuester/App.xaml.cs`
- `src/SIQuester/SIQuester.ViewModel/Workspaces/MainViewModel.cs`
- `src/SIQuester/SIQuester.ViewModel/Workspaces/QDocument.cs`

### If you need to change simulator behavior
Start with:

- `src/SImulator/README.md`
- `src/SImulator/SImulator/App.xaml.cs`
- `src/SImulator/SImulator.ViewModel/ViewModel/MainViewModel.cs`
- `src/SImulator/SImulator.ViewModel/ViewModel/GameViewModel.cs`

## Files to usually ignore during feature work

Unless the task is specifically about build output, localization generation, or resource generation, contributors can usually ignore:

- `bin/`
- `obj/`
- `Properties/Resources.Designer.cs`
- generated `*.g.cs` and `*.g.i.cs` files
- very large static resource dictionaries unless the task is about theme/resource definitions

## Build

- `dotnet build src\SIGame\SIGame\SIGame.csproj`
- `dotnet build src\SIQuester\SIQuester\SIQuester.csproj`
- `dotnet build src\SImulator\SImulator\SImulator.csproj`

## Scripts

- `tools/sigame-build.ps1` — builds a SIGame project in Release configuration and sets the provided version number
- `tools/sigame-build-msi.ps1` — builds a SIGame MSI for the provided platform
- `tools/sigame-build-setup.ps1` — builds a SIGame installer
- `tools/sigame-publish.ps1` — publishes SIGame and sets the provided version number
- `tools/siquester-build.ps1` — builds SIQuester in Release configuration
- `tools/siquester-build-msi.ps1` — builds a SIQuester MSI for win-x86 and win-x64
- `tools/siquester-publish.ps1` — publishes SIQuester
- `tools/simulator-build.ps1` — builds SImulator in Release configuration
- `tools/simulator-publish.ps1` — publishes SImulator in Release configuration for win-x86 as a compressed single file

<p align="center">
  <img src="logo.png" alt="STORM GAME SYSTEM" width="128" height="128"/>
</p>

<h1 align="center">STORM GAME SYSTEM</h1>

<p align="center">
  <img src="https://img.shields.io/badge/%D0%9F%D0%BB%D0%B0%D1%82%D1%84%D0%BE%D1%80%D0%BC%D0%B0-Windows_10_%2F_11_%28x64%29-3b82f6?style=for-the-badge" alt="Платформа Windows 10 / 11 (x64)"/>
  <img src="https://img.shields.io/badge/%D0%A1%D1%82%D0%B5%D0%BA-C%23_%2F_.NET_%2F_WPF-8b5cf6?style=for-the-badge&logo=dotnet&logoColor=white" alt="Стек C# / .NET / WPF"/>
  <img src="https://img.shields.io/badge/%D0%9F%D1%80%D0%B5%D0%B2%D1%8C%D1%8E-WebView2_%2F_HTML5_%2F_WebGL_2.0-06b6d4?style=for-the-badge&logo=html5&logoColor=white" alt="Превью WebView2 / HTML5 / WebGL 2.0"/>
  <img src="https://img.shields.io/badge/%D0%90%D1%80%D1%85%D0%B8%D1%82%D0%B5%D0%BA%D1%82%D1%83%D1%80%D0%B0-Multi--Agent_AI_Pipeline-10b981?style=for-the-badge" alt="Архитектура Multi-Agent AI Pipeline"/>
  <img src="https://img.shields.io/badge/%D0%A2%D0%B5%D0%BC%D1%8B-8_STORM_Themes-a855f7?style=for-the-badge" alt="Темы 8 STORM Themes"/>
  <img src="https://img.shields.io/badge/%D0%AF%D0%B7%D1%8B%D0%BA%D0%B8-6_UI_Languages-f59e0b?style=for-the-badge" alt="Языки 6 UI Languages"/>
</p>

## Описание

**STORM GAME SYSTEM** - интеллектуальная среда и мультиагентная студия разработки видеоигр на базе C#, .NET, WPF и WebView2. Система объединяет оркестратор Director Agent и профильные нейросетевые модули в единый автоматизированный конвейер: от генерации квестов, ролевых характеристик, экономики стратегий и уровней 2D Action Platformer до синтеза спрайтшитов, звуковых эффектов, игровой логики и мгновенного тестирования в живом WebGL-превью с горячей перезагрузкой и экспортом в автономный HTML5-пакет.

## Происхождение и форки

Проект **STORM GAME SYSTEM** создан для объединения разрозненных нейросетевых генераторов сценариев, графики, звука и игрового кода в единую десктопную студию разработки под Windows. Вместо ручной стыковки промптов и прототипов оркестратор Director Agent распределяет задачу по специализированным модулям (RPG, стратегия, 2D-платформер, спрайты, SFX и логика) и сразу выводит результат в интерактивное окно WebView2 с поддержкой WebGL и горячей перезагрузки.

## Описание технологического стека

- **Десктопный клиент и оркестрация**: C# (14 исходных файлов) и WPF на платформе .NET Desktop Runtime, объемный 3D-интерфейс на `DropShadowEffect` и контроль единственного экземпляра через системный `Mutex`.
- **Движок живого превью и экспорта**: Microsoft Edge WebView2 Runtime, HTML5 (`.html`), JavaScript (`.js`) и WebGL 2.0 с аппаратным ускорением DirectX 11.
- **Сборка и автоматизация**: PowerShell-скрипт `build.ps1` для сборки проекта под Windows (64-bit) и подготовки дистрибутива.
- **Игровые модули и ассеты**: встроенные пайплайны генерации RPG-параметров, экономической логики стратегий, физики 2D-платформера, тайлсетов, спрайтшитов и аудиосинтеза с логотипом `logo.png` и иконкой `app.ico`.

## Ключевые возможности

- **Мультиагентный оркестратор (Director Agent)**: автоматически декомпозирует текстовый запрос пользователя и распределяет задачи между специализированными нейросетевыми модулями.
- **Сценарный и ролевой модуль (Narrative and RPG Engine)**: генерирует квесты, характеристики персонажей (HP, MP, Сила, Ловкость, Интеллект), инвентарь, предметы экипировки, древо навыков и ветвящиеся диалоги.
- **Стратегический модуль (Strategy and Base Building Engine)**: настраивает экономику ресурсов (золото, древесина, кристаллы маны), возведение построек (казармы, сторожевые башни, кузницы), наем отрядов и тактические команды (атака, удержание позиции, патруль).
- **Поддержка двух базовых 2D-жанров**: 2D Top-Down RPG и тактическая стратегия (изометрия, WASD и клик мыши, управление отрядами рамкой, волны врагов) и 2D Action RPG Platformer (точные прыжки, дэши, комбо-атаки, прокачка способностей, ловушки и оборона аванпостов).
- **Графический и спрайтовый модуль (Visuals and Sprite Sheets)**: создает концепт-арты, тайлсеты окружения, изометрические карты, пиксель-арт, иконки и анимационные спрайтшиты.
- **Аудио-модуль (Audio and SFX Synthesizer)**: синтезирует ретро и современные звуковые эффекты (удары оружия, магия, сбор предметов, шаги) и динамическое музыкальное сопровождение.
- **Модуль программной логики (Game Logic Synthesizer)**: формирует игровой код, системы коллизий, ИИ противников и правила победы и поражения.
- **Живое превью, Hot-Reload и экспорт в HTML5**: встроенный движок на базе WebView2 с WebGL-ускорением позволяет менять параметры сущностей и баланс прямо во время плейтеста и экспортировать игру в автономный HTML5/WebGL-пакет.
- **Объемный 3D-интерфейс и Single Instance Mode**: тактильные кнопки с `DropShadowEffect` и физикой вдавливания, сплошные квадратные чекбоксы, светящиеся элементы и строгий контроль единственного экземпляра через системный `Mutex`.
- **8 эталонных тем STORM SOFT и 6 языков интерфейса**: динамическое переключение тем (STORM DARK, STORM NIGHT, STORM DAY, STORM MIDNIGHT, STORM MATRIX, STORM CYBERPUNK, STORM FANTASY, STORM WARHAMMER 40K) и 100% локализация на русский, английский, немецкий, французский, китайский и японский языки на лету.

## Поддерживаемые платформы и форматы

- **Операционная система**: Windows 10 / Windows 11 (64-bit).
- **Среда выполнения**: Microsoft .NET Desktop Runtime.
- **Веб-рендеринг**: Microsoft Edge WebView2 Runtime (встроен в Windows 10 / 11).
- **Графическая подсистема**: видеоадаптер с поддержкой DirectX 11 и WebGL 2.0.

## Установка и запуск

- **Инсталлятор (`Setup.exe`)**: скачайте установочный пакет из раздела релизов и запустите его для стандартной установки в `Program Files` с созданием ярлыков на Рабочем столе и в меню «Пуск».
- **Портативная сборка (`Portable.zip` / `.zip`)**: распакуйте архив в любую удобную папку для запуска без изменения системного реестра.
- **Сборка из исходников**: склонируйте репозиторий и выполните скрипт `build.ps1` в PowerShell на Windows (при установленном .NET Desktop Runtime и WebView2 Runtime).
- **Первый запуск**: откройте **STORM GAME SYSTEM**, выберите язык интерфейса и тему оформления, после чего опишите идею игры текстовым промптом или выберите готовый ролевой шаблон.

## Благодарности

- **Программы и утилиты**: Microsoft .NET Desktop Runtime, Microsoft Edge WebView2 Runtime, PowerShell (`build.ps1`) для сборки и упаковки десктопного клиента под Windows.
- **Технологии и библиотеки**: .NET, WPF (`DropShadowEffect`, `Mutex`), Windows App SDK, HTML5, JavaScript и WebGL 2.0 с аппаратным ускорением DirectX 11.
- **Форматы и движки рендеринга**: архитектурные идеи 2D и WebGL-рендеринга Phaser, PixiJS и Three.js, автономный экспорт игровых сборок в пакет HTML5/WebGL.
- **Нейросетевые модели и экосистема**: языковые, графические и аудиомодели Anthropic, OpenAI, Google DeepMind, Black Forest Labs, ElevenLabs и DeepSeek, а также палитры и темы оформления экосистемы STORM SOFT.

## Локализация и описание на 16 языках

<details>
<summary><strong>Deutsch</strong></summary>

<div>

****STORM GAME SYSTEM** - ein intelligentes Multi-Agent-AI-Spielestudio auf Basis von C#, .NET und WebView2 zur Generierung von 2D-RPGs, Strategiespielen und Platformern mit Live-WebGL-Vorschau.**

- **Multi-Agent-Orchestrierung (Director Agent)**: zerlegt Text-Prompts automatisch und verteilt Aufgaben an Story-, Strategie-, Platformer-, Grafik-, Audio- und Logikmodule.
- **Zwei 2D-Kernformate**: Top-Down RPG mit Taktik-Basisbau (Ressourcen, Kasernen, Tuerme, Truppenbefehle) und Action RPG Platformer (Spruenge, Dashes, Kombos, Fallen).
- **Grafik- und Audio-Synthese**: generiert Tilesets, isometrische Karten, Sprite-Sheets, klassische sowie moderne SFX und dynamische Musik.
- **Live-Vorschau, Hot-Reload und HTML5-Export**: WebView2-Engine mit WebGL-Beschleunigung fuer direkte Balance-Anpassungen im Spieltest und Export als eigenstaendiges HTML5-Paket.
- **3D-Oberflaeche und Single-Instance-Modus**: 8 STORM SOFT Themes, 6 sofort umschaltbare Sprachen und System-Mutex-Schutz gegen Mehrfachstarts.

Laden Sie `Setup.exe` oder das portable `.zip`-Archiv aus den Releases herunter oder bauen Sie das Projekt unter Windows mit `build.ps1`.

</div>

</details>

<details>
<summary><strong>English</strong></summary>

<div>

****STORM GAME SYSTEM** - an intelligent multi-agent AI game studio built with C#, .NET, and WebView2 for generating 2D RPGs, strategy games, and platformers with live WebGL preview and HTML5 export.**

- **Multi-Agent Orchestrator (Director Agent)**: decomposes text prompts and coordinates specialized Narrative/RPG, Strategy/Base-Building, 2D Platformer, Visuals, Audio, and Logic engines.
- **Two Core 2D Formats**: Top-Down RPG and tactical strategy (isometric maps, resource economy, buildings, box-select squad commands) plus Action RPG Platformer (dashes, combos, traps, outpost defense).
- **Asset and Audio Synthesis**: generates concept art, tilesets, sprite sheets, retro and modern SFX, and dynamic background music alongside clean collision and AI logic.
- **Live Preview, Hot-Reload, and HTML5 Export**: hardware-accelerated WebView2/WebGL preview for real-time playtesting and balance edits, exporting directly to standalone HTML5/WebGL packages.
- **3D UI, Themes, and Single Instance**: tactile WPF interface with `DropShadowEffect`, 8 STORM SOFT themes, 6 live-switchable UI languages, and `Mutex`-enforced single-instance launch.

Download `Setup.exe` or the portable `.zip` archive from Releases, or build from source on Windows using `build.ps1`.

</div>

</details>

<details>
<summary><strong>Español</strong></summary>

<div>

****STORM GAME SYSTEM** - un estudio inteligente multiagente con IA sobre C#, .NET y WebView2 para crear juegos 2D RPG, de estrategia y plataformas con vista previa WebGL y exportacion HTML5.**

- **Orquestador multiagente (Director Agent)**: descompone indicaciones de texto y coordina motores especializados de narrativa RPG, estrategia, plataformas 2D, graficos, audio y logica.
- **Dos formatos 2D principales**: RPG cenital y estrategia tactica (economia, construccion de bases, escuadrones) ademas de Action RPG Platformer (saltos, dashes, combos y trampas).
- **Sintesis visual y sonora**: crea tilesets, mapas isometricos, hojas de sprites, efectos de sonido retro y modernos, musica dinamica y logica de colisiones e IA.
- **Vista previa en vivo y exportacion HTML5**: motor integrado WebView2 con aceleracion WebGL para ajustar el balance al vuelo y exportar paquetes HTML5/WebGL autonomos.
- **Interfaz 3D y personalizacion**: 8 temas STORM SOFT, 6 idiomas con cambio instantaneo y modo de instancia unica controlado por `Mutex`.

Descarga `Setup.exe` o el archivo portatil `.zip` desde Releases, o compila desde el codigo fuente en Windows con `build.ps1`.

</div>

</details>

<details>
<summary><strong>Français</strong></summary>

<div>

****STORM GAME SYSTEM** - un studio multi-agent IA base sur C#, .NET et WebView2 pour generer des jeux 2D RPG, strategie et plateforme avec apercu WebGL en direct et export HTML5.**

- **Orchestrateur multi-agents (Director Agent)**: decompose les requetes textuelles et coordonne les moteurs narratif RPG, strategie, plateforme 2D, visuels, audio et logique.
- **Deux formats 2D principaux**: RPG en vue de dessus et strategie tactique (ressources, batiments, escouades) ainsi que Action RPG Platformer (sauts, dashs, combos, pieges).
- **Synthese graphique et sonore**: genere tilesets, cartes isometriques, feuilles de sprites, bruitages retro ou modernes et musique dynamique.
- **Apercu en direct, Hot-Reload et export HTML5**: moteur WebView2 accelere par WebGL pour tester et ajuster l'equilibrage en temps reel avant d'exporter en HTML5/WebGL autonome.
- **Interface 3D et instance unique**: 8 themes STORM SOFT, 6 langues commutables a la volee et verrouillage d'instance unique via `Mutex`.

Telechargez `Setup.exe` ou l'archive portable `.zip` depuis les releases, ou compilez sous Windows via `build.ps1`.

</div>

</details>

<details>
<summary><strong>Italiano</strong></summary>

<div>

****STORM GAME SYSTEM** - uno studio di sviluppo giochi multi-agente basato su C#, .NET e WebView2 per generare RPG 2D, strategici e platform con anteprima WebGL live ed export HTML5.**

- **Orchestratore multi-agente (Director Agent)**: scompone i prompt testuali e coordina i motori di narrativa RPG, strategia, platform 2D, grafica, audio e logica di gioco.
- **Due formati 2D principali**: Top-Down RPG e strategia tattica (economia risorse, edifici, comandi di squadra) piu Action RPG Platformer (salti, dash, combo, trappole).
- **Sintesi grafica e sonora**: genera tileset, mappe isometriche, sprite sheet, effetti sonori retro e moderni e musica dinamica.
- **Anteprima live, Hot-Reload ed export HTML5**: motore WebView2 con accelerazione WebGL per testare e bilanciare in tempo reale ed esportare pacchetti HTML5/WebGL autonomi.
- **Interfaccia 3D e istanza singola**: 8 temi STORM SOFT, 6 lingue commutabili al volo e controllo di istanza singola tramite `Mutex`.

Scarica `Setup.exe` o l'archivio portatile `.zip` dalle release, oppure compila su Windows eseguendo `build.ps1`.

</div>

</details>

<details>
<summary><strong>Português (Brasil)</strong></summary>

<div>

****STORM GAME SYSTEM** - um estudio inteligente multiagente com IA em C#, .NET e WebView2 para criar jogos 2D RPG, estrategia e plataforma com preview WebGL ao vivo e exportacao HTML5.**

- **Orquestrador multiagente (Director Agent)**: decompoe comandos de texto e coordena modulos de narrativa RPG, estrategia, plataforma 2D, graficos, audio e logica de jogo.
- **Dois formatos 2D principais**: RPG Top-Down e estrategia tatica (economia de recursos, construcao, esquadroes) alem de Action RPG Platformer (pulos, dashes, combos e armadilhas).
- **Sintese visual e sonora**: gera tilesets, mapas isometricos, sprite sheets, efeitos sonoros retro e modernos e musica dinamica.
- **Preview ao vivo, Hot-Reload e exportacao HTML5**: motor WebView2 com aceleracao WebGL para ajustar o balanceamento em tempo real e exportar pacotes HTML5/WebGL autonomos.
- **Interface 3D e instancia unica**: 8 temas STORM SOFT, 6 idiomas alternaveis na hora e controle de instancia unica via `Mutex`.

Baixe o instalador `Setup.exe` ou o arquivo portatil `.zip` nos lancamentos, ou compile no Windows executando `build.ps1`.

</div>

</details>

<details>
<summary><strong>Tiếng Việt</strong></summary>

<div>

****STORM GAME SYSTEM** - studio phat trien game AI da tac tu tren nen C#, .NET va WebView2 de tao game 2D RPG, chien thuat va platformer voi xem truoc WebGL truc tiep va xuat HTML5.**

- **Dieu phoi da tac tu (Director Agent)**: tu dong phan tach yeu cau van ban va phan phoi tac vu cho cac mo-dun cot truyen RPG, chien thuat, platformer 2D, do hoa, am thanh va logic tro choi.
- **Hai dinh dang 2D cot loi**: Top-Down RPG va chien thuat (kinh te tai nguyen, xay dung can cu, dieu khien doi hinh) cung Action RPG Platformer (nhay, dash, combo, bay va phong thu).
- **Tong hop do hoa va am thanh**: tao tileset, ban do dang canh, sprite sheet, hieu ung SFX co dien va hien dai cung nhac nen dong.
- **Xem truoc truc tiep, Hot-Reload va xuat HTML5**: bo may WebView2 tang toc WebGL cho phep chinh can bang ngay khi choi thu va xuat goi HTML5/WebGL doc lap.
- **Giao dien 3D va che do mot phien ban**: 8 chu de STORM SOFT, 6 ngon ngu chuyen doi tuc thi va khoa don phien ban bang `Mutex`.

Tai `Setup.exe` hoac goi di dong `.zip` tu muc phat hanh, hoac tu bien dich tren Windows bang `build.ps1`.

</div>

</details>

<details>
<summary><strong>Беларуская</strong></summary>

<div>

****STORM GAME SYSTEM** - мультыагентная AI-студыя на C#, .NET і WebView2 для генерацыі 2D RPG, стратэгій і платформэраў з жывым WebGL-прэв'ю і экспартам у HTML5.**

- **Мультыагентны аркестратар (Director Agent)**: аўтаматычна разбівае тэкставы запыт і размяркоўвае задачы паміж модулямі сюжэту, стратэгіі, платформэра, графікі, гуку і логікі.
- **Два базавыя 2D-жанры**: Top-Down RPG і тактычная стратэгія (эканоміка рэсурсаў, будаўніцтва базы, кіраванне атрадамі) і Action RPG Platformer (дэшы, комба-атакі, пасткі, абарона аванпостаў).
- **Генерацыя графікі і аўдыя**: стварэнне канцэпт-артаў, тайлсэтаў, ізаметрычных карт, спрайтшытаў, SFX-эфектаў і дынамічнай музыкі.
- **Жывое прэв'ю з Hot-Reload і экспарт**: убудаваны рухавік WebView2 з WebGL для праўкі балансу на хаду і экспарту ў аўтаномны пакет HTML5/WebGL.
- **Аб'ёмны 3D-інтэрфейс і тэмы**: 8 тэм STORM SOFT, 6 моў інтэрфейсу на хаду і рэжым адзінага асобніка праз `Mutex`.

Спампуйце `Setup.exe` або партатыўны архіў `.zip` з рэлізаў, альбо збярыце праект скрыптам `build.ps1` на Windows.

</div>

</details>

<details>
<summary><strong>Русский</strong></summary>

<div>

****STORM GAME SYSTEM** - интеллектуальная мультиагентная AI-студия на базе C#, .NET и WebView2 для генерации 2D RPG, стратегий и платформеров с живым WebGL-превью и экспортом в HTML5.**

- **Мультиагентный оркестратор (Director Agent)**: декомпозирует текстовый запрос и координирует модули сценария и RPG, стратегии, 2D-платформера, графики, звука и игровой логики.
- **Два базовых 2D-формата**: 2D Top-Down RPG и тактическая стратегия (ресурсы, постройки, управление отрядами) и 2D Action RPG Platformer (прыжки, дэши, комбо-атаки, ловушки, оборона аванпостов).
- **Синтез графики, звука и логики**: создание тайлсетов, изометрических карт, спрайтшитов, ретро и современных SFX, динамической музыки, коллизий и ИИ противников.
- **Живое WebGL-превью и Hot-Reload**: встроенный движок WebView2 для правки баланса и параметров сущностей на лету с экспортом в автономный пакет HTML5/WebGL.
- **Объемный 3D-интерфейс и Single Instance**: 8 тем STORM SOFT, 6 языков интерфейса на лету и контроль единственного экземпляра через системный `Mutex`.

Скачайте `Setup.exe` или портативный архив `.zip` из раздела релизов, либо соберите проект из исходников на Windows через `build.ps1`.

</div>

</details>

<details>
<summary><strong>Українська</strong></summary>

<div>

****STORM GAME SYSTEM** - інтелектуальна мультиагентна AI-студія на базі C#, .NET і WebView2 для генерації 2D RPG, стратегій і платформерів із живим WebGL-прев'ю та експортом у HTML5.**

- **Мультиагентний оркестратор (Director Agent)**: декомпозує текстовий запит і координує модулі сюжету та RPG, стратегії, 2D-платформера, графіки, звуку й ігрової логіки.
- **Два базові 2D-формати**: 2D Top-Down RPG і тактична стратегія (ресурси, будівлі, керування загонами) та 2D Action RPG Platformer (стрибки, деші, комбо-атаки, пастки, оборона аванпостів).
- **Синтез графіки, звуку та логіки**: створення тайлсетів, ізометричних карт, спрайтшитів, ретро та сучасних SFX, динамічної музики, колізій і ШІ ворогів.
- **Живе WebGL-прев'ю та Hot-Reload**: вбудований рушій WebView2 для редагування балансу на льоту з експортом в автономний пакет HTML5/WebGL.
- **Об'ємний 3D-інтерфейс і Single Instance**: 8 тем STORM SOFT, 6 мов інтерфейсу на льоту та контроль єдиного екземпляра через системний `Mutex`.

Завантажте `Setup.exe` або портативний архів `.zip` із релізів, або зберіть проєкт із вихідного коду на Windows через `build.ps1`.

</div>

</details>

<details>
<summary><strong>اردو</strong></summary>

<div dir="rtl">

****STORM GAME SYSTEM** - C#، .NET اور WebView2 پر مبنی ایک ملٹی ایجنٹ AI گیم اسٹوڈیو جو لائیو WebGL پیش نظارہ اور HTML5 ایکسپورٹ کے ساتھ 2D RPG، اسٹریٹجی اور پلیٹ فارمر بناتا ہے۔**

- **ملٹی ایجنٹ آرکیسٹریٹر (Director Agent)**: ٹیکسٹ پرامپٹ کو تقسیم کر کے کہانی اور RPG، اسٹریٹجی، 2D پلیٹ فارمر، گرافکس، آڈیو اور گیم لاجک ماڈیولز کو مربوط کرتا ہے۔
- **دو بنیادی 2D فارمیٹس**: وسائل کی معیشت اور بیس بلڈنگ کے ساتھ Top-Down RPG اور اسٹریٹجی، اور ڈیش و کومبو مکینکس کے ساتھ Action RPG Platformer۔
- **گرافکس اور آڈیو کی تیاری**: ٹائل سیٹس، آئسومیٹرک نقشے، اسپرائٹ شیٹس، ریٹرو و جدید SFX اور ڈائنامک موسیقی خودکار بناتا ہے۔
- **لائیو ویب جی ایل پیش نظارہ اور HTML5 ایکسپورٹ**: WebView2 کے ساتھ فوری پلے ٹیسٹ، ہاٹ ری لوڈ بیلنس ایڈیٹنگ اور آزاد HTML5/WebGL پیکج میں ایکسپورٹ۔
- **3D انٹرفیس اور سنگل انسٹینس تحفظ**: 8 STORM SOFT تھیمز، 6 فوری بدلنے والی زبانیں اور `Mutex` پر مبنی سنگل انسٹینس لانچ۔

ریلیزز سے `Setup.exe` یا پورٹیبل `.zip` ڈاؤن لوڈ کریں، یا Windows پر `build.ps1` چلا کر سورس سے بلڈ کریں۔

</div>

</details>

<details>
<summary><strong>العربية</strong></summary>

<div dir="rtl">

****STORM GAME SYSTEM** - بيئة تطوير ألعاب ذكية متعددة الوكلاء مبنية على C# و.NET وWebView2 لتوليد ألعاب 2D RPG والاستراتيجية والمنصات مع معاينة WebGL فورية.**

- **منسق الوكلاء المتعددين (Director Agent)**: يحلل الأوامر النصية تلقائيا ويوزع المهام بين وحدات السرد والاستراتيجية والمنصات والرسوميات والصوت ومنطق اللعبة.
- **نمطان أساسيان ثنائيا الأبعاد**: ألعاب Top-Down RPG والاستراتيجية التكتيكية (إدارة الموارد وبناء القواعد والأوامر) وألعاب Action Platformer (القفز والاندفاع والهجمات المتتالية).
- **توليد الرسوميات والصوتيات**: إنشاء خرائط البلاط والرسوم المتحركة والمؤثرات الصوتية الكلاسيكية والحديثة والموسيقى التفاعلية.
- **معاينة فورية وإعادة تحميل حي**: تشغيل WebView2 مع تسريع WebGL لتعديل التوازن والخصائص أثناء التجربة ثم التصدير كحزمة HTML5 مستقلة.
- **واجهة ثلاثية الأبعاد وسمات متعددة**: 8 سمات STORM SOFT و6 لغات واجهة مع وضع النسخة الواحدة عبر Mutex.

قم بتنزيل المثبت `Setup.exe` أو الحزمة المحمولة `.zip` من الإصدارات، أو ابن المشروع عبر `build.ps1` على نظام Windows.

</div>

</details>

<details>
<summary><strong>हिन्दी</strong></summary>

<div>

****STORM GAME SYSTEM** - C#, .NET और WebView2 पर आधारित एक मल्टी-एजेंट AI गेम स्टूडियो जो लाइव WebGL प्रीव्यू और HTML5 एक्सपोर्ट के साथ 2D RPG, स्ट्रैटेजी और प्लेटफ़ॉर्मर बनाता है।**

- **मल्टी-एजेंट ऑर्केस्ट्रेटर (Director Agent)**: टेक्स्ट प्रॉम्प्ट को विभाजित कर नैरेटिव RPG, स्ट्रैटेजी, 2D प्लेटफ़ॉर्मर, विजुअल, ऑडियो और गेम लॉजिक मॉड्यूल को समन्वित करता है।
- **दो मुख्य 2D गेम प्रारूप**: संसाधन प्रबंधन और बेस-बिल्डिंग के साथ Top-Down RPG/स्ट्रैटेजी, तथा डैश, कॉम्बो और ट्रैप मैकेनिक्स के साथ Action RPG Platformer।
- **ग्राफिक्स और ऑडियो सिंथेसिस**: टाइलसेट, आइसोमेट्रिक मैप, स्प्राइटशीट, रेट्रो व आधुनिक SFX और डायनामिक संगीत तैयार करता है।
- **लाइव प्रीव्यू और HTML5 एक्सपोर्ट**: WebView2 व WebGL त्वरण के साथ रियल-टाइम प्लेटेस्ट, हॉट-रीलोड और स्टैंडअलोन HTML5/WebGL पैकेज एक्सपोर्ट।
- **3D इंटरफेस और कस्टमाइजेशन**: 8 STORM SOFT थीम, 6 तुरंत बदलने योग्य भाषाएं और `Mutex` आधारित सिंगल-इंस्टेंस लॉन्च।

रिलीज़ से `Setup.exe` या पोर्टेबल `.zip` डाउनलोड करें, या Windows पर `build.ps1` चलाकर सोर्स से बिल्ड करें।

</div>

</details>

<details>
<summary><strong>বাংলা</strong></summary>

<div>

****STORM GAME SYSTEM** - C#, .NET এবং WebView2 ভিত্তিক একটি মাল্টি-এজেন্ট AI গেম স্টুডিও, যা তাৎক্ষণিক WebGL প্রিভিউ ও HTML5 এক্সপোর্টসহ 2D RPG, স্ট্র্যাটেজি ও প্ল্যাটফর্মার তৈরি করে।**

- **মাল্টি-এজেন্ট অর্কেস্ট্রেটর (Director Agent)**: টেক্সট প্রম্পট বিশ্লেষণ করে কাহিনি, কৌশল, প্ল্যাটফর্মার, গ্রাফিক্স, অডিও এবং গেম লজিক মডিউলে কাজ ভাগ করে দেয়।
- **দুটি মূল 2D গেম ঘরানা**: Top-Down RPG ও কৌশলগত বেস বিল্ডিং (সম্পদ, ব্যারাক, টাওয়ার, স্কোয়াড কমান্ড) এবং Action RPG Platformer (ড্যাশ, কম্বো, ফাঁদ, আউটপোস্ট প্রতিরক্ষা)।
- **ভিজ্যুয়াল ও অডিও সংশ্লেষণ**: টাইলসেট, আইসোমেট্রিক ম্যাপ, স্প্রাইটশিট, রেট্রো ও আধুনিক SFX এবং ডাইনামিক মিউজিক তৈরি করে।
- **লাইভ প্রিভিউ ও হট রিলোড**: WebView2 ও WebGL-এ তাৎক্ষণিক প্লে-টেস্ট, লাইভ ব্যালেন্স টিউনিং এবং স্বয়ংসম্পূর্ণ HTML5 প্যাকেজে এক্সপোর্ট।
- **3D UI ও কাস্টমাইজেশন**: ৮টি STORM SOFT থিম, ৬টি তাৎক্ষণিক UI ভাষা এবং Mutex-ভিত্তিক সিঙ্গেল ইনস্ট্যান্স সুরক্ষা।

রিলিজ থেকে `Setup.exe` বা পোর্টেবল `.zip` ডাউনলোড করুন, অথবা Windows-এ `build.ps1` চালিয়ে সোর্স থেকে বিল্ড করুন।

</div>

</details>

<details>
<summary><strong>日本語</strong></summary>

<div>

****STORM GAME SYSTEM** - C#・.NET・WebView2で構築されたマルチエージェントAIゲームスタジオ。2D RPG・戦略・プラットフォーマーの生成からWebGLライブプレビュー、HTML5書き出しまでを一貫して行えます。**

- **マルチエージェント統括 (Director Agent)**: テキストプロンプトを分解し、RPG物語・戦略・2Dアクション・画像・音響・ロジックの各モジュールを連携させます。
- **2つの基本2Dフォーマット**: 資源管理と基地建設を備えたトップダウンRPG/戦略、およびダッシュやコンボを備えた2DアクションRPGプラットフォーマーに対応。
- **グラフィック・サウンド生成**: タイルセット、アイソメトリックマップ、スプライトシート、レトロ/現代風SFX、動的BGMを自動合成します。
- **ライブプレビューとHTML5出力**: WebGL高速化されたWebView2でテスト中にパラメータを即時調整し、独立したHTML5/WebGLパッケージとして書き出せます。
- **立体3D UIと単一インスタンス保護**: 8種類のSTORM SOFTテーマ、6言語の即時切り替え、`Mutex`による多重起動防止を搭載。

リリースから `Setup.exe` またはポータブル `.zip` を取得するか、Windows上で `build.ps1` を実行してビルドしてください。

</div>

</details>

<details>
<summary><strong>简体中文</strong></summary>

<div>

****STORM GAME SYSTEM** - 基于 C#、.NET 与 WebView2 的多智能体 AI 游戏工作室，支持生成 2D RPG、策略与平台动作游戏，并提供实时 WebGL 预览与 HTML5 导出。**

- **多智能体编排器 (Director Agent)**：自动拆解文本提示词，调度剧情与 RPG、策略基地建设、2D 平台动作、美术、音效及游戏逻辑模块协同工作。
- **双核心 2D 游戏模式**：支持俯视角 RPG 与战术策略（资源经济、建筑建造、框选部队指令）以及 2D 动作 RPG 平台跳跃（冲刺、连招、陷阱与据点防守）。
- **美术与音频合成**：生成概念图、地图图块集、等距地图、精灵表、复古与现代 SFX 音效及动态背景音乐。
- **实时预览、热重载与 HTML5 导出**：内置 WebGL 加速的 WebView2 引擎，支持在试玩中实时调整数值平衡并导出为独立 HTML5/WebGL 包。
- **立体 3D 界面与单实例保护**：提供 8 套 STORM SOFT 主题、6 种即时切换界面语言，并通过系统 `Mutex` 保证单实例运行。

从发布页下载 `Setup.exe` 安装程序或便携版 `.zip` 压缩包，或在 Windows 上运行 `build.ps1` 从源码构建。

</div>

</details>

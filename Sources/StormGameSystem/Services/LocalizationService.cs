using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StormGameSystem.Services
{
    public class LocalizationService : INotifyPropertyChanged
    {
        private static LocalizationService? _instance;
        public static LocalizationService Instance => _instance ??= new LocalizationService();

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? LanguageChanged;

        private string _currentLanguage = "ru";
        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    SettingsService.Instance.Settings.Language = value;
                    SettingsService.Instance.SaveSettings();

                    OnPropertyChanged(nameof(CurrentLanguage));
                    OnPropertyChanged("Item[]");
                    LanguageChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public string this[string key] => GetString(key);

        private readonly Dictionary<string, Dictionary<string, string>> _dict = new();

        private LocalizationService()
        {
            InitTranslations();
            _currentLanguage = SettingsService.Instance.Settings.Language ?? "ru";
        }

        public string GetString(string key)
        {
            if (_dict.TryGetValue(_currentLanguage, out var d) && d.TryGetValue(key, out var v))
                return v;
            if (_dict.TryGetValue("ru", out var ru) && ru.TryGetValue(key, out var rv))
                return rv;
            return key;
        }

        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void InitTranslations()
        {
            var ru = new Dictionary<string, string>(); _dict["ru"] = ru;
            var en = new Dictionary<string, string>(); _dict["en"] = en;
            var de = new Dictionary<string, string>(); _dict["de"] = de;
            var fr = new Dictionary<string, string>(); _dict["fr"] = fr;
            var zh = new Dictionary<string, string>(); _dict["zh"] = zh;
            var ja = new Dictionary<string, string>(); _dict["ja"] = ja;

            Action<string, string, string, string, string, string, string> a = (k, r, e, d_val, f, z, j) =>
            {
                ru[k] = r; en[k] = e; de[k] = d_val; fr[k] = f; zh[k] = z; ja[k] = j;
            };

            // App & Header
            a("AppTitle", "STORM GAME SYSTEM", "STORM GAME SYSTEM", "STORM GAME SYSTEM", "STORM GAME SYSTEM", "STORM GAME SYSTEM", "STORM GAME SYSTEM");
            a("AppSubtitle", "Автономная мультиагентная ИИ-студия создания и тестирования игр", "Autonomous multi-agent AI game creation and live test studio", "Autonomes Multi-Agenten-KI-Spielerstellungs- und Teststudio", "Studio autonome multi-agents d'IA de création et de test de jeux", "自主多智能体 AI 游戏创作与实时测试工作室", "自律型マルチエージェントAIゲーム制作・リアルタイムテストスタジオ");
            a("ChipAgentsActive", "🧠 7 ИИ-агентов активно", "🧠 7 AI agents active", "🧠 7 KI-Agenten aktiv", "🧠 7 agents IA actifs", "🧠 7 个 AI 智能体运行中", "🧠 7体のAIエージェント稼働中");
            a("ChipEngineFps", "⚡ Движок WebGL 60 FPS", "⚡ WebGL engine 60 FPS", "⚡ WebGL-Engine 60 FPS", "⚡ Moteur WebGL 60 FPS", "⚡ WebGL 引擎 60 FPS", "⚡ WebGLエンジン 60 FPS");
            a("ChipAudioReady", "🔊 Синтез аудио готов", "🔊 Synth audio ready", "🔊 Synth-Audio bereit", "🔊 Audio synthétique prêt", "🔊 合成音频就绪", "🔊 シンセオーディオ準備完了");
            a("BtnResetWorld", "🔄 Сброс мира", "🔄 Reset world", "🔄 Welt zurücksetzen", "🔄 Réinitialiser le monde", "🔄 重置世界", "🔄 ワールドリセット");
            a("BtnExportGame", "📦 Экспорт игры", "📦 Export game", "📦 Spiel exportieren", "📦 Exporter le jeu", "📦 导出游戏", "📦 ゲームのエクスポート");

            // AI Chat & Presets
            a("ChatHeader", "Мультиагентный чат", "Multi-agent chat", "Multi-Agenten-Chat", "Discussion multi-agents", "多智能体对话", "マルチエージェントチャット");
            a("PresetsLabel", "Быстрые шаблоны генерации:", "Quick generation templates:", "Schnelle Generierungsvorlagen:", "Modèles de génération rapide :", "快速生成模板：", "クイック生成テンプレート：");
            a("PresetKnight", "⚔️ Рыцарь и база", "⚔️ Knight and base", "⚔️ Ritter und Basis", "⚔️ Chevalier et base", "⚔️ 骑士与基地", "⚔️ 騎士と拠点");
            a("PresetPlatformer", "🏃 2D Платформер", "🏃 2D Platformer", "🏃 2D-Plattformer", "🏃 Jeu de plateforme 2D", "🏃 2D 平台跳跃", "🏃 2Dプラットフォーマー");
            a("PresetBossWave", "👹 Волна боссов", "👹 Boss wave", "👹 Boss-Welle", "👹 Vague de boss", "👹 首领波次", "👹 ボスラッシュ");
            a("PresetEconomy", "🏰 Оборона базы", "🏰 Base defense", "🏰 Basisverteidigung", "🏰 Défense de base", "🏰 基地防御", "🏰 拠点防衛");
            a("PromptPlaceholder", "Опишите желаемую игровую механику, персонажа или квест...", "Describe game mechanic, character or quest...", "Beschreiben Sie Spielmechanik, Charakter oder Quest...", "Décrivez la mécanique, le personnage ou la quête...", "描述所需的游戏机制、角色或任务...", "ゲームシステム、キャラクター、クエストを入力...");
            a("BtnGenerate", "🚀 Генерация", "🚀 Generate", "🚀 Generieren", "🚀 Générer", "🚀 生成", "🚀 生成");

            // Inspector & Mode
            a("InspectorHeader", "Инспектор сущностей", "Entity inspector", "Entitäten-Inspektor", "Inspecteur d'entités", "实体检查器", "エンティティインスペクター");
            a("GameModeLabel", "Игровой режим:", "Game mode:", "Spielmodus:", "Mode de jeu :", "游戏模式：", "ゲームモード：");
            a("ModeTopDown", "🎮 2D Top-Down RPG и стратегия", "🎮 2D Top-Down RPG and strategy", "🎮 2D Top-Down RPG und Strategie", "🎮 RPG et stratégie 2D vue du dessus", "🎮 2D 俯视角 RPG 与策略", "🎮 2DトップダウンRPG＆ストラテジー");
            a("ModePlatformer", "🏃 2D Экшен-платформер RPG", "🏃 2D Action platformer RPG", "🏃 2D Action-Plattformer RPG", "🏃 Action-plateforme RPG 2D", "🏃 2D 动作平台 RPG", "🏃 2DアクションプラットフォーマーRPG");

            // RPG Stats
            a("StatsHeader", "Характеристики героя:", "Hero attributes:", "Heldenattribute:", "Attributs du héros :", "英雄属性：", "主人公ステータス：");
            a("StatAttack", "⚔️ Урон атаки:", "⚔️ Attack damage:", "⚔️ Angriffsschaden:", "⚔️ Dégâts d'attaque :", "⚔️ 攻击伤害：", "⚔️ 攻撃力：");
            a("StatArmor", "🛡️ Защита:", "🛡️ Armor:", "🛡️ Rüstung:", "🛡️ Armure :", "🛡️ 护甲防御：", "🛡️ 防御力：");
            a("StatStrength", "💪 Сила:", "💪 Strength:", "💪 Stärke:", "💪 Force :", "💪 力量：", "💪 腕力：");
            a("StatAgility", "🏃 Ловкость:", "🏃 Agility:", "🏃 Beweglichkeit:", "🏃 Agilité :", "🏃 敏捷：", "🏃 敏捷性：");
            a("StatIntelligence", "🔮 Интеллект:", "🔮 Intelligence:", "🔮 Intelligenz:", "🔮 Intelligence :", "🔮 智力：", "🔮 知力：");
            a("BtnApplyStats", "⚡ Применить к игре", "⚡ Apply to game", "⚡ Auf Spiel anwenden", "⚡ Appliquer au jeu", "⚡ 应用到游戏", "⚡ ゲームに適用");

            // Economy
            a("EconomyHeader", "Экономика и ресурсы:", "Economy and resources:", "Wirtschaft und Ressourcen:", "Économie et ressources :", "经济与资源：", "経済とリソース：");
            a("BtnAddGold", "🪙 +200 Золота", "🪙 +200 Gold", "🪙 +200 Gold", "🪙 +200 Or", "🪙 +200 金币", "🪙 +200 ゴールド");
            a("BtnAddWood", "🌲 +150 Дерева", "🌲 +150 Wood", "🌲 +150 Holz", "🌲 +150 Bois", "🌲 +150 木材", "🌲 +150 木材");
            a("BtnAddMana", "🔮 +100 Маны", "🔮 +100 Mana", "🔮 +100 Mana", "🔮 +100 Mana", "🔮 +100 法力", "🔮 +100 マナ");

            // Hotkeys
            a("HotkeysHeader", "Горячие клавиши:", "Controls and hotkeys:", "Tastenkombinationen:", "Raccourcis clavier :", "快捷键与操作：", "操作方法とショートカット：");
            a("HotkeysGuide", "• WASD / Мышь: Движение\n• 1, 2, 3, 4: Удар, Огонь, Щит, Шторм\n• B, T: Казармы, Башни\n• R, Y: Наем юнитов\n• Выделение рамкой + ПКМ: Команды армии",
                              "• WASD / Mouse: Movement\n• 1, 2, 3, 4: Strike, Fire, Shield, Storm\n• B, T: Barracks, Towers\n• R, Y: Recruit units\n• Box select + RMB: Army commands",
                              "• WASD / Maus: Bewegung\n• 1, 2, 3, 4: Schlag, Feuer, Schild, Sturm\n• B, T: Kasernen, Türme\n• R, Y: Einheiten anheuern\n• Rahmenauswahl + RMT: Armeebefehle",
                              "• WASD / Souris : Déplacement\n• 1, 2, 3, 4 : Frappe, Feu, Bouclier, Tempête\n• B, T : Casernes, Tours\n• R, Y : Recruter des unités\n• Sélection par cadre + Clic droit : Ordres armée",
                              "• WASD / 鼠标：移动\n• 1, 2, 3, 4：近战、烈焰、护盾、风暴\n• B, T：建造兵营、防御塔\n• R, Y：招募作战单位\n• 框选 + 右键：指挥部队",
                              "• WASD / マウス: 移動\n• 1, 2, 3, 4: 攻撃、火炎、シールド、ストーム\n• B, T: 兵舎・タワー建設\n• R, Y: ユニット雇用\n• 範囲選択 + 右クリック: 部隊指揮");

            // Theme & Language Pickers
            a("ThemeLabel", "Тема оформления:", "Theme:", "Design:", "Thème :", "主题风格：", "テーマ：");
            a("LanguageLabel", "Язык интерфейса:", "Language:", "Sprache:", "Langue :", "语言：", "言語：");
            a("ThemeDark", "STORM DARK — Тёмный кибер", "STORM DARK — Cyber Dark", "STORM DARK — Cyber-Dunkel", "STORM DARK — Cyber Sombre", "STORM DARK — 赛博暗黑", "STORM DARK — サイバーダーク");
            a("ThemeNight", "STORM NIGHT — Чёрный OLED", "STORM NIGHT — OLED Black", "STORM NIGHT — OLED Schwarz", "STORM NIGHT — Noir OLED", "STORM NIGHT — 纯黑 OLED", "STORM NIGHT — OLEDブラック");
            a("ThemeDay", "STORM DAY — Светлая тема", "STORM DAY — Light Theme", "STORM DAY — Helles Design", "STORM DAY — Thème Clair", "STORM DAY — 明亮浅色", "STORM DAY — ライトテーマ");
            a("ThemeMidnight", "STORM MIDNIGHT — Аметистовая ночь", "STORM MIDNIGHT — Amethyst Night", "STORM MIDNIGHT — Amethyst-Nacht", "STORM MIDNIGHT — Nuit Améthyste", "STORM MIDNIGHT — 紫晶之夜", "STORM MIDNIGHT — アメジストナイト");
            a("ThemeMatrix", "STORM MATRIX — Матричный зелёный", "STORM MATRIX — Matrix Green", "STORM MATRIX — Matrix-Grün", "STORM MATRIX — Vert Matrice", "STORM MATRIX — 黑客矩阵绿", "STORM MATRIX — マトリックスグリーン");
            a("ThemeCyberpunk", "STORM CYBERPUNK — Неон Найт-Сити", "STORM CYBERPUNK — Neon Night City", "STORM CYBERPUNK — Neon Night City", "STORM CYBERPUNK — Néon Night City", "STORM CYBERPUNK — 赛博朋克霓虹", "STORM CYBERPUNK — ネオンナイトシティ");
            a("ThemeFantasy", "STORM FANTASY — Королевское золото", "STORM FANTASY — Royal Gold", "STORM FANTASY — Königliches Gold", "STORM FANTASY — Or Royal", "STORM FANTASY — 皇家流金", "STORM FANTASY — ロイヤルゴールド");
            a("ThemeWarhammer", "STORM WARHAMMER 40K — Имперская готика", "STORM WARHAMMER 40K — Imperial Gothic", "STORM WARHAMMER 40K — Imperiale Gotik", "STORM WARHAMMER 40K — Gothique Impérial", "STORM WARHAMMER 40K — 帝国哥特", "STORM WARHAMMER 40K — インペリアルゴシック");

            // System & Notifications
            a("StatusReady", "Готов к созданию и генерации игровых миров", "Ready to create and generate game worlds", "Bereit zur Erstellung und Generierung von Spielwelten", "Prêt pour la création et la génération de mondes de jeu", "准备创建与生成游戏世界", "ゲームワールドの生成と制作の準備完了");
            a("StatusGenerating", "ИИ-агенты проектируют и компилируют игровой мир...", "AI agents are designing and compiling the game world...", "KI-Agenten entwerfen und kompilieren die Spielwelt...", "Les agents IA conçoivent et compilent le monde du jeu...", "AI 智能体正在设计与编译游戏世界...", "AIエージェントがゲーム世界を設計・コンパイル中...");
            a("StatusExportSuccess", "Игра успешно экспортирована в автономный HTML5 пакет", "Game successfully exported to standalone HTML5 package", "Spiel erfolgreich in eigenständiges HTML5-Paket exportiert", "Jeu exporté avec succès dans un package autonome HTML5", "游戏已成功导出为独立的 HTML5 软件包", "スタンドアロンHTML5パッケージとして正常に出力されました");
            a("MsgAlreadyRunning", "Экземпляр программы STORM GAME SYSTEM уже запущен на вашем компьютере.", "An instance of STORM GAME SYSTEM is already running on your computer.", "Eine Instanz von STORM GAME SYSTEM wird bereits auf Ihrem Computer ausgeführt.", "Une instance de STORM GAME SYSTEM est déjà en cours d'exécution.", "STORM GAME SYSTEM 的一个实例已在运行中。", "STORM GAME SYSTEM は既に実行されています。");
            a("CopyrightText", "STORM TEAM © 2026 • AI Native Game Ecosystem", "STORM TEAM © 2026 • AI Native Game Ecosystem", "STORM TEAM © 2026 • AI Native Game Ecosystem", "STORM TEAM © 2026 • AI Native Game Ecosystem", "STORM TEAM © 2026 • AI Native Game Ecosystem", "STORM TEAM © 2026 • AI Native Game Ecosystem");
        }
    }
}

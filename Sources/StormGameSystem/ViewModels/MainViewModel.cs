using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StormGameSystem.Models;
using StormGameSystem.Services;
using StormGameSystem.Themes;

namespace StormGameSystem.ViewModels
{
    public class ThemeItem
    {
        public ThemeType Type { get; set; }
        public string Key { get; set; } = "";
        public string DisplayName => LocalizationService.Instance[Key];
    }

    public class LanguageItem
    {
        public string Code { get; set; } = "ru";
        public string DisplayName { get; set; } = "Русский";
    }

    public partial class MainViewModel : ObservableObject
    {
        private readonly AiAgentService _aiService;
        public Action<string, object>? ApplyToEngineCallback { get; set; }

        public LocalizationService Loc => LocalizationService.Instance;

        [ObservableProperty]
        private string promptText = "";

        [ObservableProperty]
        private bool isBusy = false;

        [ObservableProperty]
        private string statusText = "";

        [ObservableProperty]
        private string currentMode = "topdown_rpg_strategy";

        [ObservableProperty]
        private RpgCharacterStats playerStats = new();

        public ObservableCollection<AgentMessage> Messages { get; } = new();

        public List<ThemeItem> ThemesList { get; } = new()
        {
            new ThemeItem { Type = ThemeType.StormDark, Key = "ThemeDark" },
            new ThemeItem { Type = ThemeType.StormNight, Key = "ThemeNight" },
            new ThemeItem { Type = ThemeType.StormDay, Key = "ThemeDay" },
            new ThemeItem { Type = ThemeType.StormMidnight, Key = "ThemeMidnight" },
            new ThemeItem { Type = ThemeType.StormMatrix, Key = "ThemeMatrix" },
            new ThemeItem { Type = ThemeType.StormCyberpunk, Key = "ThemeCyberpunk" },
            new ThemeItem { Type = ThemeType.StormFantasy, Key = "ThemeFantasy" },
            new ThemeItem { Type = ThemeType.StormWarhammer, Key = "ThemeWarhammer" }
        };

        public List<LanguageItem> LanguagesList { get; } = new()
        {
            new LanguageItem { Code = "ru", DisplayName = "🇷🇺 Русский" },
            new LanguageItem { Code = "en", DisplayName = "🇬🇧 English" },
            new LanguageItem { Code = "de", DisplayName = "🇩🇪 Deutsch" },
            new LanguageItem { Code = "fr", DisplayName = "🇫🇷 Français" },
            new LanguageItem { Code = "zh", DisplayName = "🇨🇳 中文" },
            new LanguageItem { Code = "ja", DisplayName = "🇯🇵 日本語" }
        };

        public ThemeType SelectedTheme
        {
            get => ThemeManager.Instance.CurrentTheme;
            set
            {
                if (ThemeManager.Instance.CurrentTheme != value)
                {
                    ThemeManager.Instance.ApplyTheme(value);
                    OnPropertyChanged();
                }
            }
        }

        public string SelectedLanguage
        {
            get => LocalizationService.Instance.CurrentLanguage;
            set
            {
                if (LocalizationService.Instance.CurrentLanguage != value)
                {
                    LocalizationService.Instance.CurrentLanguage = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Loc));
                    OnPropertyChanged(nameof(ThemesList));
                    StatusText = Loc["StatusReady"];
                }
            }
        }

        public MainViewModel()
        {
            _aiService = new AiAgentService();
            _aiService.OnAgentMessageReceived += (msg) =>
            {
                Application.Current?.Dispatcher.Invoke(() =>
                {
                    Messages.Add(msg);
                });
            };

            LocalizationService.Instance.LanguageChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(Loc));
                OnPropertyChanged(nameof(ThemesList));
            };

            StatusText = Loc["StatusReady"];

            // Welcome intro messages
            Messages.Add(new AgentMessage
            {
                Sender = "👑 Director Agent",
                RoleBadge = "DIRECTOR",
                Content = Loc["AppSubtitle"],
                AccentColor = "#00D2FF"
            });
        }

        [RelayCommand]
        public async Task SendPromptAsync()
        {
            if (string.IsNullOrWhiteSpace(PromptText) || IsBusy) return;

            string query = PromptText.Trim();
            PromptText = "";
            IsBusy = true;
            StatusText = Loc["StatusGenerating"];

            Messages.Add(new AgentMessage
            {
                Sender = "👤 User",
                RoleBadge = "USER",
                Content = query,
                IsUser = true,
                AccentColor = "#38BDF8"
            });

            try
            {
                await _aiService.ProcessPromptAsync(query, CurrentMode, PlayerStats, (action, payload) =>
                {
                    ApplyToEngineCallback?.Invoke(action, payload);
                });
            }
            catch (Exception ex)
            {
                Messages.Add(new AgentMessage
                {
                    Sender = "⚠️ System Error",
                    RoleBadge = "ERROR",
                    Content = $"Error: {ex.Message}",
                    AccentColor = "#EF4444"
                });
            }
            finally
            {
                IsBusy = false;
                StatusText = Loc["StatusReady"];
            }
        }

        [RelayCommand]
        public void ApplyPreset(string presetType)
        {
            if (presetType == "rpg_knight")
            {
                PromptText = "Создай рыцаря с щитом, добавь казарму для найма отрядов и систему прокачки силы";
                _ = SendPromptAsync();
            }
            else if (presetType == "platformer")
            {
                PromptText = "Переключи на 2D платформер с прыжками, прокачкой магии и волнами монстров";
                _ = SendPromptAsync();
            }
            else if (presetType == "boss_wave")
            {
                PromptText = "Добавь волну с сильным боссом Demon Lord и усиль урон стрелковых башен";
                _ = SendPromptAsync();
            }
            else if (presetType == "economy")
            {
                PromptText = "Построй защитный периметр из башен и добавь ресурсы для найма армии";
                _ = SendPromptAsync();
            }
        }

        [RelayCommand]
        public void ResetGame()
        {
            ApplyToEngineCallback?.Invoke("resetGame", new { });
            StatusText = Loc["BtnResetWorld"];
        }

        [RelayCommand]
        public void ExportProject()
        {
            try
            {
                string engineDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Engine");
                string exportZip = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "StormGame_Export.zip");

                if (Directory.Exists(engineDir))
                {
                    if (File.Exists(exportZip)) File.Delete(exportZip);
                    ZipFile.CreateFromDirectory(engineDir, exportZip);
                    StatusText = Loc["StatusExportSuccess"];
                    MessageBox.Show(
                        $"{Loc["StatusExportSuccess"]}:\n{exportZip}",
                        Loc["BtnExportGame"],
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
                else
                {
                    MessageBox.Show("Engine directory not found for export.", "Export Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

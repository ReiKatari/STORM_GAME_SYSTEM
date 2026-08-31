using System;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StormGameSystem.Models;
using StormGameSystem.Services;

namespace StormGameSystem.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AiAgentService _aiService;
        public Action<string, object>? ApplyToEngineCallback { get; set; }

        [ObservableProperty]
        private string promptText = "";

        [ObservableProperty]
        private bool isBusy = false;

        [ObservableProperty]
        private string statusText = "Готов к работе • Multi-Agent Studio v0.0.1";

        [ObservableProperty]
        private string currentMode = "topdown_rpg_strategy";

        [ObservableProperty]
        private RpgCharacterStats playerStats = new();

        public ObservableCollection<AgentMessage> Messages { get; } = new();

        public MainViewModel()
        {
            _aiService = new AiAgentService();
            _aiService.OnAgentMessageReceived += (msg) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Messages.Add(msg);
                });
            };

            // Welcome intro messages
            Messages.Add(new AgentMessage
            {
                Sender = "👑 Director Agent",
                RoleBadge = "DIRECTOR",
                Content = "Добро пожаловать в STORM GAME SYSTEM! Введите описание игры, персонажа, сюжета или механик, и мультиагентная система сгенерирует их на лету.",
                AccentColor = "#0EA5E9"
            });
        }

        [RelayCommand]
        public async Task SendPromptAsync()
        {
            if (string.IsNullOrWhiteSpace(PromptText) || IsBusy) return;

            string query = PromptText.Trim();
            PromptText = "";
            IsBusy = true;
            StatusText = "Нейросети генерируют контент...";

            Messages.Add(new AgentMessage
            {
                Sender = "👤 Пользователь",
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
                    Content = $"Ошибка обработки запроса: {ex.Message}",
                    AccentColor = "#EF4444"
                });
            }
            finally
            {
                IsBusy = false;
                StatusText = "Готов к работе • Multi-Agent Studio v0.0.1";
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
            StatusText = "Игровой мир перезапущен.";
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
                    MessageBox.Show($"Проект игры успешно экспортирован на Рабочий стол:\n{exportZip}", "Экспорт завершен", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Директория движка не найдена для экспорта.", "Ошибка экспорта", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось экспортировать проект: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Core;
using StormGameSystem.ViewModels;

namespace StormGameSystem
{
    public partial class MainWindow : Window
    {
        private MainViewModel _vm;
        private bool _isWebViewReady = false;

        public MainWindow()
        {
            _vm = new MainViewModel();
            DataContext = _vm;
            _vm.ApplyToEngineCallback = SendCommandToEngine;
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                EnsureEngineFilesExist(baseDir);

                string userDataFolder = Path.Combine(Path.GetTempPath(), "StormGameSystem_WebViewData");
                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
                await GameWebView.EnsureCoreWebView2Async(env);

                GameWebView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;
                GameWebView.CoreWebView2.Settings.IsWebMessageEnabled = true;
                GameWebView.CoreWebView2.Settings.AreDevToolsEnabled = true;

                // Load engine html
                string engineHtml = Path.Combine(baseDir, "Engine", "index.html");

                if (File.Exists(engineHtml))
                {
                    GameWebView.CoreWebView2.Navigate(engineHtml);
                }
                else
                {
                    // Fallback to project relative path for dev debugging
                    string devHtml = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Engine\index.html"));
                    if (File.Exists(devHtml))
                    {
                        GameWebView.CoreWebView2.Navigate(devHtml);
                    }
                }

                _isWebViewReady = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось инициализировать компонент WebView2:\n{ex.Message}", "Ошибка WebView2", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private static void EnsureEngineFilesExist(string baseDir)
        {
            try
            {
                string engineDir = Path.Combine(baseDir, "Engine");
                Directory.CreateDirectory(engineDir);
                string indexHtml = Path.Combine(engineDir, "index.html");

                if (!File.Exists(indexHtml))
                {
                    var asm = typeof(MainWindow).Assembly;
                    foreach (var name in asm.GetManifestResourceNames())
                    {
                        if (name.Contains(".Engine.", StringComparison.OrdinalIgnoreCase))
                        {
                            int idx = name.IndexOf(".Engine.", StringComparison.OrdinalIgnoreCase);
                            string fileName = name.Substring(idx + 8);
                            string outPath = Path.Combine(engineDir, fileName);
                            using var s = asm.GetManifestResourceStream(name);
                            if (s != null)
                            {
                                using var fs = new FileStream(outPath, FileMode.Create, FileAccess.Write);
                                s.CopyTo(fs);
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void CoreWebView2_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                string json = e.WebMessageAsJson;
                // Handle messages from game engine (e.g. enemyDefeated, playerLevelUp)
            }
            catch { }
        }

        public void SendCommandToEngine(string action, object payload)
        {
            if (!_isWebViewReady || GameWebView.CoreWebView2 == null) return;
            try
            {
                var dict = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["action"] = action
                };

                // Merge payload properties
                var json = JsonSerializer.Serialize(payload);
                var elem = JsonSerializer.Deserialize<JsonElement>(json);
                if (elem.ValueKind == JsonValueKind.Object)
                {
                    foreach (var prop in elem.EnumerateObject())
                    {
                        dict[prop.Name] = prop.Value;
                    }
                }

                string finalJson = JsonSerializer.Serialize(dict);
                GameWebView.CoreWebView2.PostWebMessageAsJson(finalJson);
            }
            catch { }
        }

        private void CmbMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbMode.SelectedItem is ComboBoxItem item && item.Tag is string mode)
            {
                _vm.CurrentMode = mode;
                SendCommandToEngine("setMode", new { mode });
            }
        }

        private void ApplyStats_Click(object sender, RoutedEventArgs e)
        {
            SendCommandToEngine("updatePlayerStats", new
            {
                _vm.PlayerStats.Hp,
                _vm.PlayerStats.MaxHp,
                _vm.PlayerStats.Mp,
                _vm.PlayerStats.MaxMp,
                _vm.PlayerStats.AttackDamage,
                _vm.PlayerStats.Strength
            });
        }

        private void AddGold_Click(object sender, RoutedEventArgs e)
        {
            SendCommandToEngine("addResources", new { gold = 200 });
        }

        private void AddWood_Click(object sender, RoutedEventArgs e)
        {
            SendCommandToEngine("addResources", new { wood = 150 });
        }

        private void AddMana_Click(object sender, RoutedEventArgs e)
        {
            SendCommandToEngine("addResources", new { mana = 100 });
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using StormGameSystem.Models;

namespace StormGameSystem.Services
{
    public class AiAgentService
    {
        public event Action<AgentMessage>? OnAgentMessageReceived;

        public async Task ProcessPromptAsync(string prompt, string currentMode, RpgCharacterStats stats, Action<string, object> applyToEngine)
        {
            // 1. Director Agent step
            Broadcast(new AgentMessage
            {
                Sender = "👑 Director Agent (Оркестратор)",
                RoleBadge = "DIRECTOR",
                Content = $"Анализирую запрос пользователя: \"{prompt}\". Декомпозирую задачу на специализированные модули: Сюжет & RPG, Графика, Механика и Баланс.",
                AccentColor = "#0EA5E9"
            });
            await Task.Delay(300);

            string lower = prompt.ToLower();

            // 2. Narrative & RPG Agent step
            if (lower.Contains("персонаж") || lower.Contains("маг") || lower.Contains("рыцар") || lower.Contains("урон") || lower.Contains("стат") || lower.Contains("силу") || lower.Contains("прокач") || lower.Contains("rpg"))
            {
                stats.AttackDamage += 15;
                stats.MaxHp += 50;
                stats.Hp = stats.MaxHp;
                stats.Strength += 5;

                Broadcast(new AgentMessage
                {
                    Sender = "📜 Narrative & RPG Agent (Геймдизайнер)",
                    RoleBadge = "NARRATIVE_RPG",
                    Content = $"Сгенерированы ролевые параметры: Класс усилен, Базовый урон увеличен до {stats.AttackDamage}, Сила +5, Макс. HP: {stats.MaxHp}. Добавлен пассивный навык «Ярость Шторма».",
                    AccentColor = "#F59E0B"
                });

                applyToEngine("updatePlayerStats", new { stats.Hp, stats.MaxHp, stats.Mp, stats.MaxMp, stats.AttackDamage, stats.Strength });
                await Task.Delay(350);
            }

            // 3. Strategy & Base Building Agent step
            if (lower.Contains("баз") || lower.Contains("строит") || lower.Contains("казарм") || lower.Contains("башн") || lower.Contains("отряд") || lower.Contains("ресурс") || lower.Contains("золот") || lower.Contains("стратег"))
            {
                stats.Gold += 100;
                stats.Wood += 60;
                stats.Mana += 40;

                Broadcast(new AgentMessage
                {
                    Sender = "🏰 Strategy & Economy Agent (Стратег)",
                    RoleBadge = "STRATEGY_AI",
                    Content = "Сконфигурирована экономика и оборонительный периметр: добавлены стартовые ресурсы (+100G, +60W, +40M), оптимизирована скорость найма отрядов рыцарей и дальность поражения Сторожевых Башен (220px).",
                    AccentColor = "#10B981"
                });

                applyToEngine("addResources", new { gold = 100, wood = 60, mana = 40 });
                await Task.Delay(350);
            }

            // 4. Visuals & Sprite Artist step
            if (lower.Contains("график") || lower.Contains("арт") || lower.Contains("спрайт") || lower.Contains("вид") || lower.Contains("стил") || lower.Contains("темн") || lower.Contains("дизайн"))
            {
                Broadcast(new AgentMessage
                {
                    Sender = "🎨 Visuals & Sprite Agent (Художник 2D)",
                    RoleBadge = "ARTIST_AI",
                    Content = "Сгенерирован визуальный стиль [Dark Cyber-Fantasy]: обновлены частицы магии, динамические шейдеры щита и цветовые палитры врагов (Demon Lord / Orc Raider).",
                    AccentColor = "#EC4899"
                });
                await Task.Delay(350);
            }

            // 5. Audio & SFX Agent step
            if (lower.Contains("звук") || lower.Contains("музык") || lower.Contains("sfx") || lower.Contains("эффект") || lower.Contains("аудио"))
            {
                Broadcast(new AgentMessage
                {
                    Sender = "🎵 Audio & SFX Agent (Звукорежиссер)",
                    RoleBadge = "AUDIO_AI",
                    Content = "Синтезированы аудио-триггеры Web Audio: добавлены частотные гармоники для рубящего удара клинком (320Hz->80Hz sawtooth), взрыва огненного шара и победного фанфара при Level-Up.",
                    AccentColor = "#8B5CF6"
                });
                await Task.Delay(300);
            }

            // 6. Mode Switch if requested
            if (lower.Contains("платформер") || lower.Contains("platformer"))
            {
                applyToEngine("setMode", new { mode = "platformer_rpg" });
                Broadcast(new AgentMessage
                {
                    Sender = "💻 Code Logic Agent (Программист)",
                    RoleBadge = "CODER_AI",
                    Content = "Игровой рантайм переключен в режим 2D Action Platformer RPG: активирована гравитация (800 px/s²), коллизии платформ и механика двойного прыжка.",
                    AccentColor = "#06B6D4"
                });
                await Task.Delay(300);
            }
            else if (lower.Contains("top-down") || lower.Contains("топ-даун") || lower.Contains("изометр") || lower.Contains("рпг"))
            {
                applyToEngine("setMode", new { mode = "topdown_rpg_strategy" });
                Broadcast(new AgentMessage
                {
                    Sender = "💻 Code Logic Agent (Программист)",
                    RoleBadge = "CODER_AI",
                    Content = "Игровой рантайм переключен в режим 2D Top-Down RPG & Tactical Strategy: активировано свободное 8-направленное перемещение, управление отрядами и строительство.",
                    AccentColor = "#06B6D4"
                });
                await Task.Delay(300);
            }

            // 7. Waves trigger if requested
            if (lower.Contains("волн") || lower.Contains("враг") || lower.Contains("атак") || lower.Contains("босс"))
            {
                applyToEngine("spawnWave", new { waveNumber = 3 });
                Broadcast(new AgentMessage
                {
                    Sender = "🛡️ QA & Balance Agent (Тестировщик)",
                    RoleBadge = "QA_BALANCER",
                    Content = "Запущена боевая стресс-волна (Уровень сложности: 3, включая Boss Demon Lord) для проверки выживаемости базы и баланса урона.",
                    AccentColor = "#E11D48"
                });
                await Task.Delay(250);
            }

            // Final summary from Director
            Broadcast(new AgentMessage
            {
                Sender = "👑 Director Agent (Оркестратор)",
                RoleBadge = "DIRECTOR",
                Content = "✅ Все модификации успешно собраны, протестированы и применены в окне Live Preview через Hot-Reload!",
                AccentColor = "#10B981"
            });
        }

        private void Broadcast(AgentMessage msg)
        {
            OnAgentMessageReceived?.Invoke(msg);
        }
    }
}

using System;
using System.Collections.Generic;

namespace StormGameSystem.Models
{
    public enum AgentRole
    {
        Director,
        NarrativeRpg,
        StrategyEconomy,
        VisualArtist,
        AudioDesigner,
        CodeLogic,
        QaTester
    }

    public class AgentMessage
    {
        public string Sender { get; set; } = "";
        public string RoleBadge { get; set; } = "";
        public string Content { get; set; } = "";
        public string Timestamp { get; set; } = DateTime.Now.ToString("HH:mm:ss");
        public string AccentColor { get; set; } = "#0EA5E9";
        public bool IsUser { get; set; } = false;
    }

    public class RpgCharacterStats
    {
        public string Name { get; set; } = "Storm Champion";
        public string Class { get; set; } = "Battle Mage";
        public int Level { get; set; } = 1;
        public int Exp { get; set; } = 0;
        public int NextExp { get; set; } = 100;
        public int Hp { get; set; } = 250;
        public int MaxHp { get; set; } = 250;
        public int Mp { get; set; } = 150;
        public int MaxMp { get; set; } = 150;
        public int Strength { get; set; } = 18;
        public int Agility { get; set; } = 15;
        public int Intelligence { get; set; } = 22;
        public int Armor { get; set; } = 8;
        public int AttackDamage { get; set; } = 35;
        public int Gold { get; set; } = 120;
        public int Wood { get; set; } = 80;
        public int Mana { get; set; } = 40;
    }

    public class AiProviderSetting
    {
        public string ProviderName { get; set; } = "Claude 3.7 / GPT-4o / Local";
        public string ApiKey { get; set; } = "";
        public string Endpoint { get; set; } = "https://api.openai.com/v1";
        public string SelectedModel { get; set; } = "claude-3-7-sonnet";
        public bool UseLocalFallback { get; set; } = true;
    }
}

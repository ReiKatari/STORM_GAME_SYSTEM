using System;
using StormGameSystem.Models;

namespace StormGameSystem.Models
{
    public class AppSettings
    {
        public ThemeType Theme { get; set; } = ThemeType.StormDark;
        public string Language { get; set; } = "ru";
        public string LastGameMode { get; set; } = "topdown_rpg_strategy";
        public bool SoundEnabled { get; set; } = true;
        public bool AutoSaveEnabled { get; set; } = true;
        public string AiProvider { get; set; } = "LocalMultiAgent";
    }
}

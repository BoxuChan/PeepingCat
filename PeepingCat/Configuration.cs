using Dalamud.Configuration;

using System;
using System.IO;
using System.Numerics;

namespace PeepingCat;

[Serializable]
public class Configuration : IPluginConfiguration {
    public int Version { get; set; } = 1;

    public bool SoundEnabled { get; set; }
    public bool SoundEnabledWindowClosed { get; set; }
    public bool SuppressSoundWhileInDuty { get; set; } = true;
    public bool SuppressSoundWhileInPvP { get; set; } = true;
    public bool HideWindowWhileInDuty { get; set; }
    public float SoundVolume { get; set; } = 0.5f;
    public int SoundCooldownSeconds { get; set; } = 5;
    public static string OriginalSoundFile => Path.Combine(BasePath, "assets", "alert.wav");
    public string SoundFilePath { get; set; } = OriginalSoundFile;
    public bool OpenOnLogin { get; set; } = true;
    public bool ShowSettingsButton { get; set; } = true;
    public bool AllowMovingMainWindow { get; set; } = true;
    public bool AllowResizingMainWindow { get; set; } = true;
    public bool AllowClosingWithEscape { get; set; }
    public bool ShowInCombat { get; set; }
    public bool ShowInCutscenes { get; set; }
    public bool TellOption { get; set; } = true;
    public bool EmoteOption { get; set; } = true;
    public bool AdventurePlateOption { get; set; } = true;
    public bool ExamineOption { get; set; } = true;
    public bool StalkOption { get; set; }
    public bool StalkOwnMinionPet { get; set; }
    public bool SearchInfoOption { get; set; } = true;
    public bool LodestoneOption { get; set; } = true;
    public bool ViewSearchInfoOption { get; set; } = true;
    public bool BuffInfoOption { get; set; } = true;
    public bool ColourMoodlesNearby { get; set; }
    public Vector4 moodlesColour { get; set; } = new Vector4(0.8f, 0.5f, 1.0f, 1.0f);
    public bool ShowNoViewersText { get; set; }
    public bool DetectSelfTarget { get; set; }
    public bool Chat2MenuOption { get; set; } = false;
    public Vector4 targetingColour { get; set; } = new Vector4(0.0431f, 0.9569f, 0.1804f, 1.0000f);
    public Vector4 unloadedColour { get; set; } = new Vector4(0.5f, 0.5f, 0.5f, 1f);
    public Vector4 loadedColour { get; set; } = new Vector4(1f, 1f, 1f, 1f);
    public bool LogParty { get; set; } = true;
    public bool LogAlliance { get; set; } = true;
    public bool LogInCombat { get; set; } = true;
    public bool KeepHistory { get; set; } = true;
    public bool HistoryWhenClosed { get; set; } = true;
    public bool KeepOwnCompanionHistory { get; set; } = false;
    public int NumHistory { get; set; } = 15;
    public bool ShowTimestamps { get; set; } = true;
    public bool ShowTargetCount { get; set; } = false;
    public bool ShowGlobalTotal { get; set; } = false;
    public bool PauseCountersInDuty { get; set; } = false;
    public int HideTargetNotes { get; set; } = 0;
    public bool RecordCompanionStats { get; set; } = false;
    public bool CompanionAlwaysRecord { get; set; } = false;
    public bool LogInDuties { get; set; } = false;
    public bool Use24HourTime { get; set; } = true;
    public bool MarkTargeted { get; set; }
    public Vector4 MarkTargetedColour { get; set; } = new Vector4(0f, 1f, 0f, 1f);
    public float MarkTargetedSize { get; set; } = 4f;
    public bool MarkTargeting { get; set; }
    public Vector4 MarkTargetingColour { get; set; } = new Vector4(1f, 0f, 0f, 1f);
    public float MarkTargetingSize { get; set; } = 4f;
    public bool UseXIVMessenger { get; set; }
    public bool UsePetNicknames { get; set; }
    public bool HideBadge { get; set; }

    public readonly string DevVersion = "2.8.5.0";
    
    public static string BasePath = Plugin.PluginInterface.GetPluginConfigDirectory();

    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}

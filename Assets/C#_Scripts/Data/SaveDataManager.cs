using UnityEngine;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Generic; //lists
using System.IO; //file management
using System;

public enum SaveType { Config, Player }

public class SaveDataManager
{
    public static ConfigData configdata;
    public static PlayerData playerdata;
    
    public static void Save(SaveType type)
    {
        BinaryFormatter serializer = new BinaryFormatter();
        FileStream stream;

        switch (type)
        {
            case SaveType.Config: // Save configuration data
                stream = new FileStream(Application.persistentDataPath + "/Data/Config.snzx", FileMode.Create);
                serializer.Serialize(stream, configdata);
                break;
            case SaveType.Player: // Save player progress
                stream = new FileStream(Application.persistentDataPath + "/Data/Save.snzx", FileMode.Create);
                serializer.Serialize(stream, playerdata);
                break;
            default:
                Debug.LogError("Cannot save a save type of " + type + ". Saving PlayerData instead.");
                stream = new FileStream(Application.persistentDataPath + "/Data/Save.snzx", FileMode.Create);
                serializer.Serialize(stream, playerdata);
                break;
        }
        stream.Close();
    }

    public static void Load(SaveType type)
    {
        BinaryFormatter serializer = new BinaryFormatter();
        FileStream stream;

        switch (type)
        {
            case SaveType.Config: // Load configuration data
                if (File.Exists(Application.persistentDataPath + "/Data/Config.snzx"))
                {
                    stream = new FileStream(Application.persistentDataPath + "/Data/Config.snzx", FileMode.Open);
                    configdata = (ConfigData)serializer.Deserialize(stream);
                    stream.Close();
                }
                else
                    RebuildFile(type);
                break;
            case SaveType.Player: // Load player data
                if (File.Exists(Application.persistentDataPath + "/Data/Save.snzx"))
                {
                    stream = new FileStream(Application.persistentDataPath + "/Data/Save.snzx", FileMode.Open);
                    playerdata = (PlayerData)serializer.Deserialize(stream);
                    stream.Close();
                }
                else
                    RebuildFile(type);
                break;
            default:
                Debug.LogError("Cannot load a save type of " + type + ". Loading PlayerData instead.");
                if (File.Exists(Application.persistentDataPath + "/Data/Save.snzx"))
                {
                    stream = new FileStream(Application.persistentDataPath + "/Data/Save.snzx", FileMode.Open);
                    playerdata = (PlayerData)serializer.Deserialize(stream);
                    stream.Close();
                }
                else
                    RebuildFile(type);
                break;
        }
    }

    public static void RebuildFile(SaveType type)
    {
        Directory.CreateDirectory(Application.persistentDataPath + "/Data");
        Debug.Log("New save of type " + type + " is located at: " + Application.persistentDataPath + "/Data");

        switch (type)
        {
            case SaveType.Config:
                //Debug.Log("Rebuilding config.snzx file");
                configdata = new ConfigData();
                Save(SaveType.Config);
                break;
            case SaveType.Player:
                //Debug.Log("Rebuilding save.snzx file");
                playerdata = new PlayerData();
                Save(SaveType.Player);
                break;
            default:
                //Debug.Log("SaveDataManager doesn't know which file needs repairs.");
                break;
        }
    }
}

[Serializable]
public class ConfigData
{
    public AudioSettings audioSettings = new AudioSettings();
    public ScreenSettings screenSettings = new ScreenSettings();
    public ControlSettings controlSettings = new ControlSettings();
}

[Serializable]
public class AudioSettings
{
    readonly float DEFAULT_MASTER = 1;
    readonly float DEFAULT_MUSIC = 0.4f;
    readonly float DEFAULT_SFX = 0.75f;

    public float Master { get; private set; }
    public float Music { get; private set; }
    public float SFX { get; private set; }

    // Cannot use  Mathf.Clamp01(value) with get; and set;, because it SOMEHOW leads to StackOverflowException.
    public void SetMaster(float f) { Master = Mathf.Clamp01(f); }
    public void SetMusic(float f) { Music = Mathf.Clamp01(f); }
    public void SetSFX(float f) { SFX = Mathf.Clamp01(f); }

    public AudioSettings()
    {
        SetMaster(DEFAULT_MASTER);
        SetMusic(DEFAULT_MUSIC);
        SetSFX(DEFAULT_SFX);
    }
}

[Serializable]
public class ScreenSettings
{
    public int width;
    public int height;
    public int antiAliasing;
    public int refreshRate { get; private set; }
    public int vsync;
    public bool isFullscreen;
    public bool FPScounter;
    public float bloom;
    public float vignette;
    public float contrast;
    public float chromaticAberration;

    public ScreenSettings()
    {
        width = Screen.width;
        height = Screen.height;
        antiAliasing = 3;
        refreshRate = Screen.currentResolution.refreshRate;
        vsync = 1;
        isFullscreen = Screen.fullScreen;
        FPScounter = false;
        bloom = 2;
        vignette = 1;
        contrast = 2;
        chromaticAberration = 1;
    }
}

[Serializable]
public class ControlSettings
{
    public enum ControlType { Joystick, Tap }
    public ControlType controlType;

    public ControlSettings()
    {
        controlType = ControlType.Joystick;
    }
}

[Serializable]
public class PlayerData
{
    public MetaStats metaStats = new MetaStats();
    public Progress progress = new Progress();
    public PartyStats partyStats = new PartyStats();
    public Inventory inventory = new Inventory();
}

[Serializable]
public class MetaStats
{
    public int TotalPlayTimeSeconds;
    public int GameOvers;
    public DateTime startTime; // used to keep track of current play session time
    public TimeSpan playTime; // used to keep track of current play session time
    public int Encounters;

    public MetaStats()
    {
        TotalPlayTimeSeconds = 0;
        GameOvers = 0;
        playTime = TimeSpan.Zero;
        startTime = DateTime.Now;
        Encounters = 0;
    }
}

[Serializable]
public class Progress
{
    public int SceneNumber;
    public float respawnPointX;
    public float respawnPointY;

    public int CurrentEncounterID;
    public List<int> Graveyard;

    public Progress()
    {
        SceneNumber = 0;
        respawnPointX = 0;
        respawnPointY = 0;
        Graveyard = new List<int>();
        ResetEncounterList();
    }

    public void ResetEncounterList()
    {
        Graveyard.Clear();
        CurrentEncounterID = -1;
    }

    public void SendToGraveyard()
    {
        Debug.Log("Attempting to send " + CurrentEncounterID + " to the graveyard.");
        if (CurrentEncounterID >= 0)
        {
            Debug.Log("Sending " + CurrentEncounterID + " to the graveyard.");
            if(!Graveyard.Contains(CurrentEncounterID))
                Graveyard.Add(CurrentEncounterID);
        }
        CurrentEncounterID = -1;
    }
}

[Serializable]
public class PartyStats
{
    [Serializable]
    public class PartyMember // Same fields as PlayerActor, but Actors are not serializable
    {
        public string Name;
        public string Skill1;
        public string Skill2;
        public string Skill3;
        public string Skill4;
        public Stats stats;

        public PartyMember() // Constructor for basic party member
        {
            Name = "Missing No.";
            Skill1 = "BasicAttack";
            Skill2 = "BasicAttack";
            Skill3 = "BasicAttack";
            Skill4 = "BasicAttack";
            stats = new Stats
            {
                MaxHealth = 999,
                CurrentHealth = 999,
                Power = 999,
                Agility = 999,
                Endurance = 999,
                Blood = 100,
                BloodRate = 100,
                Type = BloodType.Dream
            };
        }
    }

    public const int MAX_PARTY_MEMBERS = 3;
    public List<PartyMember> party { get; private set; }
    public PartyMember Maria;
    public PartyMember Rio;
    public PartyMember Delta;

    public PartyStats() // Constructor
    {
        Maria = new PartyMember
        {
            Name = "Maria",
            Skill1 = "Transfusion",
            stats = new Stats
            {
                MaxHealth = 40,
                CurrentHealth = 40,
                Power = 5,
                Agility = 7,
                Endurance = 10,
                Blood = 50,
                BloodRate = 33,
                Type = BloodType.Solar
            }
        };
        Rio = new PartyMember
        {
            Name = "Rio",
            Skill1 = "Neutrino Flash",
            stats = new Stats
            {
                MaxHealth = 30,
                CurrentHealth = 30,
                Power = 10,
                Agility = 5,
                Endurance = 7,
                Blood = 50,
                BloodRate = 25,
                Type = BloodType.Cyber
            }
        };
        Delta = new PartyMember
        {
            Name = "Delta",
            Skill1 = "Viper Rush",
            stats = new Stats
            {
                MaxHealth = 25,
                CurrentHealth = 25,
                Power = 7,
                Agility = 10,
                Endurance = 5,
                Blood = 50,
                BloodRate = 15,
                Type = BloodType.Devil
            }
        };

        party = new List<PartyMember>(); // Create a new list of party members
        AddPartyMember(Maria); // Add the default member (Maria) to the list
    }

    public void AddPartyMember(PartyMember newMember) // Adds a party member to the party list
    {
        if(party.Count < MAX_PARTY_MEMBERS) // Check if there is space in the party
            party.Add(newMember); // Add the new member to the party
    }
}

[Serializable]
public class Inventory
{
    public List<string> abilitiesList;
    public List<Item> itemsList;
    public int Sparks { get; private set; }

    public Inventory()
    {
        Sparks = 99999;
        abilitiesList = new List<string> { "BasicAttack" };
        itemsList = new List<Item>();
    }

    // Cannot use  Mathf.Clamp() with get; and set;, because it SOMEHOW leads to StackOverflowException.
    public void AddSparks(int amount) { Sparks = Mathf.Clamp(Sparks + amount, 0, 99999); }
}
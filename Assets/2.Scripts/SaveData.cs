using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public string chapterName;
    public int dialogIndex;
    public string bgmName;
    public string backgroundName;

    public string saveDate;


    public List<string> inventoryItems = new List<string>();
    public List<string> splinters = new List<string>();

    public List<AffectionEntry> affectionList = new List<AffectionEntry>();
}

[Serializable]
public class AffectionEntry
{
    public string character;
    public int value;

    public AffectionEntry(string character, int value)
    {
        this.character = character;
        this.value = value;
    }
}

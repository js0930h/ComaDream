using UnityEngine;

[System.Serializable]
public class SplinterData
{
    public string id;
    public string name;
    public string description;

    public SplinterData() { }

    public SplinterData(string id, string name, string description)
    {
        this.id = id;
        this.name = name;
        this.description = description;
    }
}
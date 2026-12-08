
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LegendPlayer
{
    public int id;
    public string playerName;
    public string nationality;
    public string position;
    public int overall;
    public int age;
    public string description;
}

[CreateAssetMenu(fileName = "LegendDatabase", menuName = "VFM/Legend Database")]
public class LegendDatabase : ScriptableObject
{
    public List<LegendPlayer> legends = new List<LegendPlayer>();

    public LegendPlayer GetLegendById(int id)
    {
        return legends.Find(p => p.id == id);
    }

    public void AddLegend(LegendPlayer player)
    {
        if (player != null)
            legends.Add(player);
    }
}

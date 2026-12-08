
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDatabase", menuName = "VFM/Player Database")]
public class PlayerDatabase : ScriptableObject
{
    public List<PlayerData> players = new List<PlayerData>();

    public PlayerData GetPlayerById(int id)
    {
        return players.Find(p => p.id == id);
    }

    public List<PlayerData> GetPlayersByPosition(string position)
    {
        return players.FindAll(
            p => p.position == position
        );
    }

    public void AddPlayer(PlayerData player)
    {
        if (player != null)
            players.Add(player);
    }

    public bool RemovePlayer(int id)
    {
        PlayerData player = GetPlayerById(id);

        if (player == null)
            return false;

        players.Remove(player);
        return true;
    }
}

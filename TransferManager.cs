
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ClubTransferAccount
{
    public string clubId;
    public string clubName;
    public long budget;
}

[Serializable]
public class TransferRecord
{
    public string playerId;
    public string playerName;
    public string fromClubId;
    public string toClubId;
    public long transferFee;
    public string transferDate;
}

public class TransferManager : MonoBehaviour
{
    public List<ClubTransferAccount> clubs = new List<ClubTransferAccount>();
    public List<TransferRecord> transferHistory = new List<TransferRecord>();

    public bool TransferPlayer(
        PlayerData player,
        string fromClubId,
        string toClubId,
        long transferFee)
    {
        if (player == null || transferFee < 0)
            return false;

        if (fromClubId == toClubId)
            return false;

        ClubTransferAccount buyer = clubs.Find(
            c => c.clubId == toClubId);

        ClubTransferAccount seller = clubs.Find(
            c => c.clubId == fromClubId);

        if (buyer == null || seller == null)
            return false;

        if (buyer.budget < transferFee)
            return false;

        buyer.budget -= transferFee;
        seller.budget += transferFee;

        transferHistory.Add(new TransferRecord
        {
            playerId = player.id,
            playerName = player.playerName,
            fromClubId = fromClubId,
            toClubId = toClubId,
            transferFee = transferFee,
            transferDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        });

        Debug.Log("Chuyển nhượng thành công: " + player.playerName);
        return true;
    }

    public void AddClub(string clubId, string clubName, long budget)
    {
        if (string.IsNullOrEmpty(clubId))
            return;

        if (clubs.Exists(c => c.clubId == clubId))
            return;

        clubs.Add(new ClubTransferAccount
        {
            clubId = clubId,
            clubName = clubName,
            budget = Math.Max(0, budget)
        });
    }

    public long GetClubBudget(string clubId)
    {
        ClubTransferAccount club = clubs.Find(
            c => c.clubId == clubId);

        return club != null ? club.budget : 0;
    }
}

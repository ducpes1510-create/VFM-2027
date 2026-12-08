
using System;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public int id;
    public string playerName;
    public int age;
    public string nationality;
    public string position;

    public int overall;
    public int potential;

    public int pace;
    public int shooting;
    public int passing;
    public int dribbling;
    public int defending;
    public int physical;

    public int stamina = 100;
    public int morale = 100;
    public int fitness = 100;

    public bool isInjured;
    public bool isSuspended;
}

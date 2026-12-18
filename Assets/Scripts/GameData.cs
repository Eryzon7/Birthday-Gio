using System;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance { get; private set; }
    public bool[] gamePlayed = new bool[5];


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool CheckIfPlayed(int game)
    {
        if (gamePlayed[game])
        {
            return true;
        }
        return false;
    }
}
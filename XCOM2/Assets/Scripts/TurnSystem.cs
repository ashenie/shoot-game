using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
public class TurnSystem : MonoBehaviour
{
    public static TurnSystem instance;
    public event EventHandler OnTurnChanged;

    private int turnNumber=1;
    private bool isPlayerTurn;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(instance);
            return;
        }
        instance = this;
        isPlayerTurn = true;
    }

    public void NextTurn()
    {
        turnNumber++;
        isPlayerTurn=!isPlayerTurn;
        OnTurnChanged?.Invoke(this, EventArgs.Empty);
    }

    public int GetTrunNumber()
    {
        return turnNumber;
    }

    public bool IsPlayerTurn()
    {
        return isPlayerTurn;
    }
    
}

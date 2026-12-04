using UnityEngine;
using System;

public class Subject : MonoBehaviour
{
    public event Action playerIsDead;
    public event Action<Vector2> playerLanded;
    public event Action<Vector2> enemyStomped;
    public event Action playerJumped;
    public event Action playerWon;
    public event Action playerDeath;

    public void deadAchivement()
    {
        Debug.Log("thingaling");
        playerIsDead?.Invoke();       
    }

    //VFX events
    public void NotifyLanding(Vector2 position)
    {
        playerLanded?.Invoke(position);
    }

    public void NotifyStomp(Vector2 position)
    {
        enemyStomped?.Invoke(position);
    }
    public void NotifyJump()
    {
        playerJumped?.Invoke();
    }
    public void NotifyWon()
    {
        playerWon?.Invoke();
    }
    public void NotifyDeath()
    {
        playerDeath?.Invoke();
    }
}

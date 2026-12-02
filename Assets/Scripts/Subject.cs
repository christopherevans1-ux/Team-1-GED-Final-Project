using UnityEngine;
using System;

public class Subject : MonoBehaviour
{
    public event Action playerIsDead;

    public void deadAchivement()
    {
        Debug.Log("thingaling");
        playerIsDead?.Invoke();
        
    }
}

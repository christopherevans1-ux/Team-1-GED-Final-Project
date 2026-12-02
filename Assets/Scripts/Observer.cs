using UnityEngine;
using System;

public class Observer : MonoBehaviour
{
    [SerializeField] private Subject Player;
    [SerializeField] private GameObject loserAchivementText;

    public void playerDied()
    {
        Debug.Log("Achivement unlocked: You Suck");
        loserAchivementText.SetActive(true);
    }
      
    private void Awake()
    {
        if(Player != null)
        {
            Debug.Log("has subscribed");
            Player.playerIsDead += playerDied;
        }
    }

    private void OnDestroy()
    {
        if(Player != null)
        {
            Debug.Log("has unsubscribed");
            Player.playerIsDead -= playerDied;
        }
    }
}

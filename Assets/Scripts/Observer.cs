using Chapter.Singleton;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Observer : MonoBehaviour
{
    [SerializeField] private Subject Player;
    [SerializeField] private GameObject loserAchivementText;
    [SerializeField] private GameManager gameManager;
  
    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        RebindPlayer();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Unsubscribe();
    }
    private void Subscribe()
    {
        if (Player != null)
        {
            Debug.Log("has subscribed");
            Player.playerIsDead += playerDied;
            Player.playerLanded += HandleLanding;
            Player.enemyStomped += HandleStomp;
            Player.playerJumped += HandleJump;
            Player.playerWon += HandleWin;
            Player.playerDeath += HandleDeath;
        }
    }

    private void Unsubscribe()
    {
        if (Player != null)
        {
            Debug.Log("has unsubscribed");
            Player.playerIsDead -= playerDied;
            Player.playerLanded -= HandleLanding;
            Player.enemyStomped -= HandleStomp;
            Player.playerJumped -= HandleJump;
            Player.playerWon -= HandleWin;
            Player.playerDeath -= HandleDeath;
        }
    }

    private void RebindPlayer()
    {
        Unsubscribe();
        GameObject newPlayer = GameObject.Find("Player");
        Player = newPlayer!=null ? newPlayer.GetComponent<Subject>() : null;
        if (newPlayer != null)
        {
            AudioManager.Instance.SetAudioSource(newPlayer.GetComponent<AudioSource>());
        }
        Subscribe();
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RebindPlayer();
    }
    private void HandleLanding(Vector2 position)
    {
        gameManager.PlayLanding(position);
    }
    private void HandleStomp(Vector2 position)
    {
        gameManager.PlayStomp(position);
        AudioManager.Instance.PlayEnemyDeathSound();
    }
    private void HandleJump()
    {
        AudioManager.Instance.PlayJumpSound();
    }
    private void HandleWin()
    {
        AudioManager.Instance.PlayWinSound();
    }
    public void playerDied()
    {
        Debug.Log("Achivement unlocked: You Suck");
        loserAchivementText.SetActive(true);
    }
    public void HandleDeath()
    {
        AudioManager.Instance.PlayDeadSound();
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace Chapter.Singleton
{
    public class GameManager : Singleton<GameManager>
    {
        GameObject player;
        public GameObject goal;
        public EnemySpawner spawner;
        public bool isPaused = false;
        public float timer = 0f;
        public float undoTimer = 0f;
        private ICommand pauseCommand;
        public GameObject winText;
        public GameObject rebindText;
        [SerializeField] private BasicESpawner factory;
        public Observer firstDeathAchievement;
        private bool firstTime = false;
        [SerializeField] private VFXEffects vfxEffects;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //Enemy enemy = spawner.SpawnEnemy();
        }

        // Update is called once per frame
        void Update()
        {
            pauseCommand = new ActionCommands(TogglePause);
            //rebindText = GameObject.Find("Rebine Panel");
            player = GameObject.Find("Player");
            winText = player.GetComponent<Movement>().winText;
            spawner = FindAnyObjectByType<EnemySpawner>();
            factory = FindObjectOfType<BasicESpawner>();
            goal = GameObject.Find("Goal");
            undoTimer += Time.deltaTime;

            SpawnLoop();
            deathRestart();
            winSequence();

            if(player.GetComponent<Movement>().isDead == true && firstTime == false)
            {
                firstDeathAchievement.playerDied();
                firstTime = true;
            }

            if(!KeyRebineMenu.isOpen && Input.GetKeyDown(KeyBindings.Pause))
            {
                pauseCommand.Execute();
            }
        }

        public void deathRestart()
        {
            if (Input.GetKeyDown(KeyBindings.Restart) && player.GetComponent<Movement>().isDead == true)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                player.GetComponent<Movement>().isDead = false;
            }
        }

        public void SpawnLoop()
        {
            timer += Time.deltaTime;
            if(timer >= 3 && player.GetComponent<Movement>().hasWon == false)
            {
                Enemy enemyBasic = factory.SpawnEnemy(EnemyType.Basic, spawner.transform.position);
                //Enemy enemy = spawner.SpawnEnemy(EnemyType.Basic, spawner.transform.position);
                timer = 0;
            }
        }

        public void PauseGame()
        {
            isPaused = true;
            Time.timeScale = 0;
            rebindText.SetActive(true);
        }

        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1;
            rebindText.SetActive(false);
        }

        public void winSequence()
        {
            if(player.GetComponent<Movement>().hasWon == false) winText.SetActive(false);
            if (player.GetComponent<Movement>().hasWon == true)
            {
                winText.SetActive(true);
            }
        }
        public void TogglePause()
        {
            if(isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }

        public void PlayLanding(Vector2 position)
        {
            vfxEffects.PlayLanding(position);
        }
        public void PlayStomp(Vector2 position)
        {
            vfxEffects.PlayStomp(position);
        }
    }
}
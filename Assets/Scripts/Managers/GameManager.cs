using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Veilya
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] UIManager uiManager;
        [SerializeField] PlayerController player;
        [SerializeField] RespawnManager respawnManager;

        public enum GameState
        {
            GameIntro,
            GameStart,
            GamePlaying,
            Paused,
            GameOver,
            GameEnd
        }

        public GameState currentGameState = GameState.GameIntro;

        public Action<Enemy> onEnemyDeath;


        #region Singleton

        public static GameManager instance;
        public static GameManager GetInstance()
        {
            return instance;
        }

        void SetSingleton()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        #endregion

        void Awake()
        {
            SetSingleton();
        }

        void Start()
        {
            if (player != null)
            {
                player.OnDeath -= OnGameOver;
                player.OnDeath += OnGameOver;
            }
                
            ChangeState(GameState.GameStart);
        }

        public void ChangeState(GameState newState)
        {
            if (currentGameState == newState)
                return;

            currentGameState = newState;

            switch (newState)
            {
                case GameState.GameIntro:
                    OnGameIntro();
                    break;
                case GameState.GameStart:
                    OnGameStart();
                    break;
                case GameState.GamePlaying:
                    OnGamePlaying();
                    break;
                case GameState.Paused:
                    OnPaused();
                    break;
                case GameState.GameOver:
                    OnGameOver();
                    break;
                case GameState.GameEnd:
                    OnGameEnd();
                    break;

            }
        }

        void Update()
        {
            if (currentGameState == GameState.GameOver || currentGameState == GameState.GameEnd)
                return;

            if (PlayerInput.Instance != null && PlayerInput.Instance.escPressed)
            {
                if (currentGameState == GameState.Paused)
                {
                    ChangeState(GameState.GamePlaying);
                }
                else if (currentGameState == GameState.GamePlaying)
                {
                    ChangeState(GameState.Paused);
                }
            }
        }

        public void NotifyDeath(Enemy enemy)
        {
            onEnemyDeath?.Invoke(enemy);
        }

        public void OnGameIntro()
        {
            Debug.Log("Game intro");
        }

        public void OnGameStart()
        { 
            Time.timeScale = 1f;
            ChangeState(GameState.GamePlaying);
            Debug.Log("Game start state");
        }

        public void OnGameOver()
        {
            Time.timeScale = 0f;
            currentGameState = GameState.GameOver;
            uiManager.ShowGameOver();

            Debug.Log("Game over state");
        }

        public void OnPaused()
        {
            Time.timeScale = 0f;
            uiManager.ShowPauseMenu();
            Debug.Log("Game paused");
        }

        public void OnGamePlaying()
        {
            Time.timeScale = 1f;
            uiManager.HideMenu();
            Debug.Log("Game is playing..");
        }

        public void OnGameEnd()
        {
            Time.timeScale = 0f;
            uiManager.ShowGameEnd();
            Debug.Log("Game has ended");
        }


        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            Debug.Log("Game is restarting..");
        }

        public void ResumeGame()
        {
            ChangeState(GameState.GamePlaying);
        }

        public void RespawnAtCheckpoint()
        {
            if (!respawnManager.RespawnCheckpoint())
            {
                RestartGame();
                return;
            }
            ChangeState(GameState.GamePlaying);
        }

        void OnDestroy()
        {
            if (player != null)
            {
                player.OnDeath -= OnGameOver;
            }

            if (instance == this)
            {
                instance = null;
            }
        }
    }
}

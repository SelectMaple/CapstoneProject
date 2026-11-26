using System;
using System.Collections;
using UnityEngine;

namespace Veilya
{
    public class GameManager : MonoBehaviour
    {

        [SerializeField] PlayerController player;
        bool isPlaying; 


        public Action onGameStart;
        public Action onGameEnd;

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
                Destroy(this);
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
            StartGame();
        }

        public void NotifyDeath(Enemy enemy)
        {

        }

        public bool isPlayer()
        {
            return isPlaying;
        }

        public void StartGame()
        {
            isPlaying = true;

            player.OnDeath += StopGame;
            onGameStart?.Invoke();
        }

        public void StopGame()
        {
            isPlaying = false;
        }

    }
}

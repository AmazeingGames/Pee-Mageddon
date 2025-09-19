using System;
using UnityEngine;

namespace _Scripts
{
    public class PissHandler : MonoBehaviour
    {
        [SerializeField] int pissCapacity = 400;
        [SerializeField] ParticleSystem pissParticles;

        public static event Action PissEmptied;
        public static event Action PissFilled;
        public static event Action<int, int> PissValueChanged;
        public static event Action PissNearlyEmpty;
        public static event Action<bool, GameObject> EnergyDrinkTargeted;
        
        int _currentPissRemaining;
        bool _currentlyColliding;
        bool _currentlyPissing = false;
        bool _isTargetingEnergyDrink;

        void Start()
        {
            _currentPissRemaining = pissCapacity;
        }

        void FixedUpdate()
        {
            if (!_currentlyPissing) return;
            
            if (_currentPissRemaining <= 0)
            {
                PissEmptied?.Invoke();
                _currentlyPissing = false;
                pissParticles.Stop();
                return;
            } else if (_currentPissRemaining == pissCapacity / 4)
            {
                PissNearlyEmpty?.Invoke();
            }
            if (pissParticles.isStopped) pissParticles.Play();
            
            _currentPissRemaining--;
            PissValueChanged?.Invoke(pissCapacity, _currentPissRemaining);
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Powerup")) return;
            EnergyDrinkTargeted?.Invoke(true, other.gameObject);
        }
        
        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Powerup")) return;
            EnergyDrinkTargeted?.Invoke(false, other.gameObject);
        }

        void OnTriggerStay(Collider other)
        {
            EnemyLogic enemyLogic = other.gameObject.GetComponent<EnemyLogic>();
            if (!enemyLogic || _currentPissRemaining <= 0) return;
            enemyLogic.HitBuilding();
        }

        void OnEnable()
        {
            GameManager.GameStateChanged += HandleGameStateChange;
            FirstPersonController.EnergyDrinkDrank += RefillPiss;
        }
        void OnDisable()
        {
            GameManager.GameStateChanged -= HandleGameStateChange;
            FirstPersonController.EnergyDrinkDrank -= RefillPiss;
        }

        void RefillPiss()
        {
            _currentPissRemaining = pissCapacity;
            PissValueChanged?.Invoke(pissCapacity, _currentPissRemaining);
            PissFilled?.Invoke();
            _currentlyPissing = true;
        }
        
        void HandleGameStateChange(GameState gameState)
        {
            switch (gameState)
            {
                case GameState.GameLaunch:
                    pissParticles.Stop();
                    _currentlyPissing = false;
                    _currentPissRemaining = pissCapacity;
                    break;
                case GameState.Gameplay:
                    pissParticles.Play();
                    _currentlyPissing = true;
                    break;
                case GameState.GameOver:
                    pissParticles.Stop();
                    _currentlyPissing = false;
                    break;
            }
        }
    }
}
using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class EnemyLogic : MonoBehaviour
{

    [Header("References")]
    [SerializeField] Building buildingStats;
    [SerializeField] Slider healthSlider;

    public static event Action<int, int> BuildingDestroyed;
    int _health;
    int _maxHealth;
    GameObject _player;
    Material _randomMaterial;
    

    void Start()
    {
        InitializeBuilding();
        _player = GameObject.FindGameObjectWithTag("MainCamera");
        healthSlider.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!healthSlider.IsActive()) return;
        healthSlider.transform.LookAt(_player.transform);
    }

    void InitializeBuilding()
    {
        _maxHealth = buildingStats.health;
        _health = _maxHealth;
    }

    public void HitBuilding()
    {
        if (_health == _maxHealth)
        {
            healthSlider.gameObject.SetActive(true);
        }
        _health -= 1;
        _health = Mathf.Max(_health, 0);
        
        healthSlider.value = _health / (float)_maxHealth;

        if (_health <= 0)
        {
            DestroyBuilding();
        }
    }


    void DestroyBuilding()
    {
        BuildingDestroyed?.Invoke(buildingStats.scoreValue, buildingStats.timeValue);
        Destroy(gameObject);
    }
}
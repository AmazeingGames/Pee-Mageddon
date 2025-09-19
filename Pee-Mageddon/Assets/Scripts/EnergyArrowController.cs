using System;
using UnityEngine;

public class EnergyArrowController : MonoBehaviour
{
    [SerializeField] GameObject energyArrowVisuals;
    GameObject _energyTarget;
    
    void Start()
    {
        HideArrow();
    }

    // Update is called once per frame
    void Update()
    {
        TrackTarget();
    }

    void TrackTarget()
    {
        if (!_energyTarget) return;
        gameObject.transform.LookAt(_energyTarget.transform);
    }
    
    void ShowArrow()
    {
        energyArrowVisuals.SetActive(true);
    }
    void HideArrow()
    {
        energyArrowVisuals.SetActive(false);
    }

    void HandleEnergySpawn(GameObject energyTarget)
    {
        _energyTarget = energyTarget;
        ShowArrow();
    }

    void HandleEnergyDeath()
    {
        HideArrow();
        _energyTarget = null;
    }

    void OnEnable()
    {
        EnergyDrinkController.EnergyDrinkSpawned += HandleEnergySpawn;
        EnergyDrinkController.EnergyDrinkDestroyed += HandleEnergyDeath;
    }
    void OnDisable()
    {
        EnergyDrinkController.EnergyDrinkSpawned -= HandleEnergySpawn;
        EnergyDrinkController.EnergyDrinkDestroyed -= HandleEnergyDeath;
    }
}

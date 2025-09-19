using System;
using System.Collections;
using UnityEngine;

public class EnergyDrinkController : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 25f;
    [SerializeField] float maxHoverDistance = 1.5f;
    [SerializeField] float minHoverDistance = 1f;
    [SerializeField] float hoverSpeed = 1f;
    
    public static event Action<GameObject> EnergyDrinkSpawned;
    public static event Action EnergyDrinkDestroyed;

    void OnDestroy()
    {
        EnergyDrinkDestroyed?.Invoke();
    }

    HoverDirection _lastDirection;
    enum HoverDirection { Up, Down }
    
    void Start()
    {
        _lastDirection = HoverDirection.Up;
        EnergyDrinkSpawned?.Invoke(gameObject);
    }
    
    void Update()
    {
        RotateCan();
        HoverCan();
    }
    
    void RotateCan()
    {
        transform.Rotate(Vector3.up * (rotationSpeed * Time.deltaTime), Space.World);
    }

    void HoverCan()
    {

        if (_lastDirection == HoverDirection.Up && transform.position.y >= maxHoverDistance)
        {
            _lastDirection = HoverDirection.Down;
            transform.position = new Vector3(transform.position.x, transform.position.y - hoverSpeed * Time.deltaTime, transform.position.z);
        } else if (_lastDirection == HoverDirection.Down && transform.position.y <= minHoverDistance)
        {
            _lastDirection = HoverDirection.Up;
            transform.position = new Vector3(transform.position.x, transform.position.y + hoverSpeed * Time.deltaTime, transform.position.z);       
        }
        else
        {
            var newYPosition = HoverDirection.Up == _lastDirection ? transform.position.y + hoverSpeed * Time.deltaTime : transform.position.y - hoverSpeed * Time.deltaTime;
            transform.position = new Vector3(transform.position.x, newYPosition, transform.position.z);       
        }
    }
}

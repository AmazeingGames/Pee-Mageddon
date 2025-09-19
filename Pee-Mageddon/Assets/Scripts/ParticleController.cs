using System;
using UnityEngine;

public class ParticleController : MonoBehaviour
{
    ParticleSystem _particleSystem;

    void Start()
    {
        _particleSystem = gameObject.GetComponent<ParticleSystem>();
    }
    

    void EmitParticles()
    {
        _particleSystem.Emit(5);
    }
}
// TODO: Pass in the object being interacted with and check before emitting particles.
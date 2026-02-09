using UnityEngine;

namespace SuperCold
{
    [RequireComponent(typeof(ParticleSystem))]
    public class DestroyAfterPlayParticles : MonoBehaviour
    {
        private ParticleSystem System;

        private void Start()
        {
            System = GetComponent<ParticleSystem>();
        }
        private void Update()
        {
            if(!System.isPlaying) Destroy(gameObject);
        }
    }
}
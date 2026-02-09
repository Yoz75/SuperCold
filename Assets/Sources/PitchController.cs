using UnityEngine;

namespace SuperCold
{
    [RequireComponent(typeof(AudioSource))]
    public class PitchController : MonoBehaviour
    {
        [SerializeField] private float MinimalPitch = 0.25f;
        private AudioSource AudioSource;

        private void Start()
        {
            AudioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            AudioSource.pitch = Mathf.Clamp(Time.timeScale, MinimalPitch, 1);
        }
    }
}

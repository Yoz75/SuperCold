using UnityEngine;

namespace SuperCold
{
    /// <summary>
    /// Lerps color using Time.TimeScale as T
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ColorTimeLerp : MonoBehaviour
    {
        [SerializeField] private Color FrozenTimeColor, NormalTimeColor;

        private SpriteRenderer Renderer;

        private void Start()
        {
            Renderer = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            Renderer.color = Color.Lerp(FrozenTimeColor, NormalTimeColor, Time.TimeScale);
        }
    }
}

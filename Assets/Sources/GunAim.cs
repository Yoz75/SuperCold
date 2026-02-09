using UnityEngine;
using UnityEngine.UI;

namespace SuperCold
{
    [RequireComponent(typeof(LineRenderer))]
    public class GunAim : MonoBehaviour
    {
        [SerializeField] private int AimIterations = 2;
        [SerializeField] private float MaxAimDistance;
        [SerializeField] private LayerMask AimLayerMask;

        private LineRenderer Renderer;
        private const float Epsilon = 0.0001f;

        private void Start()
        {
            Renderer = GetComponent<LineRenderer>();
            Renderer.positionCount = AimIterations + 1;
        }

        private void Update()
        {
            Vector2 position = transform.position;
            Vector2 direction = transform.right.normalized;

            int pointIndex = 0;
            Renderer.positionCount = AimIterations + 1;

            Renderer.SetPosition(pointIndex++, position);

            for (int i = 0; i < AimIterations; i++)
            {
                RaycastHit2D hit = Physics2D.Raycast(position, direction, MaxAimDistance, AimLayerMask);

                if (hit.collider != null)
                {
                    Renderer.SetPosition(pointIndex++, hit.point);

                    direction = Vector3.Reflect(direction, hit.normal).normalized;
                    position = hit.point + direction * Epsilon;
                }
                else
                {
                    Renderer.SetPosition(pointIndex++, position + direction * MaxAimDistance);
                    break;
                }
            }

            Renderer.positionCount = pointIndex;
        }
        
    }
}
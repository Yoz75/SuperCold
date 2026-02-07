using UnityEngine;

namespace SuperCold
{
    public static class Rotator
    {
        /// <summary>
        /// Rotates the transform to face the given point in world space.
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="point"></param>
        public static void RotateTo(Transform transform, Vector3 point)
        {
            Vector2 direction = point - transform.position;
            float rotationAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, rotationAngle);
        }
    }
}
using UnityEngine;

namespace SuperCold
{
    /// <summary>
    /// Shields an object from bullets
    /// </summary>
    public class BulletsShield : MonoBehaviour
    {
        [SerializeField] int PlayerBulletLayer;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(collision.gameObject.layer == PlayerBulletLayer)
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
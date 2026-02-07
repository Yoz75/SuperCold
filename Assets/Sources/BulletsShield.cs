using Unity.VisualScripting;
using UnityEngine;

namespace SuperCold
{
    /// <summary>
    /// Shields an object from bullets
    /// </summary>
    public class BulletsShield : MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D collision)
        {
            var bullet = collision.gameObject.GetComponent<Bullet>();
            if(bullet != null)
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
using Unity.VisualScripting;
using UnityEngine;

namespace SuperCold
{
    /// <summary>
    /// Shields an object from bullets
    /// </summary>
    public class BulletsShield : MonoBehaviour
    {
        [SerializeField] private int BulletsLayer;
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(collision.gameObject.layer == BulletsLayer)
            {
                Destroy(collision.gameObject);
            }
        }
    }
}
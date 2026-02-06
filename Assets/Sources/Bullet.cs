using UnityEngine;

namespace SuperCold
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float Speed;
        [SerializeField] private uint AvailableRicochets;
        [SerializeField] private float Damage;

        private Rigidbody2D Rigidbody;

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Rigidbody.linearVelocityX = Speed;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var health = collision.gameObject.GetComponent<Health>();
            
            if (health != null)
            {

            }

            if(AvailableRicochets <= 0) Destroy(gameObject);
        }
    }
}

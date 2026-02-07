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
            Rigidbody.linearVelocity = transform.TransformDirection(Speed * Vector3.right);            
        }

        /*private void FixedUpdate()
        {
            Rigidbody.linearVelocity = Rigidbody.linearVelocity.normalized * Speed * Time.timeScale;
        }*/

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var health = collision.gameObject.GetComponent<Health>();
            
            if (health != null)
            {
                health.Damage(Damage);
                Destroy(gameObject);
            }

            if(AvailableRicochets <= 0) Destroy(gameObject);
            AvailableRicochets--;

            /*var v = Rigidbody.linearVelocity;
            var n = collision.GetContact(0).normal;

            Rigidbody.linearVelocity = Vector2.Reflect(v, n);*/
        }
    }
}

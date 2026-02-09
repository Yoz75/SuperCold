using UnityEngine;

namespace SuperCold
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float Speed;
        [SerializeField] private uint AvailableRicochets;
        [SerializeField] private float Damage;
        [SerializeField] private int EnemyBulletsLayer;

        private Rigidbody2D Rigidbody;

        private void Start()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            Rigidbody.linearVelocity = transform.TransformDirection(Speed * Vector3.right);

            GameObject.FindGameObjectWithTag("ShotSoundPlayer").GetComponent<AudioSource>().Play();
        }

        private void Update()
        {
            // A kostyl but I have only 3 hours (actually I already spent more, so let's don't refactor all game only cuz I want to remove slowmo
            // when player shoots a bullet
            if(gameObject.layer != EnemyBulletsLayer)
            {
                Time.timeScale = 1;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var health = collision.gameObject.GetComponent<Health>();
            
            if(gameObject.layer == EnemyBulletsLayer && collision.gameObject.CompareTag("Enemy"))
            {
                Destroy(gameObject);
                return;
            }

            if (health != null)
            {
                health.Damage(Damage);
                Destroy(gameObject);
            }

            if(AvailableRicochets <= 0) Destroy(gameObject);
            AvailableRicochets--;
        }
    }
}

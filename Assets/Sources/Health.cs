using UnityEngine;
using UnityEngine.Events;

namespace SuperCold
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private UnityEvent Died_;
        [SerializeField] private float MaxHealth;

        public UnityEvent Died
        {
            get => Died_; 
        }

        public float Value
        {
            get;
            private set;
        }

        private void Start()
        {
            Value = MaxHealth;
        }

        /// <summary>
        /// Deal damage to health
        /// </summary>
        /// <param name="damage"></param>
        public void Damage(float damage)
        {
            Value -= damage;
            Value = Mathf.Clamp(Value, 0f, MaxHealth);

            if(Value <= 0)
            {
                Died.Invoke();
            }
        }

        /// <summary>
        /// Heal the health
        /// </summary>
        /// <param name="health"></param>
        public void Heal(float health)
        {
            Value += health;
            Value = Mathf.Clamp(Value, 0f, MaxHealth);

            // Heal can be used with negative values so check it anyway >:(
            if(Value <= 0)
            {
                Died.Invoke();
            }
        }
    }
}
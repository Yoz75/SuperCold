using UnityEngine;

namespace SuperCold
{
    /// <summary>
    /// Just a wrapper to destroy the gameobject
    /// </summary>
    public class Destroyable : MonoBehaviour
    {
        public void Destroy()
        {
            Destroy(gameObject);
        }
    }
}
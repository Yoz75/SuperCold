using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


namespace SuperCold
{
    // God, it's like I'm making an AAA game, not a little 3 hours thing
    /// <summary>
    /// Calls event when action performed
    /// </summary>
    public class OnActionPerformer : MonoBehaviour
    {
        [SerializeField] UnityEvent Performed;
        [SerializeField] InputActionReference Action;

        private void Start()
        {
            Action.action.performed += (_) => Performed.Invoke();
        }
    }
}
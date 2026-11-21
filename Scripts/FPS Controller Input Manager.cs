using UnityEngine;

namespace Mirror_Server_Authoritative_FPS_Controller
{
    public abstract class FPSControllerInputManager : MonoBehaviour
    {
        public static FPSControllerInputManager instance { private set; get; }

        [SerializeField] protected internal abstract KeyCode sprintingKey { get; }
        [SerializeField] protected internal abstract KeyCode crouchKey { get; }
        [SerializeField] protected internal abstract KeyCode jumpingKey { get; }
        [SerializeField] protected internal abstract KeyCode forwardKey { get; }
        [SerializeField] protected internal abstract KeyCode leftKey { get; }
        [SerializeField] protected internal abstract KeyCode backKey { get; }
        [SerializeField] protected internal abstract KeyCode rightKey { get; }

        protected virtual void Start()
        {
            if(instance != null)
            {
                Destroy(this.gameObject);

                return;
            }

            instance = this;

            DontDestroyOnLoad(gameObject);
        }
    }
}
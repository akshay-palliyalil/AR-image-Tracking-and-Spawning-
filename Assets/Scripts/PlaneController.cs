    using UnityEngine;

    public class PlaneController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float speed = 3f;
        [SerializeField] private float rotationSpeed = 7f;
        [SerializeField] private Animator animator;

    private FixedJoystick joystick;
        private Rigidbody rb;
        //private Animator animator;

        private bool isSpinning;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        animator = GetComponentInChildren<Animator>();

        Debug.Log(animator.runtimeAnimatorController);

        rb.useGravity = false;
    }

    private void Start()
        {
        Debug.Log(animator.runtimeAnimatorController);

        joystick = FindFirstObjectByType<FixedJoystick>();

            if (joystick == null)
            {
                Debug.LogError("Joystick Missing");
            }
        }

        private void FixedUpdate()
        {
            if (joystick == null || isSpinning) return;

            float horizontal = joystick.Horizontal;
            float vertical = joystick.Vertical;

            Vector3 movement =
                new Vector3(horizontal, 0f, vertical);

            movement = Vector3.ClampMagnitude(movement, 1f);

            rb.linearVelocity = Vector3.Lerp(
                rb.linearVelocity,
                movement * speed,
                5f * Time.fixedDeltaTime
            );

            if (movement.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(movement.normalized)
                    * Quaternion.Euler(0f, 180f, 0f);

                rb.MoveRotation(
                    Quaternion.Slerp(
                        rb.rotation,
                        targetRotation,
                        rotationSpeed * Time.fixedDeltaTime
                    )
                );
            }

            if (animator != null)
            {
                animator.SetBool("IsFlying", true);
            }
        RotatePlane();
        }

        // BUTTON FUNCTION
        private void RotatePlane()
        {

          if (Input.GetKeyDown(KeyCode.Space))
          {
            animator.SetTrigger("Spin");
          }
            
        }

   
    }
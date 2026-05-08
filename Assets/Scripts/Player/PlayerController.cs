using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float gravity = 2.5f;
    [SerializeField] private float crouchSpeed = 1.5f;

    [Header("Agacharse")]
    [SerializeField] private float standHeight = 1.8f;
    [SerializeField] private float crouchHeight = 1.0f;
    [SerializeField] private float crouchTransitionSpeed = 10f;
    [SerializeField] private float standCameraY = 1.6f;
    [SerializeField] private float crouchCameraY = 0.9f;
    private CapsuleCollider capsule;


    [Header("Camara")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    // Limites verticales de la camara
    [SerializeField] private float pitchMin = -80f;
    [SerializeField] private float pitchMax = 80f;
    // Referencia al transform de la camara 
    [SerializeField] private Transform cameraTransform;
    float pitch;    // Acumulador del pitch (rotacion X de la camara)
    float yawDelta; // Yaw pendiente de aplicar al Rigidbody en FixedUpdate

    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference look;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference sprint;
    [SerializeField] private InputActionReference crouch;

    [Header("Components")]
    [SerializeField] private Animator animator;

    [Header("Respiracion")]
    [SerializeField] private AudioClip breathingClip;
    [SerializeField][Range(0f, 2f)] private float breathingVolume = 0.3f;
    private AudioSource breathingAudio;

    Vector2 moveDirection;
    Vector2 lookDirection;

    // Flag que indica si el player esta apoyado en algun piso
    bool isGrounded;
    bool isCrouching;
    private Rigidbody rb;

    public static bool InputLocked { get; set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        // Evita que la fisica rote al player por colisiones
        rb.freezeRotation = true;
        
       
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (breathingClip != null)
        {
            breathingAudio = gameObject.AddComponent<AudioSource>();
            breathingAudio.clip = breathingClip;
            breathingAudio.loop = true;
            breathingAudio.volume = breathingVolume;
            breathingAudio.playOnAwake = false;
            breathingAudio.Play();
        }
    }

    void Update()
    {
        if (InputLocked)
        {
            moveDirection = Vector2.zero;
            lookDirection = Vector2.zero;
            return;
        }

        moveDirection = move.action.ReadValue<Vector2>();
        lookDirection = look.action.ReadValue<Vector2>();

        if (jump.action.WasPressedThisFrame() && isGrounded)
            HandleJump();

        HandleCameraLook();
        HandleCrouch();
        MoveAnimation(moveDirection);
        JumpAnimation();
    }

    void JumpAnimation()
    {
        animator.SetBool("IsJump", !isGrounded);
        animator.SetBool("IsGrounded", isGrounded); 
    }

    private void FixedUpdate()
    {
        isGrounded = false;

        // Aplicamos la rotacion horizontal con MoveRotation para que el motor de fisica la integre bien
        if (yawDelta != 0f)
        {
            Quaternion deltaRot = Quaternion.Euler(0f, yawDelta, 0f);
            rb.MoveRotation(rb.rotation * deltaRot);
            yawDelta = 0f;
        }

        HandleMovement();

        if (rb.linearVelocity.y < 0f)
        {
            // Sumamos gravedad extra cuando cae
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (gravity - 1f) * Time.fixedDeltaTime;
        }

        
    }

    public void HandleMovement()
    {
        Vector2 direction = moveDirection;
        bool isSprinting = sprint.action.IsPressed() && !isCrouching;

        float currentSpeed;
        if (isCrouching)
        {
            currentSpeed = crouchSpeed;
        }
        else if (isSprinting)
        {
            currentSpeed = runSpeed;
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        // Direccion relativa a la orientacion actual del player.
        Vector3 dir = (transform.forward * direction.y) + (transform.right * direction.x);
        Vector3 targetHorizontal = dir.normalized * currentSpeed;

        // Seteamos velocity SOLO en X/Z y preservamos la Y actual
        Vector3 vel = rb.linearVelocity;
        vel.x = targetHorizontal.x;
        vel.z = targetHorizontal.z;
        rb.linearVelocity = vel;
    }

    void MoveAnimation(Vector2 direction)
    {
        animator.SetFloat("Speed", direction.sqrMagnitude);

        animator.SetFloat("xDir", direction.x);
        animator.SetFloat("yDir", direction.y);

    }

    void JumAnimation()
    {
        animator.SetBool("IsJump", true);
    }
    void LandAnimation()
    {
        animator.SetBool("IsJump", false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        LandAnimation();
    }

    private void OnCollisionExit(Collision collision)
    {
        JumAnimation();
    }


    public void HandleCameraLook()
    {
        Vector2 lookDelta = lookDirection;
        Vector2 look = lookDelta * mouseSensitivity;

        // YAW: acumulamos el delta horizontal para aplicarlo en FixedUpdate
        yawDelta += look.x;

        // PITCH: acumulamos el eje Y invertido 
        pitch = Mathf.Clamp(pitch - look.y, pitchMin, pitchMax);

        // Aplicamos el pitch SOLO a la camara para que el cuerpo del player no se incline.
        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }


    public void HandleJump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
    }

    public void HandleCrouch()
    {
        isCrouching = crouch.action.IsPressed();

        if (capsule == null)
        {
            return;
        }

        float targetHeight;

        if (isCrouching)
        {
            targetHeight = crouchHeight;
        }
        else
        {
            targetHeight = standHeight;
        }

        capsule.height = Mathf.Lerp(capsule.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
        capsule.center = new Vector3(capsule.center.x, capsule.height / 2f, capsule.center.z);

        if (cameraTransform != null)
        {
            float targetCamY;
            if (isCrouching)
            {
                targetCamY = crouchCameraY;
            }
            else
            {
                targetCamY = standCameraY;
            }

            Vector3 camPos = cameraTransform.localPosition;
            camPos.y = Mathf.Lerp(camPos.y, targetCamY, Time.deltaTime * crouchTransitionSpeed);
            cameraTransform.localPosition = camPos;
        }
    }

    // Mientras el player este tocando algo cuya superficie apunte hacia arriba, lo consideramos apoyado en un piso. 
    private void OnCollisionStay(Collision collision)
    {
        foreach (var contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

}

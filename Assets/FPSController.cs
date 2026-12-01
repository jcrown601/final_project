using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float gravity = -19.62f;
    public float mouseSensitivity = 2f;
    public Transform cameraTransform;
    public float distanceFromPlayer = 5f;
    public float cameraHeight = 2f;
     public float pitchLimit = 85f;

    private CharacterController controller;
    private float verticalVelocity;
    private float turnSmoothVelocity;
    private float cameraYaw;
    private float cameraPitch;
    public float jumpHeight = 2f;
    public AudioClip clip;
    private AudioSource audioSource;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape pressed");
            QuitGame();
        }

        HandleMovement();
    }

    void LateUpdate()
    {
        HandleCameraOrbit();
    }
    
    void HandleCameraOrbit()
    {
        cameraYaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        cameraPitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch, -pitchLimit, pitchLimit);

        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0f);

        Vector3 pivotPoint = transform.position + Vector3.up * cameraHeight;
        Vector3 offset = rotation * new Vector3(0f, cameraHeight, -distanceFromPlayer);
        cameraTransform.position = pivotPoint + offset;
        cameraTransform.LookAt(pivotPoint);
    }

    void HandleMovement()
    {
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");     

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            audioSource.PlayOneShot(clip);
        }

        Vector3 move = (camForward * vertical + camRight * horizontal).normalized;
        if (move.magnitude > 1f)
        {
            move.Normalize();
        }
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * moveSpeed * Time.deltaTime);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

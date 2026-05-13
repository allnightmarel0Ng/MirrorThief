using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Движение")]
    public float moveSpeed = 8f;
    public float mouseSensitivity = 2f;

    [Header("Попытки")]
    public int maxAttempts = 3;
    [HideInInspector] public int currentAttempts;

    [Header("Чекпоинт")]
    public Transform checkpoint;

    [HideInInspector] public bool isHacking;

    private Rigidbody rb;
    private float rotationY = 0f;
    private float rotationX = 0f;
    private Transform camTransform;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentAttempts = maxAttempts;

        if (Camera.main != null)
            camTransform = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (isHacking) return;
        HandleMouseLook();
    }

    void FixedUpdate()
    {
        if (isHacking) return;
        HandleMovement();
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationY += mouseX;
        transform.rotation = Quaternion.Euler(0f, rotationY, 0f);

        if (camTransform != null)
        {
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -70f, 70f);
            camTransform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        }
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;

        if (move.magnitude > 0.1f)
        {
            Vector3 newVelocity = move.normalized * moveSpeed;
            newVelocity.y = rb.linearVelocity.y;
            rb.linearVelocity = newVelocity;
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    public void OnDetected()
    {
        currentAttempts--;
        if (currentAttempts <= 0)
        {
            FindFirstObjectByType<GameManager>()?.GameOver();
            return;
        }
        rb.linearVelocity = Vector3.zero;
        if (checkpoint != null)
            transform.position = checkpoint.position;
        FindFirstObjectByType<GameManager>()?.OnAttemptLost();
    }

    public void OnWin()
    {
        FindFirstObjectByType<GameManager>()?.Victory();
    }
}

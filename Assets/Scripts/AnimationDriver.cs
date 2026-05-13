using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationDriver : MonoBehaviour
{
    [Header("Цель")]
    public Transform target;

    [Header("Настройка")]
    [Range(0.05f, 1f)]
    public float speedMultiplier = 0.6f;
    public float smoothing = 10f;

    private Animator animator;
    private NavMeshAgent navAgent;
    private Rigidbody rb;
    private Vector3 lastPosition;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (target != null)
        {
            navAgent = target.GetComponent<NavMeshAgent>();
            rb = target.GetComponent<Rigidbody>();
            lastPosition = target.position;
        }
    }

    void Update()
    {
        if (target == null) return;

        float rawSpeed = 0f;

        if (navAgent != null)
        {
            rawSpeed = navAgent.velocity.magnitude;
        }
        else if (rb != null)
        {
            rawSpeed = Vector3.Distance(target.position, lastPosition) / Time.deltaTime;
        }

        lastPosition = target.position;

        float animSpeed = Mathf.Clamp(rawSpeed * speedMultiplier, 0f, 6f);
        float current = animator.GetFloat("Speed");
        float smooth = Mathf.Lerp(current, animSpeed, Time.deltaTime * smoothing);

        animator.SetFloat("Speed", smooth);
        animator.SetBool("Grounded", true);

        if (HasParameter("MotionSpeed"))
            animator.SetFloat("MotionSpeed", rawSpeed > 0.1f ? 1f : 0f);
    }

    bool HasParameter(string paramName)
    {
        foreach (var param in animator.parameters)
            if (param.name == paramName) return true;
        return false;
    }
}
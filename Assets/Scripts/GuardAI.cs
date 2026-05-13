using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GuardAI : MonoBehaviour
{
    [Header("Патруль")]
    public Transform[] patrolPoints;
    public float waitAtPoint = 0.5f;
    public float patrolSpeed = 2.5f;

    [Header("Обнаружение")]
    public float detectionRange = 9f;
    public float detectionAngle = 60f;
    public float chaseSpeed = 5f;
    public float hearingRange = 12f;   // радиус реакции на звук (Ghost)
    public LayerMask playerLayer;
    public LayerMask obstacleLayer;

    [Header("Визуал")]
    public Renderer guardRenderer;
    public Color normalColor = Color.gray;
    public Color alertColor = new Color(1f, 0.5f, 0f);
    public Color chaseColor = Color.red;

    // Публичное — нужно SoundPulse и GhostPlayback
    [HideInInspector] public float detectionRange_public => detectionRange;

    private NavMeshAgent agent;
    private Transform player;
    private int patrolIndex;
    private bool isWaiting;

    enum State { Patrol, Suspicious, Chase }
    State state = State.Patrol;

    private Vector3 suspiciousTarget;
    private float suspiciousTimer;
    private float suspiciousTimeout = 5f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
        agent.stoppingDistance = 0.3f;
        agent.angularSpeed = 240f;
        agent.acceleration = 12f;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        if (guardRenderer == null)
            guardRenderer = GetComponent<Renderer>();

        GoToNextPoint();
    }

    void Update()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        switch (state)
        {
            case State.Patrol: DoPatrol(); break;
            case State.Suspicious: DoSuspicious(); break;
            case State.Chase: DoChase(); break;
        }

        CheckVision();
    }

    void DoPatrol()
    {
        SetColor(normalColor);
        agent.speed = patrolSpeed;

        if (isWaiting) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
            StartCoroutine(WaitAndMove());
    }

    void DoSuspicious()
    {
        SetColor(alertColor);
        agent.speed = patrolSpeed * 1.5f;

        suspiciousTimer += Time.deltaTime;

        if ((!agent.pathPending && agent.remainingDistance < 0.8f) ||
            suspiciousTimer >= suspiciousTimeout)
        {
            state = State.Patrol;
            suspiciousTimer = 0f;
            SetColor(normalColor);
            GoToNextPoint();
        }
    }

    void DoChase()
    {
        if (player == null) return;

        SetColor(chaseColor);
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) < 1.3f)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            pc.OnDetected();

            state = State.Patrol;
            SetColor(normalColor);
            GoToNextPoint();
        }
    }

    void CheckVision()
    {
        if (player == null) return;

        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float dist = Vector3.Distance(transform.position, player.position);
        float angle = Vector3.Angle(transform.forward, dirToPlayer);

        if (dist <= detectionRange && angle < detectionAngle / 2f)
        {
            Vector3 origin = transform.position + Vector3.up * 1.2f;
            Vector3 target = player.position + Vector3.up * 1f;
            Vector3 dir = (target - origin).normalized;

            if (!Physics.Raycast(origin, dir, dist, obstacleLayer))
            {
                state = State.Chase;
                return;
            }
        }

        if (state == State.Chase)
        {
            suspiciousTarget = player.position;
            suspiciousTimer = 0f;
            state = State.Suspicious;
            agent.SetDestination(suspiciousTarget);
        }
    }

    public void AlertToPosition(Vector3 position)
    {
        if (state == State.Chase) return;

        suspiciousTarget = position;
        suspiciousTimer = 0f;
        state = State.Suspicious;
        agent.SetDestination(position);
        SetColor(alertColor);
    }

    void GoToNextPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        int attempts = 0;
        while (patrolPoints[patrolIndex] == null && attempts < patrolPoints.Length)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
            attempts++;
        }
        agent.SetDestination(patrolPoints[patrolIndex].position);
    }

    IEnumerator WaitAndMove()
    {
        isWaiting = true;
        agent.isStopped = true;

        float lookTimer = 0f;
        float lookAngle = 45f;
        Quaternion startRot = transform.rotation;

        while (lookTimer < waitAtPoint)
        {
            lookTimer += Time.deltaTime;
            float t = lookTimer / waitAtPoint;
            float sway = Mathf.Sin(t * Mathf.PI * 2f) * lookAngle;
            transform.rotation = startRot * Quaternion.Euler(0, sway, 0);
            yield return null;
        }

        transform.rotation = startRot;
        agent.isStopped = false;
        isWaiting = false;
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        GoToNextPoint();
    }

    void SetColor(Color c)
    {
        if (guardRenderer != null)
            guardRenderer.material.color = c;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, hearingRange);

        Vector3 left = Quaternion.Euler(0, -detectionAngle / 2f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, detectionAngle / 2f, 0) * transform.forward;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, left * detectionRange);
        Gizmos.DrawRay(transform.position, right * detectionRange);
    }
}

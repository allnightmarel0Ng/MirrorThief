using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GhostRecorder : MonoBehaviour
{
    public float recordDuration = 4f;
    public KeyCode recordKey = KeyCode.LeftShift;
    public GhostPlayback ghostPlayback;
    public UnityEngine.UI.Image recordBar;

    private List<GhostFrame> frames = new List<GhostFrame>();
    private bool isRecording;
    private float recordTimer;
    private float captureInterval = 0.05f;
    private float nextCapture;
    private PlayerController playerController;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
        if (playerController == null)
            playerController = GetComponentInParent<PlayerController>();
    }

    void Update()
    {
        if (playerController != null && playerController.isHacking) return;

        if (Input.GetKey(recordKey) && !ghostPlayback.IsPlaying)
        {
            if (!isRecording) StartRecording();
            CaptureFrame();
            recordTimer += Time.deltaTime;
            if (recordBar != null)
                recordBar.fillAmount = recordTimer / recordDuration;
            if (recordTimer >= recordDuration)
                StopRecordingAndPlay();
        }

        if (Input.GetKeyUp(recordKey) && isRecording)
            StopRecordingAndPlay();
    }

    void StartRecording()
    {
        isRecording = true;
        recordTimer = 0f;
        frames.Clear();
    }

    void CaptureFrame()
    {
        if (Time.time < nextCapture) return;
        nextCapture = Time.time + captureInterval;
        frames.Add(new GhostFrame
        {
            position = transform.position,
            rotation = transform.rotation
        });
    }

    void StopRecordingAndPlay()
    {
        isRecording = false;
        if (recordBar != null) recordBar.fillAmount = 0f;
        if (frames.Count > 0)
            ghostPlayback.Play(new List<GhostFrame>(frames));
    }
}

[System.Serializable]
public struct GhostFrame
{
    public Vector3 position;
    public Quaternion rotation;
}

public class GhostPlayback : MonoBehaviour
{
    public GuardAI[] guards;
    public GameObject ghostModel;
    public float modelYOffset = -1f;
    public float moveSpeed = 5f;

    [HideInInspector] public bool IsPlaying;

    private Renderer ghostRenderer;
    private Animator ghostAnimator;
    private Coroutine playCoroutine;

    void Awake()
    {
        ghostRenderer = GetComponent<Renderer>();
    }

    public void Play(List<GhostFrame> frames)
    {
        if (playCoroutine != null)
            StopCoroutine(playCoroutine);
        IsPlaying = false;
        gameObject.SetActive(true);
        playCoroutine = StartCoroutine(PlayFrames(frames));
    }

    IEnumerator PlayFrames(List<GhostFrame> frames)
    {
        IsPlaying = true;

        transform.position = frames[0].position;
        transform.rotation = frames[0].rotation;

        if (ghostModel != null)
        {
            ghostModel.SetActive(true);
            ghostModel.transform.position = frames[0].position + new Vector3(0, modelYOffset, 0);
            ghostModel.transform.rotation = Quaternion.Euler(0, frames[0].rotation.eulerAngles.y, 0);
            ghostAnimator = ghostModel.GetComponent<Animator>();
            if (ghostAnimator != null)
            {
                ghostAnimator.SetFloat("Speed", 2f);
                ghostAnimator.SetBool("Grounded", true);
            }
        }

        SetAlpha(0.4f);

        int currentFrame = 0;

        while (currentFrame < frames.Count)
        {
            Vector3 targetPos = frames[currentFrame].position + new Vector3(0, modelYOffset, 0);
            Quaternion targetRot = Quaternion.Euler(0, frames[currentFrame].rotation.eulerAngles.y, 0);

            if (ghostModel != null)
            {
                ghostModel.transform.position = Vector3.MoveTowards(
                    ghostModel.transform.position, targetPos, Time.deltaTime * moveSpeed);
                ghostModel.transform.rotation = Quaternion.RotateTowards(
                    ghostModel.transform.rotation, targetRot, Time.deltaTime * 200f);
            }

            transform.position = ghostModel != null
                ? ghostModel.transform.position + new Vector3(0, -modelYOffset, 0)
                : frames[currentFrame].position;

            float distToTarget = Vector3.Distance(
                ghostModel != null ? ghostModel.transform.position : transform.position,
                targetPos);

            if (distToTarget < 0.1f)
                currentFrame++;

            if (currentFrame > frames.Count * 0.8f)
            {
                float t = (float)(currentFrame - frames.Count * 0.8f) / (frames.Count * 0.2f);
                SetAlpha(Mathf.Lerp(0.4f, 0f, t));
                if (ghostAnimator != null)
                    ghostAnimator.SetFloat("Speed", Mathf.Lerp(2f, 0f, t));
            }

            AlertGuards();
            yield return null;
        }

        if (ghostModel != null)
            ghostModel.SetActive(false);

        gameObject.SetActive(false);
        IsPlaying = false;
        playCoroutine = null;
        SetAlpha(0.4f);
    }

    void AlertGuards()
    {
        Vector3 alertPos = ghostModel != null ? ghostModel.transform.position : transform.position;
        foreach (GuardAI guard in guards)
        {
            if (guard == null) continue;
            float dist = Vector3.Distance(alertPos, guard.transform.position);
            if (dist < guard.detectionRange * 1.2f)
                guard.AlertToPosition(alertPos);
        }
    }

    void SetAlpha(float alpha)
    {
        if (ghostRenderer == null) return;
        Color c = ghostRenderer.material.color;
        c.a = alpha;
        ghostRenderer.material.color = c;
    }
}

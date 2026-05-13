using UnityEngine;
using UnityEngine.UI;

public class CameraHackTerminal : MonoBehaviour
{
    [Header("Камеры наблюдения")]
    public SecurityCamera[] cameras;

    [Header("UI")]
    public GameObject hackPanel;
    public RawImage cameraFeed;
    public Text cameraNameText;
    public Button prevButton;
    public Button nextButton;
    public Button exitButton;

    private int currentIndex = 0;
    private bool isPlayerNear = false;
    private PlayerController player;

    void Start()
    {
        if (hackPanel != null) hackPanel.SetActive(false);

        if (prevButton != null) prevButton.onClick.AddListener(() => SwitchCamera(-1));
        if (nextButton != null) nextButton.onClick.AddListener(() => SwitchCamera(1));
        if (exitButton != null) exitButton.onClick.AddListener(ExitHack);
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
            EnterHack();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        isPlayerNear = true;
        player = other.GetComponent<PlayerController>();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        isPlayerNear = false;
        ExitHack();
    }

    void EnterHack()
    {
        if (cameras.Length == 0) return;

        hackPanel.SetActive(true);
        if (player != null) player.isHacking = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);

        ShowCamera(0);
    }

    void ExitHack()
    {
        if (hackPanel != null) hackPanel.SetActive(false);
        if (player != null) player.isHacking = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void SwitchCamera(int direction)
    {
        currentIndex = (currentIndex + direction + cameras.Length) % cameras.Length;
        ShowCamera(currentIndex);
    }

    void ShowCamera(int index)
    {
        currentIndex = index;
        if (cameraFeed != null) cameraFeed.texture = cameras[index].renderTexture;
        if (cameraNameText != null) cameraNameText.text = cameras[index].cameraName;
    }
}

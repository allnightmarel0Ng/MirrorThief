using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("UI панели")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    [Header("Сердечки (попытки)")]
    public Image[] heartIcons;

    [Header("Эффект тревоги")]
    public Light alertLight;
    public Image screenFlash;

    private PlayerController player;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
        UpdateHearts();
    }

    public void OnAttemptLost()
    {
        UpdateHearts();
        StartCoroutine(AlertEffect());
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void Victory()
    {
        victoryPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    void UpdateHearts()
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            heartIcons[i].color = (i < player.currentAttempts)
                ? Color.red
                : new Color(0.3f, 0.3f, 0.3f);
        }
    }

    IEnumerator AlertEffect()
    {
        if (screenFlash != null)
        {
            screenFlash.color = new Color(1f, 0f, 0f, 0.4f);
            yield return new WaitForSeconds(0.3f);
            screenFlash.color = new Color(1f, 0f, 0f, 0f);
        }

        if (alertLight != null)
        {
            for (int i = 0; i < 4; i++)
            {
                alertLight.enabled = true;
                yield return new WaitForSeconds(0.2f);
                alertLight.enabled = false;
                yield return new WaitForSeconds(0.2f);
            }
        }
    }
}

public class WinTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            other.GetComponent<PlayerController>().OnWin();
    }
}

public class AlertLightBlink : MonoBehaviour
{

}

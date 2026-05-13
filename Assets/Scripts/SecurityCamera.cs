using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    public RenderTexture renderTexture;
    public string cameraName = "Камера 1";

    void Awake()
    {
        Camera cam = GetComponent<Camera>();
        if (cam != null && renderTexture != null)
            cam.targetTexture = renderTexture;
    }
}

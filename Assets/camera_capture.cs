using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraCapturer : MonoBehaviour
{
    [Header("Capture Settings")]
    public int resWidth = 640;
    public int resHeight = 480;

    [HideInInspector]
    public RenderTexture renderTexture;
    private Camera _camera;

    void Awake()
    {
        _camera = GetComponent<Camera>();

        // Create RenderTexture once
        renderTexture = new RenderTexture(resWidth, resHeight, 24);
        _camera.targetTexture = renderTexture;
        _camera.aspect = (float)resWidth / resHeight;
    }

    /// <summary>
    /// Captures a JPEG image from the camera's current view.
    /// </summary>
    /// <returns>Byte array containing JPEG data</returns>
    public byte[] CaptureJpeg()
    {
        Texture2D screenshot = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);

        RenderTexture currentRT = RenderTexture.active;
        RenderTexture.active = renderTexture;

        _camera.Render();
        screenshot.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        screenshot.Apply();




        RenderTexture.active = currentRT;

        byte[] bytes = screenshot.EncodeToJPG();
        Destroy(screenshot);

        return bytes;
    }
}


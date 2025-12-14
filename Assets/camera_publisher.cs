using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Sensor;

[RequireComponent(typeof(CameraCapturer))]
public class CameraPublisher : MonoBehaviour
{
    [Header("ROS Settings")]
    public string topicName = "camera/image/compressed";
    public float publishFrequency = 5f; // Hz

    private ROSConnection ros;
    private CameraCapturer capturer;
    private float timeElapsed;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<CompressedImageMsg>(topicName);

        capturer = GetComponent<CameraCapturer>();
        if (capturer == null)
        {
            Debug.LogError("CameraCapturer component missing!");
        }

        timeElapsed = 0f;
    }

    void Update()
    {
        timeElapsed += Time.deltaTime;
        if (timeElapsed >= 1f / publishFrequency)
        {
            PublishCameraImage();
            timeElapsed = 0f;
        }
    }

    private void PublishCameraImage()
    {
        if (capturer == null) return;

        byte[] imageBytes = capturer.CaptureJpeg();
        if (imageBytes == null || imageBytes.Length == 0) return;

        // Create ROS message
        CompressedImageMsg msg = new CompressedImageMsg
        {
            header = new RosMessageTypes.Std.HeaderMsg
            {
                frame_id = capturer.name
            },
            format = "jpeg",
            data = imageBytes
        };

        ros.Publish(topicName, msg);
    }
}


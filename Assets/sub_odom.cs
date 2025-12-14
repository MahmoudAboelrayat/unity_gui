using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Nav; // For OdometryMsg
using RosMessageTypes.Geometry; // For PointMsg and QuaternionMsg

public class OdomFollower : MonoBehaviour
{
    public string topic = "/bluerov1/odom";  // The odometry topic to subscribe to
    private ROSConnection ros;

    // The target transform this object will follow
    public Transform targetRobot;

    // Latest received odometry data
    private Vector3 latestPosition;
    private Quaternion latestRotation;
    private bool hasNewData = false;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.Subscribe<OdometryMsg>(topic, OdomCallback);
    }

    void OdomCallback(OdometryMsg msg)
    {
        // Extract position from ROS message (ROS → Unity coordinate conversion)
        double x = msg.pose.pose.position.x;
        double y = msg.pose.pose.position.y;
        double z = msg.pose.pose.position.z;

        // Convert ROS coordinates (X-forward, Y-left, Z-up) to Unity (X-right, Y-up, Z-forward)
        latestPosition = new Vector3((float)(-y), (float)z, (float)x);

        // Extract orientation quaternion
        QuaternionMsg q = msg.pose.pose.orientation;
        Quaternion rosQ = new Quaternion((float)q.x, (float)q.y, (float)q.z, (float)q.w);

        // Convert ROS quaternion to Unity
        latestRotation = new Quaternion(-rosQ.y, rosQ.z, -rosQ.x, rosQ.w);

        hasNewData = true;
    }

    void Update()
    {
        if (hasNewData && targetRobot != null)
        {
            // Instantly move the target robot to the new position and orientation
            targetRobot.position = latestPosition;
            targetRobot.rotation = latestRotation;
            hasNewData = false;
        }
    }
}


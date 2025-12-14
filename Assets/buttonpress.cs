using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using TwistMsg = RosMessageTypes.Geometry.TwistMsg;
using Vector3Msg = RosMessageTypes.Geometry.Vector3Msg;

public class MoveAndStopPublisher : MonoBehaviour
{
    public string topicName = "cmd_vel";
    public float moveSpeed = 0.5f;
    private ROSConnection ros;

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<TwistMsg>(topicName);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            PublishTwist(moveSpeed);
        }
        else if (Input.GetKeyUp(KeyCode.W))
        {
            PublishTwist(0);
        }
    }

    private void PublishTwist(float linearX)
    {
        TwistMsg twist = new TwistMsg
        {
            linear = new Vector3Msg(linearX, 0, 0),
            angular = new Vector3Msg(0, 0, 0)
        };

        ros.Publish(topicName, twist);
    }
}
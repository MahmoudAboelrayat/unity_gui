using UnityEngine;
using Unity.Robotics.ROSTCPConnector;

public class BlueRovCmdVeloRosSub : MonoBehaviour
{
    public string topic = "bluerov1/cmd_vel";
    public BlueRovVeloControl blueRovVeloControl;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.blueRovVeloControl = GetComponent<BlueRovVeloControl>();
        ROSConnection.GetOrCreateInstance().Subscribe<RosMessageTypes.Geometry.TwistMsg>(topic, VelocityChange);
    }

    void VelocityChange(RosMessageTypes.Geometry.TwistMsg velocityMessage)
    {
        //Debug.Log("" + velocityMessage);
        Debug.Log($"Received cmd_vel -> linear: ({velocityMessage.linear.x}, {velocityMessage.linear.y}, {velocityMessage.linear.z}), angular z: {velocityMessage.angular.z}");

        this.blueRovVeloControl.moveVelocity(velocityMessage);
    }
}

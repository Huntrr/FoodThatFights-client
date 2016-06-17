using UnityEngine;


public class GrabJointMaker
{
	public static void Configure (ConfigurableJoint cj, Rigidbody rb) 
	{

		cj.connectedBody = rb;
		cj.enableCollision = false;
		cj.breakForce = 0;
		cj.breakTorque = 0;
		cj.autoConfigureConnectedAnchor = true;

		cj.xMotion = ConfigurableJointMotion.Locked;
		cj.yMotion = ConfigurableJointMotion.Locked;
		cj.zMotion = ConfigurableJointMotion.Locked;

		cj.angularXMotion = ConfigurableJointMotion.Free;
		cj.angularYMotion = ConfigurableJointMotion.Free;
		cj.angularZMotion = ConfigurableJointMotion.Free;
	}
}


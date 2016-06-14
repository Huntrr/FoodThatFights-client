using UnityEngine;
using System.Collections.Generic;

public class Grabber : MonoBehaviour
{
	private HashSet<Rigidbody> grabees = new HashSet<Rigidbody>();
	private float ungrabbedAlpha = 0.4f;
	private float grabbedAlpha = 1.0f;

	private bool gripped = false;
	private bool wasGripped = false;

	void OnTriggerEnter(Collider c) {
		Rigidbody rb = c.attachedRigidbody;

		if(rb != null) {
			grabees.Add (rb);
		}
	}

	void OnTriggerExit(Collider c) {
		Rigidbody rb = c.attachedRigidbody;

		if(rb != null) {
			grabees.Remove (rb);
		}
	}

	void OnTriggerStay(Collider c) {
		
	}

	public void Grip() {
		if (!gripped) {
			gripped = true;

			Color c = GetComponent<Renderer> ().material.color;
			c.a = grabbedAlpha;
			GetComponent<Renderer> ().material.color = c;

			Joint[] joints = gameObject.GetComponents<Joint> ();
			foreach (Rigidbody rb in grabees) {
				bool hasJoint = false;
				for (int i = 0; i < joints.Length; i++) {
					if (joints [i].connectedBody.Equals (rb)) {
						hasJoint = true;
					}
				}

				if(!hasJoint) {
					ConfigurableJoint cj = gameObject.AddComponent<ConfigurableJoint> ();
					cj.connectedBody = rb;
					cj.anchor = new Vector3 (0, 0, 0);
					cj.xMotion = ConfigurableJointMotion.Locked;
					cj.yMotion = ConfigurableJointMotion.Locked;
					cj.zMotion = ConfigurableJointMotion.Locked;
					cj.projectionMode = JointProjectionMode.PositionAndRotation;
					cj.projectionDistance = 0f;
					//GrabJointMaker.Configure (cj, rb);
				}

			}
		}
	}

	void Update() {
		if (gripped) {
			wasGripped = true;
		}

		if (!gripped && wasGripped) {
			ConfigurableJoint[] joints = gameObject.GetComponents<ConfigurableJoint> ();
			if (joints == null || joints.Length < 1) {
				// nothing

			} else {
				for (int i = 0; i < joints.Length; i++) {
					if (joints [i].angularXMotion != ConfigurableJointMotion.Locked) {
						GameObject.Destroy (joints [i]);
					}
				}
			}
				
			Color c = GetComponent<Renderer> ().material.color;
			if (c.a != ungrabbedAlpha) {
				c.a = ungrabbedAlpha;
				GetComponent<Renderer> ().material.color = c;
			}

			wasGripped = false;
		}


		gripped = false;
	}
}


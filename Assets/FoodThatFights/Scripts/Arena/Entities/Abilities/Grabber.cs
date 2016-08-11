using UnityEngine;
using System.Collections.Generic;

public class Grabber : MonoBehaviour
{
	private HashSet<Rigidbody> grabees = new HashSet<Rigidbody>();
	private HashSet<Joint> grabbed = new HashSet<Joint>();
	private float ungrabbedAlpha = 0.4f;
	private float grabbedAlpha = 1.0f;

	private bool gripped = false;
	private bool wasGripped = false;

	private float releaseTimer = 0;
	private float RELEASE_TIME = 0.25f;
	private HashSet<Rigidbody> thingsThatIAmGrabbing = new HashSet<Rigidbody>();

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
		Grip (true);
	}


	public void Grip(bool hinged, float limit = 0) {
		if (!gripped) {
			gripped = true;

			Color c = GetComponent<Renderer> ().material.color;
			c.a = grabbedAlpha;
			GetComponent<Renderer> ().material.color = c;

			Joint[] joints = gameObject.GetComponents<Joint> ();
			foreach (Rigidbody rb in grabees) {
				if(rb != null) {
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
						if (!rb.tag.Equals ("Stage") || !hinged) {
							cj.angularXMotion = ConfigurableJointMotion.Locked;
							cj.angularYMotion = ConfigurableJointMotion.Locked;
							cj.angularZMotion = ConfigurableJointMotion.Locked;
						} else if (limit > 0) {
							cj.angularXMotion = ConfigurableJointMotion.Limited;
							cj.angularYMotion = ConfigurableJointMotion.Limited;
							cj.angularZMotion = ConfigurableJointMotion.Limited;

							SoftJointLimit lim = new SoftJointLimit ();
							lim.bounciness = 0.1f;
							lim.limit = limit;
							lim.contactDistance = 5;

							SoftJointLimit low = new SoftJointLimit ();
							low.bounciness = 0.1f;
							low.limit = -limit;
							low.contactDistance = 5;

							cj.lowAngularXLimit = low;
							cj.highAngularXLimit = lim;
							cj.angularZLimit = lim;
							cj.angularYLimit = lim;
						}
						cj.projectionMode = JointProjectionMode.PositionAndRotation;
						cj.projectionDistance = 0f;
						grabbed.Add (cj);
						thingsThatIAmGrabbing.Add(rb);
						//GrabJointMaker.Configure (cj, rb);
					}
				}

			}
		}
	}

	void FixedUpdate() {
		if (gripped) {
			wasGripped = true;
		}

		if (!gripped && wasGripped) {
			ConfigurableJoint[] joints = gameObject.GetComponents<ConfigurableJoint> ();
			if (joints == null || joints.Length < 1) {
				// nothing

			} else {
				for (int i = 0; i < joints.Length; i++) {
					if (grabbed.Contains(joints[i])) {
						grabbed.Remove (joints [i]);
						//joints [i].connectedBody.gameObject.AddComponent<VelocityFixer> ();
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

			releaseTimer = RELEASE_TIME;
		}

		if(releaseTimer > 0) {
			releaseTimer -= Time.deltaTime;
		}

		if(!gripped && releaseTimer <= 0 && thingsThatIAmGrabbing.Count > 0) {
			thingsThatIAmGrabbing = new HashSet<Rigidbody>();
		}

		gripped = false;
	}

	public bool IsGrabbing(Rigidbody r) {
		if(r == null) {
			return false;
		}

		return thingsThatIAmGrabbing.Contains(r);
	}
}


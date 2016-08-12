using UnityEngine;
using System.Collections;

public class SetParentDistToGround : MonoBehaviour {

	// Use this for initialization
	void Start () {
		PlayerController parent = this.GetComponentInParent<PlayerController>();
		parent.SetDistToGround(GetComponent<Collider> ().bounds.extents.y);
	}
}

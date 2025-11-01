using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeetColliderScript : MonoBehaviour {

	#region Private Varialbes
	public bool can_jump;
	#endregion


	// Returns whether the obj is a floor, platform, or wall
	bool isFloor(GameObject obj) {
		return obj.layer == LayerMask.NameToLayer ("Floor");
	}

    // use coll.gameObject if you need a reference coll's GameObject
	void OnCollisionEnter2D(Collision2D coll) {
		//TASK 2
		can_jump = true;
        GetComponentInParent<PlayerControllerTask2>().feetContact = can_jump;
    }

	void OnCollisionExit2D(Collision2D coll) {
		can_jump = false;
        GetComponentInParent<PlayerControllerTask2>().feetContact = can_jump;
    }

	//IF YOU NEED TO SET A PUBLIC VARIABLE IN A PARENT (hint hint)
	


}

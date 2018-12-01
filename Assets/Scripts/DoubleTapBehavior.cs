using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleTapBehavior : BaseSwipeBehavior {

    float timer;
    bool tappedOnce;

    float timeToTap = 0.5f;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        if (Input.GetMouseButtonDown(0) && conversationManager.isInConversation) {         
            if (tappedOnce) {
                conversationSource.SkipSound();
                resetTap();
            } else {
                timer = Time.time;
                tappedOnce = true;
            }
        }

        if (Time.time - timer > timeToTap) {
            resetTap();
        }
    }

    void resetTap() {
        tappedOnce = false;
        timer = float.PositiveInfinity;
    }
}

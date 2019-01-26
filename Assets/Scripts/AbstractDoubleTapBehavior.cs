using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractDoubleTapBehavior : BaseSwipeBehavior {

    float timer;
    bool tappedOnce;

    float timeToTap = 0.25f;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        if (Input.GetMouseButtonDown(0) && !conversationManager.isInConversation) {
            Debug.Log("Tapped Once");
            if (tappedOnce) {
                execute();
                Debug.Log("Tapped Twice");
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

    public abstract void execute();
}

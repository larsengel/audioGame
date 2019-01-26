using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;

public abstract class AbstractHoldBehavior : BaseSwipeBehavior {

    float timer;
    bool holding = false;
    float holdDurMin = 1f;
    float holdDurMax = 1.5f;

    private float minDistanceForScroll = 5f;



    // Use this for initialization
    void Start () {
    }
	
	// Update is called once per frame
	void Update () {
        if (Input.GetMouseButtonDown(0) && !conversationManager.isInConversation) {
            fingerUpPosition = Input.mousePosition;
            fingerDownPosition = Input.mousePosition;
            timer = Time.time;
            holding = true;
        }

        if (Input.GetMouseButton(0) && !conversationManager.isInConversation) {
            fingerDownPosition = Input.mousePosition;
        }

        if (
            holding && 
            Time.time - timer > holdDurMin &&
            Time.time - timer < holdDurMax &&
            !ScrollDistanceCheckMet() &&
            !conversationManager.isInConversation) {
            execute();
            timer = float.PositiveInfinity;
            holding = false;
        }

        if (Input.GetMouseButtonUp(0)) {
            timer = float.PositiveInfinity;
            holding = false;
        }
    }

    public abstract void execute();
}

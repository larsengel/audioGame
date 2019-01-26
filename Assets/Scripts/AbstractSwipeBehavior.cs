using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public abstract class AbstractSwipeBehavior : BaseSwipeBehavior {
    
    public bool holding = false; // to check if touch movement was started in this object or maybe in the previous one

    // Update is called once per frame
    void Update() {
            GameObject.Find("__Debug_Coordinates").GetComponent<TextMesh>().text = 
                "Up: " + fingerUpPosition.x + ", " + fingerUpPosition.y + ", Down: " + fingerDownPosition.x + ", " + fingerDownPosition.y;

            if (Input.GetMouseButtonDown(0) && allowedDuringConversation() == conversationManager.isInConversation) {
                fingerUpPosition = Input.mousePosition;
                fingerDownPosition = Input.mousePosition;
                holding = true;
            }

            if (Input.GetMouseButton(0) && holding && allowedDuringConversation() == conversationManager.isInConversation) {
                fingerDownPosition = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0) && allowedDuringConversation() == conversationManager.isInConversation) {
                holding = false;
            }

            DetectScroll();
    }

    void DetectScroll() {
        SwipeDirection direction;
        if (ScrollDistanceCheckMet() && allowedDuringConversation() == conversationManager.isInConversation) {
            if (IsVerticalSwipe()) {
                direction = fingerDownPosition.y - fingerUpPosition.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;
            } else {
                direction = fingerDownPosition.x - fingerUpPosition.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
            }
            SendScroll(direction);
            fingerUpPosition = fingerDownPosition;
        }
    }

    public abstract void SendScroll(SwipeDirection direction);

    protected abstract bool allowedDuringConversation();

}
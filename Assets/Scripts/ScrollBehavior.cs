using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ScrollBehavior : BaseSwipeBehavior {
    
    public int itemNumber = 0;

    public bool holding = false; // to check if touch movement was started in this object or maybe in the previous one

    // Update is called once per frame
    void Update() {
            GameObject.Find("__Debug_Coordinates").GetComponent<TextMesh>().text = 
                "Up: " + fingerUpPosition.x + ", " + fingerUpPosition.y + ", Down: " + fingerDownPosition.x + ", " + fingerDownPosition.y;

            if (Input.GetMouseButtonDown(0) && !conversationManager.isInConversation) {
                fingerUpPosition = Input.mousePosition;
                fingerDownPosition = Input.mousePosition;
                holding = true;
            }

            if (Input.GetMouseButton(0) && holding && !conversationManager.isInConversation) {
                fingerDownPosition = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0) && !conversationManager.isInConversation) {
                holding = false;
            }

            DetectScroll();
    }

    void DetectScroll() {
        SwipeDirection direction;
        if (ScrollDistanceCheckMet() && !conversationManager.isInConversation) {
            if (IsVerticalSwipe()) {
                direction = fingerDownPosition.y - fingerUpPosition.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;
            } else {
                direction = fingerDownPosition.x - fingerUpPosition.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
            }
            SendScroll(direction);
            fingerUpPosition = fingerDownPosition;
        }
    }

    void SendScroll(SwipeDirection direction) {
        OptionProperties optionProperties = objectManager.currentObject.GetComponent<OptionProperties>();
        if (optionProperties.children.Length > 0) {
            if (direction == SwipeDirection.Up && itemNumber >= 0) {
                itemNumber--;
                if (itemNumber < 0) {
                    itemNumber = optionProperties.children.Length - 1;
                }
                //Handheld.Vibrate();
                AudioClip sound = optionProperties.children[itemNumber].GetComponent<OptionProperties>().readOption;
                GameObject.Find("SoundReadOption").GetComponent<SoundOptionBehavior>().PlaySound(sound);
            } else if (direction == SwipeDirection.Down && itemNumber < optionProperties.children.Length) {
                itemNumber++;
                if (itemNumber == optionProperties.children.Length) {
                    itemNumber = 0;
                }
                //Handheld.Vibrate();
                AudioClip sound = optionProperties.children[itemNumber].GetComponent<OptionProperties>().readOption;
                GameObject.Find("SoundReadOption").GetComponent<SoundOptionBehavior>().PlaySound(sound);
            }

            if (!optionProperties.children[itemNumber].GetComponent<OptionProperties>().isActive) {
                SendScroll(direction);
                return;
            }

            GameObject.Find("__Debug_Object").GetComponent<TextMesh>().text = optionProperties.children[itemNumber].GetComponent<OptionProperties>().objectName;
        }


        if (direction == SwipeDirection.Left && optionProperties.parent && optionProperties.canLeaveRoom) {
            GameObject.Find("__Debug_Object").GetComponent<TextMesh>().text = "";
            objectManager.switchObject(optionProperties.parent, true);
           
            //Handheld.Vibrate();
        }
    }
}
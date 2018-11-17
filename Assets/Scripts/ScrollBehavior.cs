using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ScrollBehavior : BaseSwipeBehavior {

    public bool isActive = false;
    public int itemNumber = 0;

    public bool holding = false; // to check if touch movement was started in this object or maybe in the previous one

    // Update is called once per frame
    void Update() {
        if (isActive) {
            GameObject.Find("__Debug").GetComponent<TextMesh>().text = 
                "Up: " + fingerUpPosition.x + ", " + fingerUpPosition.y + ", Down: " + fingerDownPosition.x + ", " + fingerDownPosition.y;

            if (Input.GetMouseButtonDown(0)) {
                fingerUpPosition = Input.mousePosition;
                fingerDownPosition = Input.mousePosition;
                holding = true;
            }

            if (Input.GetMouseButton(0) && holding) {
                fingerDownPosition = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0)) {
                holding = false;
            }

            DetectScroll();
        }
    }

    void DetectScroll() {
        SwipeDirection direction;
        if (ScrollDistanceCheckMet()) {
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
        OptionProperties optionProperties = GetComponent<OptionProperties>();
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

            GetComponent<TextMesh>().text = "Scroll item: " + optionProperties.children[itemNumber].GetComponent<OptionProperties>().objectName;
        }


        if (direction == SwipeDirection.Left && optionProperties.parent) {
            GetComponent<TextMesh>().text = "";
            GameObject.Find("__Main").GetComponent<ObjectManager>().switchObject(optionProperties.parent, true);
           
            //Handheld.Vibrate();
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ScrollBehavior : MonoBehaviour {

    public GameObject parent;
    public GameObject[] elements;
    public bool isActive = false;

    public Vector2 fingerDownPosition;
    public Vector2 fingerUpPosition;
    public int itemNumber = 0;

    private float minDistanceForScroll = 300f;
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
        if (elements.Length > 0) {
            if (direction == SwipeDirection.Up && itemNumber >= 0) {
                itemNumber--;
                if (itemNumber < 0) {
                    itemNumber = elements.Length - 1;
                }
                //Handheld.Vibrate();
                AudioClip sound = elements[itemNumber].GetComponent<OptionProperties>().readOption;
                GameObject.Find("SoundReadOption").GetComponent<SoundOptionBehavior>().PlaySound(sound);
            } else if (direction == SwipeDirection.Down && itemNumber < elements.Length) {
                itemNumber++;
                if (itemNumber == elements.Length) {
                    itemNumber = 0;
                }
                //Handheld.Vibrate();
                AudioClip sound = elements[itemNumber].GetComponent<OptionProperties>().readOption;
                GameObject.Find("SoundReadOption").GetComponent<SoundOptionBehavior>().PlaySound(sound);
            }

            GetComponent<TextMesh>().text = "Scroll item: " + elements[itemNumber].GetComponent<OptionProperties>().objectName;
        }


        if (direction == SwipeDirection.Left && parent) {
            GetComponent<TextMesh>().text = "";
            GameObject.Find("__Main").GetComponent<ObjectManager>().switchObject(parent, true);
           
            //Handheld.Vibrate();
        }
    }

    bool IsVerticalSwipe() {
        return VerticalMoveDistance() > HorizontalMoveDistance();
    }

    bool ScrollDistanceCheckMet() {
        return VerticalMoveDistance() > minDistanceForScroll || HorizontalMoveDistance() > minDistanceForScroll;
    }

    float VerticalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.y - fingerUpPosition.y);
    }

    float HorizontalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.x - fingerUpPosition.x);
    }
}
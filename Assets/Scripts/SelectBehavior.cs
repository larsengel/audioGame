using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectBehavior : MonoBehaviour {

    float timer;
    bool holding = false;
    float holdDur = 2f;

    private Vector2 fingerDownPosition;
    private Vector2 fingerUpPosition;
    private float minDistanceForScroll = 50f;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {

        if (Input.GetMouseButtonDown(0)) {
            fingerUpPosition = Input.mousePosition;
            fingerDownPosition = Input.mousePosition;
            timer = Time.time;
            holding = true;
        }

        if (Input.GetMouseButton(0)) {
            fingerDownPosition = Input.mousePosition;
        }

        if (holding && Time.time - timer > holdDur && !ScrollDistanceCheckMet()) {
            GameObject oldObject = GetComponent<ObjectManager>().currentObject;
            ScrollBehavior scrollBehavior = oldObject.GetComponent<ScrollBehavior>();
            GameObject selectedObject = scrollBehavior.elements[scrollBehavior.itemNumber];
            GameObject.Find("__Main").GetComponent<ObjectManager>().switchObject(selectedObject, false);
            timer = float.PositiveInfinity;
            holding = false;
        }

        if (Input.GetMouseButtonUp(0)) {
            timer = float.PositiveInfinity;
            holding = false;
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

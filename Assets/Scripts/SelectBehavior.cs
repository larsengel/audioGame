using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectBehavior : BaseSwipeBehavior {

    float timer;
    bool holding = false;
    float holdDur = 1f;

    private float minDistanceForScroll = 5f;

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
            GameObject[] children = oldObject.GetComponent<OptionProperties>().children;
            ScrollBehavior scrollBehavior = oldObject.GetComponent<ScrollBehavior>();
            GameObject selectedObject = children[scrollBehavior.itemNumber];
            GameObject.Find("__Main").GetComponent<ObjectManager>().switchObject(selectedObject, false);
            timer = float.PositiveInfinity;
            holding = false;
        }

        if (Input.GetMouseButtonUp(0)) {
            timer = float.PositiveInfinity;
            holding = false;
        }
    }
}

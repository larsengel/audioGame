using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectBehavior : BaseSwipeBehavior {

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

        if (Input.GetMouseButtonDown(0)) {
            fingerUpPosition = Input.mousePosition;
            fingerDownPosition = Input.mousePosition;
            timer = Time.time;
            holding = true;
        }

        if (Input.GetMouseButton(0)) {
            fingerDownPosition = Input.mousePosition;
        }

        if (
            holding && 
            Time.time - timer > holdDurMin &&
            Time.time - timer < holdDurMax &&
            !ScrollDistanceCheckMet()) {
            GameObject oldObject = GetComponent<ObjectManager>().currentObject;
            GameObject[] children = oldObject.GetComponent<OptionProperties>().children;
            ScrollBehavior scrollBehavior = GetComponent<ScrollBehavior>();
            GameObject selectedObject = children[scrollBehavior.itemNumber];
            OptionProperties optionProterties = selectedObject.GetComponent<OptionProperties>();
            if (optionProterties.type == OptionTypesEnum.Room) {
                GameObject.Find("__Main").GetComponent<ObjectManager>().switchObject(selectedObject, false);
            } else if (optionProterties.type == OptionTypesEnum.SwitchRoom) {
                GameObject.Find("__Main").GetComponent<ObjectManager>().switchObject(optionProterties.newRoom, false);
            }

            foreach (var option in optionProterties.optionsToActivate) {
                option.GetComponent<OptionProperties>().isActive = true;
            }
            foreach (var option in optionProterties.optionsToDeactivate) {
                option.GetComponent<OptionProperties>().isActive = false;
            }
            timer = float.PositiveInfinity;
            holding = false;
        }

        if (Input.GetMouseButtonUp(0)) {
            timer = float.PositiveInfinity;
            holding = false;
        }
    }
}

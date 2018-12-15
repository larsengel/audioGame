using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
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
            GameObject oldObject = objectManager.currentObject;
            GameObject[] children = oldObject.GetComponent<OptionProperties>().children;
            ScrollBehavior scrollBehavior = GetComponent<ScrollBehavior>();
            GameObject selectedObject = children[scrollBehavior.itemNumber];
            OptionProperties optionProterties = selectedObject.GetComponent<OptionProperties>();

            // 1. Switch room
            if (optionProterties.type == OptionTypesEnum.Room) {
                objectManager.switchObject(selectedObject, false);
            } else if (optionProterties.type == OptionTypesEnum.SwitchRoom) {
                objectManager.switchObject(optionProterties.newRoom, false);
            }
            
            // 2. Play Conversation and wait for it to finish (do rest in callback)
            playConversation(selectedObject, (int i) => {
                conversationManager.isInConversation = false;
                // 3. Do action or switch room
                foreach (var option in optionProterties.optionsToActivate) {
                    option.GetComponent<OptionProperties>().isActive = true;
                    if (option.GetComponent<OptionProperties>().type == OptionTypesEnum.Conditional) {
                        foreach (var conditionalChild in option.GetComponent<OptionProperties>().conditionalChilds) {
                            conditionalChild.child.GetComponent<OptionProperties>().isActive = true;
                        }
                    }
                }

                foreach (var option in optionProterties.optionsToDeactivate) {
                    option.GetComponent<OptionProperties>().isActive = false;
                    if (option.GetComponent<OptionProperties>().type == OptionTypesEnum.Conditional) {
                        foreach (var conditionalChild in option.GetComponent<OptionProperties>().conditionalChilds) {
                            conditionalChild.child.GetComponent<OptionProperties>().isActive = false;
                        }
                    }
                }
                foreach(var item in optionProterties.variablesToSet) {
                    objectManager.variables.Add(item);
                }

                int activeChilds = 0;
                foreach(var child in objectManager.currentObject.GetComponent<OptionProperties>().children) {
                    activeChilds += child.GetComponent<OptionProperties>().isActive ? 1 : 0;
                }

                if (activeChilds == 0) {
                    GameObject parent = objectManager.currentObject.GetComponent<OptionProperties>().parent;
                    objectManager.switchObject(parent, false);
                }

            });
            // 3. Reset variables for checking of hold
            timer = float.PositiveInfinity;
            holding = false;
        }

        if (Input.GetMouseButtonUp(0)) {
            timer = float.PositiveInfinity;
            holding = false;
        }
    }

    void playConversation(GameObject selectedObject, System.Action<int> callBack) {
        AudioClips[] audioClips;
        if (selectedObject.GetComponent<OptionProperties>().conversationObject)
        {
            ConversationProperties properties = selectedObject.GetComponent<OptionProperties>().conversationObject
                .GetComponent<ConversationProperties>();
            if (objectManager.roomsVisited.Contains(selectedObject.name) && properties.clipsSecondVisit != null)
            {
                audioClips = properties.clipsSecondVisit;
            }
            else
            {
                audioClips = properties.audioClips;
            }
        } else if (selectedObject.GetComponent<OptionProperties>().singleConversation)
        {
            AudioClips clip = new AudioClips();
            clip.clip = selectedObject.GetComponent<OptionProperties>().singleConversation;
            audioClips = new AudioClips[]{clip};

        }
        else
        {
            audioClips = new AudioClips[0];

        }
        conversationManager.isInConversation = true;
        StartCoroutine(conversationSource.PlayAudioSequentially(audioClips, callBack));
        if (!objectManager.roomsVisited.Contains(selectedObject.name))
        {
            objectManager.roomsVisited.Add(selectedObject.name);
        }
    }
}

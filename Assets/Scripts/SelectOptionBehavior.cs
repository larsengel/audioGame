using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.NiceVibrations;
using UnityEngine;

public class SelectOptionBehavior : AbstractDoubleTapBehavior {
    protected override void Execute() {
        GameObject oldObject = objectManager.currentObject;
        GameObject[] children = oldObject.GetComponent<OptionProperties>().children;
        ScrollBehavior scrollBehavior = GetComponent<ScrollBehavior>();
        GameObject selectedObject = children[scrollBehavior.itemNumber];
        OptionProperties optionProterties = selectedObject.GetComponent<OptionProperties>();

        Debug.Log(objectManager.currentObject.GetComponent<OptionProperties>().children.Length);
        Debug.Log(objectManager.currentObject.GetComponent<OptionProperties>().objectName);
        
        MMVibrationManager.Haptic (HapticTypes.MediumImpact);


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
            foreach (var item in optionProterties.variablesToSet) {
                objectManager.variables.Add(item);
            }

            int activeChilds = 0;
            foreach (var child in objectManager.currentObject.GetComponent<OptionProperties>().children) {
                activeChilds += child.GetComponent<OptionProperties>().isActive ? 1 : 0;
            }

            if (activeChilds == 0) {
                GameObject parent = objectManager.currentObject.GetComponent<OptionProperties>().parent;
                objectManager.switchObject(parent, false);
            }

            for (int j = 0; j < objectManager.currentObject.GetComponent<OptionProperties>().children.Length; j++) {
                Debug.Log("Child " + j);
                OptionProperties childOptionProperties = objectManager.currentObject.GetComponent<OptionProperties>().children[j].GetComponent<OptionProperties>();

                if (childOptionProperties.isConditional) {
                    objectManager.currentObject.GetComponent<OptionProperties>().children[j] = childOptionProperties.parent;
                }
                if (objectManager.currentObject.GetComponent<OptionProperties>().children[j].GetComponent<OptionProperties>().type == OptionTypesEnum.Conditional
                    && objectManager.currentObject.GetComponent<OptionProperties>().children[j].GetComponent<OptionProperties>().isActive) {
                    foreach (var conditionalChild in objectManager.currentObject.GetComponent<OptionProperties>().children[j].GetComponent<OptionProperties>().conditionalChilds) {
                        bool valid = true;
                        foreach (var necessaryVariable in conditionalChild.necessaryVariables) {
                            if (!objectManager.variables.Contains(necessaryVariable)) {
                                valid = false;
                            }
                        }
                        if (valid) {
                            objectManager.currentObject.GetComponent<OptionProperties>().children[j] = conditionalChild.child;
                        }
                    }
                }
            }

        });
    }

    void playConversation(GameObject selectedObject, System.Action<int> callBack) {
        AudioClips[] audioClips = null;
        if (selectedObject.GetComponent<OptionProperties>().conversationObject) {
            ConversationProperties properties = selectedObject.GetComponent<OptionProperties>().conversationObject
                .GetComponent<ConversationProperties>();

            if (properties.conditionalConversations.Length > 0)
            {
                foreach (var conditionalConversation in properties.conditionalConversations)
                {
                    bool valid = true;
                    foreach (var necessaryVariable in conditionalConversation.necessaryVariables) {
                        if (!objectManager.variables.Contains(necessaryVariable)) {
                            valid = false;
                        }
                    }
                    if (valid)
                    {
                        audioClips = conditionalConversation.clips;
                        break;
                    }
                }

                if (audioClips == null)
                {
                    audioClips = new AudioClips[0];
                }
            } else if (objectManager.roomsVisited.Contains(selectedObject.name) && properties.clipsSecondVisit != null) {
                audioClips = properties.clipsSecondVisit;
            } else {
                audioClips = properties.audioClips;
            }
        } else if (selectedObject.GetComponent<OptionProperties>().singleConversation) {
            AudioClips clip = new AudioClips();
            if (objectManager.roomsVisited.Contains(selectedObject.name)
                && selectedObject.GetComponent<OptionProperties>().singleConversationSecondVisit != null)
            {
                clip.clip = selectedObject.GetComponent<OptionProperties>().singleConversationSecondVisit;
            }
            else
            {
                clip.clip = selectedObject.GetComponent<OptionProperties>().singleConversation;
            }
            audioClips = new[] { clip };

        } else {
            audioClips = new AudioClips[0];
        }
        conversationManager.isInConversation = true;
        StartCoroutine(conversationSource.PlayAudioSequentially(audioClips, callBack));
        if (!objectManager.roomsVisited.Contains(selectedObject.name)) {
            objectManager.roomsVisited.Add(selectedObject.name);
        }
    }

}

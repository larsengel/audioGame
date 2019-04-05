using System.Linq;
using MoreMountains.NiceVibrations;
using UnityEngine;

public class SelectOptionBehavior : AbstractDoubleTapBehavior {
    protected override void Execute() {
        var oldObject = objectManager.currentObject;
        var children = oldObject.GetComponent<OptionProperties>().children;
        var scrollBehavior = GetComponent<ScrollBehavior>();
        var selectedObject = children[scrollBehavior.itemNumber];
        var optionProperties = selectedObject.GetComponent<OptionProperties>();
        
        MMVibrationManager.Haptic (HapticTypes.HeavyImpact);

        // 1. Switch room
        switch (optionProperties.type)
        {
            case OptionTypesEnum.Room:
                objectManager.switchObject(selectedObject, false);
                break;
            case OptionTypesEnum.SwitchRoom:
                objectManager.switchObject(optionProperties.newRoom, false);
                break;
        }

        // 2. Play Conversation and wait for it to finish (do rest in callback)
        playConversation(selectedObject, (int i) => {
            conversationManager.isInConversation = false;
            
            // 3. Do action or switch room
            objectManager.activateOrDeactivateOptions(optionProperties);
            objectManager.setVariables(optionProperties);
            objectManager.checkConditions();
            var activeChildren = objectManager.currentObject.GetComponent<OptionProperties>().children.Sum(child => child.GetComponent<OptionProperties>().isActive ? 1 : 0);

            if (activeChildren != 0) return;
            var parent = objectManager.currentObject.GetComponent<OptionProperties>().parent;
            objectManager.switchObject(parent, false);
        });
    }

    void playConversation(GameObject selectedObject, System.Action<int> callBack) {
        AudioClips[] audioClips = null;
        if (selectedObject.GetComponent<OptionProperties>().conversationObject) {
            var properties = selectedObject.GetComponent<OptionProperties>().conversationObject.GetComponent<ConversationProperties>();

            if (properties.conditionalConversations.Length > 0)
            {
                foreach (var conditionalConversation in properties.conditionalConversations)
                {
                    var valid = true;
                    foreach (var necessaryVariable in conditionalConversation.necessaryVariables) {
                        if (!objectManager.variables.Contains(necessaryVariable)) {
                            valid = false;
                        }
                    }

                    if (!valid) continue;
                    audioClips = conditionalConversation.clips;
                    break;
                }

                if (audioClips == null)
                {
                    audioClips = new AudioClips[0];
                }
            } else if (objectManager.roomsVisited.Contains(selectedObject.name) && properties.clipsSecondVisit.Length > 0) {
                audioClips = properties.clipsSecondVisit;
            } else {
                audioClips = properties.audioClips;
            }
        } else if (selectedObject.GetComponent<OptionProperties>().singleConversation) {
            var clip = new AudioClips();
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
        StartCoroutine(conversationSource.PlayAudioSequentially(audioClips, conversationSource.GetComponent<AudioSource>(), callBack));
        if (!objectManager.roomsVisited.Contains(selectedObject.name)) {
            objectManager.roomsVisited.Add(selectedObject.name);
        }
    }

}

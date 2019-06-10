using System.Linq;
using MoreMountains.NiceVibrations;
using UnityEngine;

public class SelectOptionBehavior : AbstractDoubleTapBehavior {
    protected override void Execute() {
        readLocationBehavior.ResetTap();
        var oldObject = objectManager.currentObject;
        var children = oldObject.GetComponent<OptionProperties>().children;
        var scrollBehavior = GetComponent<ScrollBehavior>();
        var selectedObject = children[scrollBehavior.itemNumber];
        var optionProperties = selectedObject.GetComponent<OptionProperties>();

        if (!optionProperties.isActive)
        {
            return;
        }
        
        MMVibrationManager.Haptic (HapticTypes.HeavyImpact);

        var canSwitchRoom = true;
        // 1. Switch room
        switch (optionProperties.type)
        {
            case OptionTypesEnum.Room:
                objectManager.switchObject(selectedObject, false);
                break;
            case OptionTypesEnum.SwitchRoom:
                canSwitchRoom = new ConditionsEvaluator().evaluateConditions(objectManager.variables,
                    optionProperties.leaveRoomConditions.necessaryVariablesToLeave);
                if (!canSwitchRoom)
                {
                    conversationManager.playConversation(
                        optionProperties.name,
                        null,
                        null,
                        optionProperties.leaveRoomConditions.conversation, 
                        optionProperties.leaveRoomConditions.conversation.GetComponent<ConversationProperties>().skippable,
                        (int i) =>
                        {
                            conversationManager.isInConversation = false;
                        });
                }
                else
                {
                    objectManager.switchObject(optionProperties.newRoom, false);
                }
                break;
        }

        if (!canSwitchRoom)
            return;

        var skippable = optionProperties.conversationObject != null
            ? optionProperties.conversationObject.GetComponent<ConversationProperties>().skippable
            : optionProperties.isConversationSkippable;
        
        // 2. Play Conversation and wait for it to finish (do rest in callback)
        conversationManager.playConversation(
            selectedObject.name,
            optionProperties.singleConversation,
            optionProperties.singleConversationSecondVisit,
            optionProperties.conversationObject, 
            skippable,
            (int i) => {
                conversationManager.isInConversation = false;
            
                // 3. Do action or switch room
                objectManager.activateOrDeactivateOptions(optionProperties.optionsToActivate, optionProperties.optionsToDeactivate);
                objectManager.setVariables(optionProperties.variablesToSet);
                objectManager.unsetVariables(optionProperties.variablesToUnset);
                objectManager.checkConditions();
                
                conversationManager.playTriggeredConversations(
                    (int j) =>
                    {
                        conversationManager.isInConversation = false;
                        scrollIndicationSource.PlaySound();
                        var activeChildren = objectManager.currentObject.GetComponent<OptionProperties>().children.Sum(child => child.GetComponent<OptionProperties>().isActive ? 1 : 0);
                        if (activeChildren != 0) return;
                        var parent = objectManager.currentObject.GetComponent<OptionProperties>().parent;
                        objectManager.switchObject(parent, false);
                    });
                
            });
    }

}

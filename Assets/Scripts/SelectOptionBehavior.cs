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
        conversationManager.playConversation(
            selectedObject.name,
            optionProperties.singleConversation,
            optionProperties.singleConversationSecondVisit,
            optionProperties.conversationObject, 
            (int i) => {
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

}

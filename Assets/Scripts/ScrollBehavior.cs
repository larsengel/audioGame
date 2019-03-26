using UnityEngine;
using MoreMountains.NiceVibrations;

public class ScrollBehavior : AbstractSwipeBehavior {
    
    public int itemNumber = 0;

    protected override void SendScroll(SwipeDirection direction) {
        OptionProperties optionProperties = objectManager.currentObject.GetComponent<OptionProperties>();
        if (SwipeToScroll(direction) && optionProperties.children.Length > 0) {
            if (direction == SwipeDirection.Up && itemNumber >= 0) {
                itemNumber--;
                if (itemNumber < 0) {
                    itemNumber = optionProperties.children.Length - 1;
                }
                MMVibrationManager.Haptic (HapticTypes.MediumImpact);

                AudioClip sound = optionProperties.children[itemNumber].GetComponent<OptionProperties>().readOption;
                GameObject.Find("SoundReadOption").GetComponent<SoundOptionBehavior>().PlaySound(sound);
            } else if (direction == SwipeDirection.Down && itemNumber < optionProperties.children.Length) {
                itemNumber++;
                if (itemNumber == optionProperties.children.Length) {
                    itemNumber = 0;
                }
                MMVibrationManager.Haptic (HapticTypes.MediumImpact);
                AudioClip sound = optionProperties.children[itemNumber].GetComponent<OptionProperties>().readOption;
                GameObject.Find("SoundReadOption").GetComponent<SoundOptionBehavior>().PlaySound(sound);
            }

            if (!optionProperties.children[itemNumber].GetComponent<OptionProperties>().isActive) {
                SendScroll(direction);
                return;
            }

            GameObject.Find("__Debug_Object").GetComponent<TextMesh>().text = optionProperties.children[itemNumber].GetComponent<OptionProperties>().objectName;
        }


        if (direction == SwipeDirection.Left && optionProperties.parent && optionProperties.canLeaveRoom) {
            GameObject.Find("__Debug_Object").GetComponent<TextMesh>().text = "";
            GameObject parent = optionProperties.parent;
            if (optionProperties.isConditional)
            {
                parent = optionProperties.parent.GetComponent<OptionProperties>().parent;
            }
            objectManager.switchObject(parent, true);
           
            MMVibrationManager.Haptic (HapticTypes.HeavyImpact);
        }
    }

    protected override bool AllowedDuringConversation() {
        return false;
    }

    private bool SwipeToScroll(SwipeDirection direction)
    {
        return direction == SwipeDirection.Up || direction == SwipeDirection.Down;
    }
}
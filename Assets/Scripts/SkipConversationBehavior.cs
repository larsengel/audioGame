using MoreMountains.NiceVibrations;
using UnityEngine;

public class SkipConversationBehavior : AbstractSwipeBehavior {
    protected override void SendScroll(SwipeDirection direction)
    {
        holding = false;
        Debug.Log("Skip Conversation");
        conversationSource.SkipSound();
        conversationManager.isInConversation = false;
        MMVibrationManager.Haptic (HapticTypes.HeavyImpact);
    }

    protected override bool AllowedDuringConversation() {
        return true;
    }

}

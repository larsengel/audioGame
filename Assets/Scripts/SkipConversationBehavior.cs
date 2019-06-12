using MoreMountains.NiceVibrations;
using UnityEngine;

public class SkipConversationBehavior : AbstractSwipeBehavior {
    protected override void SendScroll(SwipeDirection direction)
    {
        if (conversationManager.isCurrentConversationSkippable && direction == SwipeDirection.Right)
        {
            holding = false;
            Debug.Log("Skip Conversation");
            conversationSource.SkipSound();
            MMVibrationManager.Haptic (HapticTypes.HeavyImpact);
        }
    }

    protected override bool AllowedDuringConversation() {
        return true;
    }

}

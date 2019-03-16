using MoreMountains.NiceVibrations;

public class SkipConversationBehavior : AbstractSwipeBehavior {
    protected override void SendScroll(SwipeDirection direction) {
        conversationSource.SkipSound();
        conversationManager.isInConversation = false;
        MMVibrationManager.Haptic (HapticTypes.MediumImpact);
    }

    protected override bool AllowedDuringConversation() {
        return true;
    }

}

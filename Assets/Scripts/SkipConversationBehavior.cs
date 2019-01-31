using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkipConversationBehavior : AbstractSwipeBehavior {
    protected override void SendScroll(SwipeDirection direction) {
        conversationSource.SkipSound();
        conversationManager.isInConversation = false;
    }

    protected override bool AllowedDuringConversation() {
        return true;
    }

}

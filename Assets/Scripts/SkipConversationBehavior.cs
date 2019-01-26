using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkipConversationBehavior : AbstractSwipeBehavior {

    public override void SendScroll(SwipeDirection direction) {
        conversationSource.SkipSound();
        conversationManager.isInConversation = false;
    }

    protected override bool allowedDuringConversation() {
        return true;
    }

}

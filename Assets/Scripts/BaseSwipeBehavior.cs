using UnityEngine;

public class BaseSwipeBehavior : MonoBehaviour  {

    protected Vector2 fingerDownPosition;
    protected Vector2 fingerUpPosition;

    protected ObjectManager objectManager;
    protected ConversationManager conversationManager;
    protected SoundOptionBehavior conversationSource;
    protected SoundOptionBehavior scrollIndicationSource;
    protected ReadLocationBehavior readLocationBehavior;

    protected void Awake() {
        objectManager = GetComponent<ObjectManager>();
        conversationManager = GetComponent<ConversationManager>();
        conversationSource = GameObject.Find("SoundConversations").GetComponent<SoundOptionBehavior>();
        scrollIndicationSource = GameObject.Find("SoundScrollIndication").GetComponent<SoundOptionBehavior>();
        readLocationBehavior = GetComponent<ReadLocationBehavior>();
    }

    protected bool IsVerticalSwipe() {
        return VerticalMoveDistance() > HorizontalMoveDistance();
    }

    protected bool ScrollDistanceCheckMet(float minDistanceForScroll) {
        return VerticalMoveDistance() > minDistanceForScroll || HorizontalMoveDistance() > minDistanceForScroll;
    }

    private float VerticalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.y - fingerUpPosition.y);
    }

    private float HorizontalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.x - fingerUpPosition.x);
    }
    
}

using UnityEngine;

public abstract class AbstractSwipeBehavior : BaseSwipeBehavior {
    
    private const float MinDistanceForScroll = 300f;
    
    public bool holding; // to check if touch movement was started in this object or maybe in the previous one

    // Update is called once per frame
    private void Update() {
            GameObject.Find("__Debug_Coordinates").GetComponent<TextMesh>().text = 
                "Up: " + fingerUpPosition.x + ", " + fingerUpPosition.y + ", Down: " + fingerDownPosition.x + ", " + fingerDownPosition.y;

            if (Input.GetMouseButtonDown(0) && AllowedDuringConversation() == conversationManager.isInConversation) {
                fingerUpPosition = Input.mousePosition;
                fingerDownPosition = Input.mousePosition;
                holding = true;
            }

            if (Input.GetMouseButton(0) && holding && AllowedDuringConversation() == conversationManager.isInConversation) {
                fingerDownPosition = Input.mousePosition;
            }

            if (Input.GetMouseButtonUp(0) && AllowedDuringConversation() == conversationManager.isInConversation) {
                holding = false;
            }

            DetectScroll();
    }

    private void DetectScroll() {
        if (!ScrollDistanceCheckMet(MinDistanceForScroll) ||
            AllowedDuringConversation() != conversationManager.isInConversation) return;
        SwipeDirection direction;
        if (IsVerticalSwipe()) {
            direction = fingerDownPosition.y - fingerUpPosition.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;
        } else {
            direction = fingerDownPosition.x - fingerUpPosition.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
        }
        SendScroll(direction);
        fingerUpPosition = fingerDownPosition;
    }

    protected abstract void SendScroll(SwipeDirection direction);

    protected abstract bool AllowedDuringConversation();

}
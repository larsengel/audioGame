using UnityEngine;

public class BaseSwipeBehavior : MonoBehaviour  {
    protected Vector2 fingerDownPosition;
    protected Vector2 fingerUpPosition;
    private float minDistanceForScroll = 300f;

    protected bool IsVerticalSwipe() {
        return VerticalMoveDistance() > HorizontalMoveDistance();
    }

    protected bool ScrollDistanceCheckMet() {
        return VerticalMoveDistance() > minDistanceForScroll || HorizontalMoveDistance() > minDistanceForScroll;
    }

    protected float VerticalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.y - fingerUpPosition.y);
    }

    protected float HorizontalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.x - fingerUpPosition.x);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SwipeBehavior : MonoBehaviour {

    private Vector2 fingerDownPosition;
    private Vector2 fingerUpPosition;
    public bool detectSwipeOnlyAfterRelease = false;

    private float minDistanceForSwipe = 100f;

    public static event Action<SwipeData> OnSwipe = delegate { };

    void Awake() {
        SwipeBehavior.OnSwipe += SwipeBehavior_OnSwipe;
    }

    // Update is called once per frame
    void Update() {
        foreach (Touch touch in Input.touches) {
            if (touch.phase == TouchPhase.Began) {
                fingerUpPosition = touch.position;
                fingerDownPosition = touch.position;
            }

            if (!detectSwipeOnlyAfterRelease && touch.phase == TouchPhase.Moved) {
                fingerDownPosition = touch.position;
                DetectSwipe();
            }

            if (touch.phase == TouchPhase.Ended) {
                fingerDownPosition = touch.position;
                DetectSwipe();
            }
        }
    }

    void DetectSwipe() {
        SwipeDirection direction;
        if (SwipeDistanceCheckMet()) {
            if (IsVerticalSwipe()) {
                direction = fingerDownPosition.y - fingerUpPosition.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;
            } else {
                direction = fingerDownPosition.x - fingerUpPosition.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
            }
            SendSwipe(direction);
            fingerUpPosition = fingerDownPosition;
        }
    }

    void SendSwipe(SwipeDirection direction) {
        SwipeData swipeData = new SwipeData() {
            Direction = direction,
            StartPosition = fingerDownPosition,
            EndPosition = fingerUpPosition
        };
        OnSwipe(swipeData);
    }

    bool SwipeDistanceCheckMet() {
        return VerticalMoveDistance() > minDistanceForSwipe || HorizontalMoveDistance() > minDistanceForSwipe;
    }

    bool IsVerticalSwipe() {
        return VerticalMoveDistance() > HorizontalMoveDistance();
    }

    float VerticalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.y - fingerUpPosition.y);
    }

    float HorizontalMoveDistance() {
        return Mathf.Abs(fingerDownPosition.x - fingerUpPosition.x);
    }

    void SwipeBehavior_OnSwipe(SwipeData swipeData) {
        GetComponent<TextMesh>().text = "Swipe in Direction " + swipeData.Direction;
        Handheld.Vibrate();
    }
}

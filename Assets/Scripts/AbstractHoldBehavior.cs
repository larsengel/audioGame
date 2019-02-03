using UnityEngine;

public abstract class AbstractHoldBehavior : BaseSwipeBehavior {
    
    private const float HoldDurMin = 1f;
    private const float HoldDurMax = 1.5f;
    
    private float _timer;
    private bool _holding;

    private const float MinDistanceForScroll = 300f;
	
	// Update is called once per frame
	void Update () {
        if (Input.GetMouseButtonDown(0) && !conversationManager.isInConversation) {
            fingerUpPosition = Input.mousePosition;
            fingerDownPosition = Input.mousePosition;
            _timer = Time.time;
            _holding = true;
        }

        if (Input.GetMouseButton(0) && !conversationManager.isInConversation) {
            fingerDownPosition = Input.mousePosition;
        }

        if (
            _holding && 
            Time.time - _timer > HoldDurMin &&
            Time.time - _timer < HoldDurMax &&
            !ScrollDistanceCheckMet(MinDistanceForScroll) &&
            !conversationManager.isInConversation) {
            Execute();
            _timer = float.PositiveInfinity;
            _holding = false;
        }

        if (Input.GetMouseButtonUp(0)) {
            _timer = float.PositiveInfinity;
            _holding = false;
        }
    }

    protected abstract void Execute();
    
}

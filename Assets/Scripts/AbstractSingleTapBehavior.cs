using UnityEngine;

public abstract class AbstractSingleTapBehavior : BaseSwipeBehavior {

    private const float MinDistanceForScroll = 50f;

    private const float TimeToTap = 0.4f;

    private float _timer;
    
    private bool _tappedOnce;


    // Update is called once per frame
    private void Update () {
        if (Input.GetMouseButtonDown(0) && !conversationManager.isInConversation) {
            fingerUpPosition = Input.mousePosition;
            fingerDownPosition = Input.mousePosition;
            _timer = Time.time;
            _tappedOnce = false;
        }
        if (Input.GetMouseButtonUp(0) && !conversationManager.isInConversation) {
            fingerUpPosition = Input.mousePosition;
            _tappedOnce = true;
        }

        if (_tappedOnce && Time.time - _timer > TimeToTap && !ScrollDistanceCheckMet(MinDistanceForScroll))
        {
            Execute();
            ResetTap();
        }
    }

    public void ResetTap() {
        _timer = float.PositiveInfinity;
        _tappedOnce = false;
    }

    protected abstract void Execute();
}

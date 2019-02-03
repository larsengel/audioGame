using UnityEngine;

public abstract class AbstractDoubleTapBehavior : BaseSwipeBehavior {

    private const float TimeToTap = 0.25f;

    private float _timer;
    private bool _tappedOnce;

    // Update is called once per frame
    private void Update () {
        if (Input.GetMouseButtonDown(0) && !conversationManager.isInConversation) {
            if (_tappedOnce) {
                Execute();
                ResetTap();
            } else {
                _timer = Time.time;
                _tappedOnce = true;
            }
        }

        if (Time.time - _timer > TimeToTap) {
            ResetTap();
        }
    }

    private void ResetTap() {
        _tappedOnce = false;
        _timer = float.PositiveInfinity;
    }

    protected abstract void Execute();
}

using UnityEngine;

public abstract class AbstractSingleTapBehavior : BaseSwipeBehavior {

    private const float TimeToTap = 0.1f;

    private float _timer;

    // Update is called once per frame
    private void Update () {
        if (Input.GetMouseButtonDown(0) && !conversationManager.isInConversation && objectManager.canSelect) {
            _timer = Time.time;
        }
        if (Input.GetMouseButtonUp(0) && !conversationManager.isInConversation && objectManager.canSelect) {
            if (Time.time - _timer < TimeToTap)
            {
                Execute();
            }
            ResetTap();
        }
    }

    private void ResetTap() {
        _timer = float.PositiveInfinity;
    }

    protected abstract void Execute();
}

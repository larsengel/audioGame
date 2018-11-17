using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public struct SwipeData {
    public Vector2 StartPosition;
    public Vector2 EndPosition;
    public SwipeDirection Direction;
}

public enum SwipeDirection {
    Up,
    Down,
    Left,
    Right
}

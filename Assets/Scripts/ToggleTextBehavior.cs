using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleTextBehavior : MonoBehaviour
{
    private bool isVisible = true;
    void OnMouseDown()
    {
        if (isVisible)
        {
            GameObject.Find("__Main").transform.localScale = new Vector3(0, 0);
            isVisible = false;
        } else
        {
            isVisible = true;
            GameObject.Find("__Main").transform.localScale = new Vector3(1, 1);
        }
    }
}

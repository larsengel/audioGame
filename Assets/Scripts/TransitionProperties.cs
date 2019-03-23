using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransitionProperties : MonoBehaviour
{
    [Header("------------ Entering ------------")]
    public bool fadeInWhenEntering;
    public float fadeInTime;
    public float enterSoundWaitTime;
    public AudioClips[] enterSound;
    
    [Header("------------ Leaving ------------")]
    public bool fadeOutWhenLeaving;
    public float fadeOutTime;
    public float leaveSoundWaitTime;
    public AudioClips[] leaveSound;

}

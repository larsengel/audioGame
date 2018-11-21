using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionProperties : MonoBehaviour {

    public AudioClip readOption;
    public AudioClip ambienceSound;
    public AudioClip music;
    public string objectName;

    public bool keepParentMusic;
    public bool keepParentAmbience;

    public bool interaction;

    public GameObject parent;
    public GameObject[] children;
}

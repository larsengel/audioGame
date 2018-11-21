using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionProperties : MonoBehaviour {

    // Wether an option is selectable or not
    public bool isActive;

    // Wether the player can leave a room with swiping left or not
    public bool canLeaveRoom;

    // Defines the type on an object
    public OptionTypesEnum type;

    public AudioClip readOption;
    public AudioClip ambienceSound;
    public AudioClip music;
    public string objectName;

    public bool keepParentMusic;
    public bool keepParentAmbience;

    public GameObject parent;
    public GameObject[] children;

    // Set this for OptionTypesEnum.SwitchRoom to directly switch a room
    public GameObject newRoom;

    // Set this for OptionTypesEnum.OptionActivator to activate an option
    public GameObject activatesOption;
}

using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class OptionProperties : MonoBehaviour {

    [Header("General Settings")]
    public string objectName;
    // Defines the type on an object
    public OptionTypesEnum type;
    // Wether an option is selectable or not
    public bool isActive;
    // Wether the player can leave a room with swiping left or not
    public bool canLeaveRoom;


    [Header("Audio Settings")]
    public AudioClip readOption;
    public AudioClip ambienceSound;
    public AudioClip music;
    public GameObject conversation;
    public bool keepParentMusic;
    public bool keepParentAmbience;

    [Header("Interactions")]
    public GameObject parent;
    public GameObject[] children;
    // Set this for OptionTypesEnum.SwitchRoom to directly switch a room
    public GameObject newRoom;
    public GameObject[] optionsToActivate;
    public GameObject[] optionsToDeactivate;

}

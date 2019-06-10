using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class OptionProperties : MonoBehaviour {

    public string objectName;
    // Defines the type on an object
    public OptionTypesEnum type;
    // Wether an option is selectable or not
    public bool isActive;
    // Wether the player can leave a room with swiping left or not
    public bool canLeaveRoom;
    // Set this to true if this object is a conditional child
    public bool isConditional;


    public AudioClip readOption;
    public AudioClip readCurrentOption;
    public AudioClip music;
    [Range(0.01f, 1f)]
    public float musicVolume = SoundOptionBehavior.MAX_VOLUME;
    public GameObject ambienceSound;
    public GameObject roomTransition;
    public AudioClip singleConversation;
    public AudioClip singleConversationSecondVisit;
    public bool isConversationSkippable = true;
    public AudioClip leaveRoomSound;
    [FormerlySerializedAs("conversation")] public GameObject conversationObject;
    public bool keepParentMusic;
    public bool keepParentAmbience;

    public GameObject parent;
    public GameObject[] children;
    public LeaveRoomCondition leaveRoomConditions;
    
    // Set this for OptionTypesEnum.SwitchRoom to directly switch a room
    public GameObject newRoom;
    public GameObject[] optionsToActivate;
    public GameObject[] optionsToDeactivate;
    public List<Variables> variablesToSet;
    public List<Variables> variablesToUnset;

    public Conditionals[] conditionalChilds;
}

[System.Serializable]
public struct Conditionals {
    public GameObject child;
    public List<Variables> necessaryVariables;
}

[System.Serializable]
public struct LeaveRoomCondition
{
    public List<Variables> necessaryVariablesToLeave;
    public GameObject conversation;

}

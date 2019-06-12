using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public GameObject currentObject;
    public List<Variables> variables;
    public List<string> roomsVisited;
    private SoundOptionBehavior musicBehavior;
    private TransitionManager transitionManager;

    private void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        musicBehavior = GameObject.Find("SoundMusic").GetComponent<SoundOptionBehavior>();
        transitionManager = GetComponent<TransitionManager>();
        checkConditions();
        
    }

    // Update is called once per frame
    void Update()
    {
        GetComponent<TextMesh>().text = "Current: " + (currentObject ? currentObject.name : "");
    }

    public void StartGame(GameObject startRoom)
    {
        var scrollBehavior = GetComponent<ScrollBehavior>();
        scrollBehavior.holding = false;
        scrollBehavior.itemNumber = -1;
        GetComponent<ObjectManager>().currentObject = startRoom;
        OptionProperties optionProperties = startRoom.GetComponent<OptionProperties>();
        if (optionProperties.ambienceSound)
        {
            optionProperties.ambienceSound.GetComponent<AmbienceSoundBehavior>().StartAmbience();
        }
        musicBehavior.PlaySound(optionProperties.music);
    }
    
    public void switchObject(GameObject newObject, bool goingBack)
    {
        var oldObject = GetComponent<ObjectManager>().currentObject;
        var scrollBehavior = GetComponent<ScrollBehavior>();
        scrollBehavior.holding = false;
        scrollBehavior.itemNumber = -1;

        var oldRoomOptionProperties = oldObject.GetComponent<OptionProperties>();
        var newRoomOptionProperties = newObject.GetComponent<OptionProperties>();

        var keepPreviousAmbience = goingBack
            ? oldRoomOptionProperties.keepParentAmbience
            : newRoomOptionProperties.keepParentAmbience;
        var keepPreviousMusic =
            goingBack ? oldRoomOptionProperties.keepParentMusic : newRoomOptionProperties.keepParentMusic;

        if (!keepPreviousAmbience)
        {
            if (newRoomOptionProperties.ambienceSound != null)
                newRoomOptionProperties.ambienceSound.GetComponent<AmbienceSoundBehavior>().StartAmbience();
            if (oldRoomOptionProperties.ambienceSound != null)
                oldRoomOptionProperties.ambienceSound.GetComponent<AmbienceSoundBehavior>().StopAmbience();
        }

        if (!keepPreviousMusic)
        {
            transitionManager.doTransition(musicBehavior, oldRoomOptionProperties, newRoomOptionProperties);
        }

        GameObject.Find("__Debug_Object").GetComponent<TextMesh>().text =
            newRoomOptionProperties.children[0].GetComponent<OptionProperties>().objectName;

        GetComponent<ObjectManager>().currentObject = newObject;
    }

    public void activateOrDeactivateOptions(IEnumerable<GameObject> optionsToActivate, IEnumerable<GameObject> optionsToDeactivate)
    {
        foreach (var option in optionsToActivate)
        {
            option.GetComponent<OptionProperties>().isActive = true;
            if (option.GetComponent<OptionProperties>().type != OptionTypesEnum.Conditional) continue;
            foreach (var conditionalChild in option.GetComponent<OptionProperties>().conditionalChilds)
            {
                conditionalChild.child.GetComponent<OptionProperties>().isActive = true;
            }
        }

        foreach (var option in optionsToDeactivate)
        {
            option.GetComponent<OptionProperties>().isActive = false;
            if (option.GetComponent<OptionProperties>().type != OptionTypesEnum.Conditional) continue;
            foreach (var conditionalChild in option.GetComponent<OptionProperties>().conditionalChilds)
            {
                conditionalChild.child.GetComponent<OptionProperties>().isActive = false;
            }
        }
    }

    public void setVariables(IEnumerable<Variables> variablesToSet)
    {
        foreach (var item in variablesToSet)
        {
            if (!variables.Contains(item))
            {
                variables.Add(item);
            }
        }
    }
    
    public void unsetVariables(IEnumerable<Variables> variablesToUnset)
    {
        foreach (var item in variablesToUnset)
        {
            if (variables.Contains(item))
            {
                variables.Remove(item);
            }
        }
    }

    public void checkConditions()
    {
        var allNodes = FindObjectsOfType<OptionProperties>();
        resetConditions(allNodes);
        allNodes = FindObjectsOfType<OptionProperties>();
        foreach (var t in allNodes)
        {
            for (var i = 0; i < t.children.Length; i++)
            {
                var childOptionProperties = t.children[i].GetComponent<OptionProperties>();
                if (childOptionProperties.type != OptionTypesEnum.Conditional) continue;
                foreach (var conditionalChild in childOptionProperties.conditionalChilds)
                {
                    conditionalChild.child.GetComponent<OptionProperties>().isActive =
                        childOptionProperties.isActive; // set conditional child active state like parent 
                    var valid = true;
                    foreach (var necessaryVariable in conditionalChild.necessaryVariables)
                    {
                        if (!variables.Contains(necessaryVariable))
                        {
                            valid = false;
                        }
                    }

                    if (!valid) continue;
                    t.children[i] = conditionalChild.child;
                }
            }
        }
    }

    private void resetConditions(OptionProperties[] allNodes)
    {
        Debug.Log("---- RESET CONDITIONS -----");
        foreach (var t in allNodes)
        {
            for (var i = 0; i < t.children.Length; i++)
            {
                if (t.children[i] == null)
                {
                    Debug.LogError("Empty child in node " + t.name);
                }

                var childProperties = t.children[i].GetComponent<OptionProperties>();
                if (childProperties == null)
                {
                    Debug.LogError("No OptionProperties for child " + t.children[i].name);
                    continue;
                }
                if (!childProperties.isConditional) continue;
                if (childProperties.parent == null)
                {
                    Debug.LogError("Parent not set for conditional child node " + t.children[i].name);
                    continue;
                }
                Debug.Log("Resetting node " + t.children[i].name + " to parent conditional " +
                          childProperties.parent.name);
                t.children[i] = childProperties.parent;
            }
        }
    }
}
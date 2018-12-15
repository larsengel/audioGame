using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour {

    public GameObject currentObject;
    public List<Variables> variables;
    public List<string> roomsVisited;
	
	// Update is called once per frame
	void Update () {
        GetComponent<TextMesh>().text = "Current: " + currentObject.name;		
	}

    public void switchObject(GameObject newObject, bool goingBack) {
        GameObject oldObject = GetComponent<ObjectManager>().currentObject;
        ScrollBehavior scrollBehavior = GetComponent<ScrollBehavior>();
        scrollBehavior.holding = false;
        scrollBehavior.itemNumber = 0;

        OptionProperties optionProperties = newObject.GetComponent<OptionProperties>();

        bool keepPreviousAmbience = goingBack ? oldObject.GetComponent<OptionProperties>().keepParentAmbience : optionProperties.keepParentAmbience;
        bool keepPreviousMusic = goingBack ? oldObject.GetComponent<OptionProperties>().keepParentMusic : optionProperties.keepParentMusic;

        if (!keepPreviousAmbience) {
            if (optionProperties.ambienceSound != null)
                optionProperties.ambienceSound.GetComponent<AmbienceSoundBehavior>().StartAmbience();
            if (oldObject.GetComponent<OptionProperties>().ambienceSound != null)
                oldObject.GetComponent<OptionProperties>().ambienceSound.GetComponent<AmbienceSoundBehavior>().StopAmbience();
        }

        if (!keepPreviousMusic) {
            AudioClip sound = newObject.GetComponent<OptionProperties>().music;
            GameObject.Find("SoundMusic").GetComponent<SoundOptionBehavior>().PlaySound(sound);
        }
        GameObject.Find("__Debug_Object").GetComponent<TextMesh>().text = optionProperties.children[0].GetComponent<OptionProperties>().objectName;

        for (int i = 0; i < optionProperties.children.Length; i++) {
            OptionProperties childOptionProperties = optionProperties.children[i].GetComponent<OptionProperties>();
            if (childOptionProperties.isConditional) {
                optionProperties.children[i] = childOptionProperties.parent;
            }
            if (optionProperties.children[i].GetComponent<OptionProperties>().type == OptionTypesEnum.Conditional && optionProperties.children[i].GetComponent<OptionProperties>().isActive) {
                foreach (var conditionalChild in optionProperties.children[i].GetComponent<OptionProperties>().conditionalChilds) {
                    bool valid = true;
                    foreach (var necessaryVariable in conditionalChild.necessaryVariables) {
                        if (!variables.Contains(necessaryVariable)) {
                            valid = false;
                        }
                    }
                    if (valid) {
                        optionProperties.children[i] = conditionalChild.child;
                    }
                }
            }
        }

        if (!roomsVisited.Contains(newObject.name))
        {
            roomsVisited.Add(newObject.name);
        }

        GetComponent<ObjectManager>().currentObject = newObject;
    }
}

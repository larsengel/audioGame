using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour {

    public GameObject currentObject;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
        GetComponent<TextMesh>().text = "Current: " + currentObject.name;		
	}

    public void switchObject(GameObject newObject, bool goingBack) {
        GameObject oldObject = GetComponent<ObjectManager>().currentObject;
        oldObject.GetComponent<TextMesh>().text = "";
        ScrollBehavior scrollBehavior = oldObject.GetComponent<ScrollBehavior>();
        scrollBehavior.isActive = false;
        scrollBehavior.holding = false;
        
        newObject.GetComponent<ScrollBehavior>().isActive = true;

        OptionProperties optionProperties = newObject.GetComponent<OptionProperties>();

        bool keepPreviousAmbience = goingBack ? oldObject.GetComponent<OptionProperties>().keepParentAmbience : optionProperties.keepParentAmbience;
        bool keepPreviousMusic = goingBack ? oldObject.GetComponent<OptionProperties>().keepParentMusic : optionProperties.keepParentMusic;

        if (!keepPreviousAmbience) {
            AudioClip sound = optionProperties.ambienceSound;
            GameObject.Find("SoundAmbient").GetComponent<SoundOptionBehavior>().PlaySound(sound);
        }

        if (!keepPreviousMusic) {
            AudioClip sound = newObject.GetComponent<OptionProperties>().music;
            GameObject.Find("SoundMusic").GetComponent<SoundOptionBehavior>().PlaySound(sound);
        }    

        GetComponent<ObjectManager>().currentObject = newObject;
    }
}

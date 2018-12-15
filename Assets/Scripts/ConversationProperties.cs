using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConversationProperties : MonoBehaviour {

    public AudioClips[] audioClips;

	public AudioClips[] clipsSecondVisit;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

}

[System.Serializable]
public class AudioClips {
    public AudioClip clip;
    [Range(0.1f, 1f)]
    public float volume = 1f;
}
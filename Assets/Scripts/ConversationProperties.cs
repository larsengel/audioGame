using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConversationProperties : MonoBehaviour {

    public AudioClips[] audioClips;

	public AudioClips[] clipsSecondVisit;

	public ConditionalConversation[] conditionalConversations;

}

[System.Serializable]
public class AudioClips {
    public AudioClip clip;
    [Range(0.1f, 1f)]
    public float volume = 1f;
}

[System.Serializable]
public class ConditionalConversation
{
	public AudioClips[] clips;
	public Variables[] necessaryVariables;
}
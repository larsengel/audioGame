using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ConversationProperties : MonoBehaviour
{

	public ConversationTypesEnum type;

    public bool skippable = true;
	
	[FormerlySerializedAs("audioClips")] public AudioClips[] clipsFirstVisit;

	public AudioClips[] clipsSecondVisit;

	public ConditionalConversation[] conditionalConversations;

	public TriggeredConversation triggeredConversation;

}

[System.Serializable]
public class AudioClips {
    public AudioClip clip;
    [Range(0.1f, 1f)]
    public float volume = 1f;
    [Range(-1,1)] 
    public float stereoPan;
}

[System.Serializable]
public class ConditionalConversation
{
	public AudioClips[] clips;
	public Variables[] necessaryVariables;
}

[System.Serializable]
public class TriggeredConversation
{
	public AudioClips[] clips;
	public List<Variables> variableTriggers;
	private bool played;
	
	public GameObject[] optionsToActivate;
	public GameObject[] optionsToDeactivate;
	public List<Variables> variablesToSet;
	public List<Variables> variablesToUnset;

	public bool getPlayed()
	{
		return played;
	}

	public void setPlayed()
	{
		played = true;
	}
}

public enum ConversationTypesEnum{
	Standard,
	Conditional,
	Triggered
}
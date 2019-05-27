using System;
using UnityEngine;

public class ConversationManager : MonoBehaviour {

    public bool isInConversation;

    public bool isCurrentConversationSkippable;
    
    private ObjectManager objectManager;
    private SoundOptionBehavior conversationSource;

    protected void Awake() {
        objectManager = GetComponent<ObjectManager>();
        conversationSource = GameObject.Find("SoundConversations").GetComponent<SoundOptionBehavior>();
    }
    
    public void playConversation(String objectName, 
        AudioClip singleConversation,
        AudioClip singleConversationSecondVisit,
        GameObject conversationObject,
        Action<int> callBack) {
        AudioClips[] audioClips = null;
        if (conversationObject) {
            var properties = conversationObject.GetComponent<ConversationProperties>();

            if (properties.conditionalConversations.Length > 0)
            {
                Debug.Log("Evaluation Conditional Conversation...");
                foreach (var conditionalConversation in properties.conditionalConversations)
                {
                    var valid = true;
                    foreach (var necessaryVariable in conditionalConversation.necessaryVariables) {
                        Debug.Log("Checking necessary variable: " + necessaryVariable);
                        if (!objectManager.variables.Contains(necessaryVariable)) {
                            valid = false;
                        }
                    }

                    if (!valid) continue;
                    Debug.Log("Conditional Conversation (" + conditionalConversation + ")found!");
                    audioClips = conditionalConversation.clips;
                    break;
                }

                if (audioClips == null)
                {
                    audioClips = new AudioClips[0];
                }
            } else if (objectManager.roomsVisited.Contains(objectName) && properties.clipsSecondVisit.Length > 0) {
                audioClips = properties.clipsSecondVisit;
            } else {
                audioClips = properties.clipsFirstVisit;
            }

            isCurrentConversationSkippable = properties.skippable;

        } else if (singleConversation) {
            var clip = new AudioClips();
            if (objectManager.roomsVisited.Contains(objectName) && singleConversationSecondVisit != null)
            {
                clip.clip = singleConversationSecondVisit;
            }
            else
            {
                clip.clip = singleConversation;
            }
            audioClips = new[] { clip };

            isCurrentConversationSkippable = false;

        } else {
            audioClips = new AudioClips[0];
        }
        isInConversation = true;
        StartCoroutine(conversationSource.PlayAudioSequentially(audioClips, conversationSource.GetComponent<AudioSource>(), callBack));
        if (!objectManager.roomsVisited.Contains(objectName)) {
            objectManager.roomsVisited.Add(objectName);
        }
    }

    public void playTriggeredConversations(Action<int> callBack)
    {
        var allConversations = FindObjectsOfType<ConversationProperties>();
        AudioClips[] audioClips = null;
        foreach (var t in allConversations)
        {
            if (t.type == ConversationTypesEnum.Triggered && !t.triggeredConversation.getPlayed())
            {
                var valid = new ConditionsEvaluator().evaluateConditions(objectManager.variables, t.triggeredConversation.variableTriggers);
                if (valid)
                {
                    audioClips = t.triggeredConversation.clips;
                    t.triggeredConversation.setPlayed();
                    break;
                }
            }
        }
        if (audioClips == null)
            audioClips = new AudioClips[0];
        isInConversation = true;
        StartCoroutine(conversationSource.PlayAudioSequentially(audioClips, conversationSource.GetComponent<AudioSource>(), callBack));

    }
}

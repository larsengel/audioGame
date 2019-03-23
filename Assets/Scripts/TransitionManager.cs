using System.Runtime.Serialization;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    public void doTransition(SoundOptionBehavior musicBehavior, OptionProperties oldRoomOptionProperties,
        OptionProperties newRoomOptionProperties)
    {
        var newMusic = newRoomOptionProperties.music;
        var volume = newRoomOptionProperties.musicVolume;
        var oldTransitionProperties = oldRoomOptionProperties.roomTransition != null
            ? oldRoomOptionProperties.roomTransition.GetComponent<TransitionProperties>()
            : null;

        var newTransitionProperties = newRoomOptionProperties.roomTransition != null
            ? newRoomOptionProperties.roomTransition.GetComponent<TransitionProperties>()
            : null;

        var enterSoundWaitingTime = 0f;
        
        if (oldTransitionProperties != null)
        {
            if (oldTransitionProperties.fadeOutWhenLeaving)
            {
                enterSoundWaitingTime += oldTransitionProperties.fadeOutTime;
                var resetAfterFadeOut = newTransitionProperties == null || !newTransitionProperties.fadeInWhenEntering;
                StartCoroutine(musicBehavior.FadeOutMusic(oldTransitionProperties.fadeOutTime, newMusic, volume, resetAfterFadeOut));
            }

            if (oldTransitionProperties.leaveSound != null)
            {
                StartCoroutine(musicBehavior.playSoundsAfterTime(oldTransitionProperties.leaveSoundWaitTime,
                    oldTransitionProperties.GetComponent<AudioSource>(), oldTransitionProperties.leaveSound));
            }
        }

        if (newTransitionProperties != null)
        {
            if (newTransitionProperties.fadeInWhenEntering)
            {
                StartCoroutine(musicBehavior.FadeInMusic(newTransitionProperties.fadeInTime, newMusic, volume));   
            }

            if (newTransitionProperties.enterSound != null)
            {
                enterSoundWaitingTime += newTransitionProperties.enterSoundWaitTime;
                StartCoroutine(musicBehavior.playSoundsAfterTime(enterSoundWaitingTime, newTransitionProperties.GetComponent<AudioSource>(),
                    newTransitionProperties.enterSound));
            }
        }
        else
        {
            musicBehavior.ResetVolume(newRoomOptionProperties.musicVolume);
            musicBehavior.PlaySound(newMusic);
        }
    }
}
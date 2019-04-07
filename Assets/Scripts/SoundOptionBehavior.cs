using System.Collections;
using UnityEngine;

public class SoundOptionBehavior : MonoBehaviour {
    public const float MAX_VOLUME = 0.1f;
    private AudioSource source;
    private bool skipSound;    
    private bool inFadeout;


    // Use this for initialization
	void Start () {
        source = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip sound = null) {
        if (sound)
        {
            source.clip = sound;
        }
        source.Play();
    }

    public void ResetVolume(float volume)
    {
        Debug.Log("Reset Volume");
        source.volume = volume;
    }

    public void SkipSound() {
        skipSound = true;
    }


    public IEnumerator PlayAudioSequentially(AudioClips[] clips, AudioSource audioSource, System.Action<int> callBack) {
        yield return null;

        //1.Loop through each AudioClip
        for (int i = 0; i < clips.Length; i++) {
            //2.Assign current AudioClip to audiosource
            audioSource.clip = clips[i].clip;
            audioSource.volume = clips[i].volume;
            audioSource.panStereo = clips[i].stereoPan;

            //3.Play Audio
            audioSource.Play();

            //4.Wait for it to finish playing
            while (audioSource.isPlaying) {
                if (skipSound) {
                    audioSource.Stop();
                    break;
                }
                yield return null;
            }

            if (skipSound)
            {
                skipSound = false;
                break;
            }

            //5. Go back to #2 and play the next audio in the adClips array
        }
        callBack(1);
    }
    
    public IEnumerator FadeOutMusic(float fadeOutTime, AudioClip newMusic, float volume,
        bool resetAfterFadeout = false)
    {
        Debug.Log("Start Fadeout");
        inFadeout = true;
        float startVolume = source.volume;
        while (source.volume > 0)
        {
            source.volume -= startVolume * Time.deltaTime / fadeOutTime;
            yield return null;
        }

        Debug.Log("End Fadeout");
        inFadeout = false;
        if (!resetAfterFadeout) yield break;
        ResetVolume(volume);
        PlaySound(newMusic);
    }

    public IEnumerator FadeInMusic(float fadeInTime, AudioClip newMusic, float volume)
    {
        while (inFadeout)
        {
            yield return new WaitForSeconds(0.1f);
        }

        Debug.Log("Start Fadein");
        source.clip = newMusic;
        source.Play();
        source.volume = 0f;
        while (source.volume < volume)
        {
            source.volume += Time.deltaTime / fadeInTime;
            yield return null;
        }

        Debug.Log("End Fadein");
    }

    public IEnumerator playSoundsAfterTime(float waitingTime, AudioSource source, AudioClips[] clip)
    {
        yield return new WaitForSeconds(waitingTime);
        StartCoroutine(PlayAudioSequentially(clip, source, (int i) => { }));
    }

    IEnumerator waitForSound() {
        //Wait Until Sound has finished playing
        while (source.isPlaying) {
            yield return null;
        }
    }
}

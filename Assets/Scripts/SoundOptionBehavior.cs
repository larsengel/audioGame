using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundOptionBehavior : MonoBehaviour {

    private AudioSource source;
    private bool skipSound = false;

	// Use this for initialization
	void Start () {
        source = GetComponent<AudioSource>();
    }
	
	// Update is called once per frame
	void Update () {
        if (skipSound) {
            source.Stop();
            skipSound = false;
           
        }
    }

    public void PlaySound(AudioClip sound) {
        source.clip = sound;
        source.Play();
    }

    public void SkipSound() {
        skipSound = true;
    }


    public IEnumerator PlayAudioSequentially(AudioClips[] clips, System.Action<int> callBack) {
        yield return null;

        //1.Loop through each AudioClip
        for (int i = 0; i < clips.Length; i++) {
            //2.Assign current AudioClip to audiosource
            source.clip = clips[i].clip;
            source.volume = clips[i].volume;

            //3.Play Audio
            source.Play();

            //4.Wait for it to finish playing
            while (source.isPlaying) {
                if (skipSound) {
                    skipSound = false;
                    break;
                }
                yield return null;
            }

            //5. Go back to #2 and play the next audio in the adClips array
        }
        callBack(1);
    }

    IEnumerator waitForSound() {
        //Wait Until Sound has finished playing
        while (source.isPlaying) {
            yield return null;
        }
    }
}

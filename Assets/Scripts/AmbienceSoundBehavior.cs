using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbienceSoundBehavior : MonoBehaviour
{
    public AmbienceSound[] AmbienceSounds;
    private List<GameObject> audioSources = new List<GameObject>();
    public GameObject prefabAudio;
    private bool active = false;

    public void StartAmbience()
    {
        active = true;
        foreach (var ambienceSound in AmbienceSounds)
        {
            GameObject gameObj = Instantiate(prefabAudio);
            AudioSource source = gameObj.GetComponent<AudioSource>();
            source.clip = ambienceSound.clip;
            source.volume = ambienceSound.volume;
            audioSources.Add(gameObj);
            StartCoroutine(PlaySound(ambienceSound.intervalSeconds, source, ambienceSound.loop));

        }
    }

    public void StopAmbience()
    {
        active = false;
        foreach (var source in audioSources)
        {
            Destroy(source);
        }
    }

    IEnumerator PlaySound(float interval, AudioSource source, bool loop = true)
    {
        if (!loop)
        {
            yield return new WaitForSeconds(interval);
        }
        if (active)
        {
            source.Play();
            if (loop)
            {
                yield return new WaitForSeconds(interval);
                StartCoroutine(PlaySound(interval, source));
            }
        }
    }
}

[System.Serializable]
public class AmbienceSound
{
    public AudioClip clip;
    public bool loop;
    public float intervalSeconds;
    [Range(0.1f, 1f)]
    public float volume = 1f;
}
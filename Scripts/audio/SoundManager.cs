using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private ClipGroup[] groups;
    
    [Header("Pool settings")]
    public int poolSize = 10;
    private Queue<AudioSource> pool = new ();
    
    private AudioSource ambientSource;
    
    void Awake()
     {
         // Создаём аудио источники
         for (int i = 0; i < poolSize; i++)
         {
             // Create a new GameObject
             GameObject go = new GameObject("PooledAudioSource_" + i);
 
             // Add AudioSource component to the GameObject
             AudioSource audioSource = go.AddComponent<AudioSource>();
 			
             audioSource.playOnAwake = false;
             pool.Enqueue(audioSource);
         }
         
         ambientSource = new GameObject("AmbientAudioSource").AddComponent<AudioSource>();
         ambientSource.playOnAwake = false;
         
         groups = GetComponentsInChildren<ClipGroup>();
     }

    public void StopAmbient()
    {
        ambientSource.Stop();
    }
    
    public void PlayEffect(string soundName)
    {
        var clip = findFirst(soundName);
        PlayEffect(clip);
    }

    public void PlayEffect(string soundName, Vector3 p)
    {
        var clip = findFirst(soundName);
        PlayEffect(clip, p);
    }
    
    public void PlayAmbient(string clip)
    {
        ambientSource.Stop();
        ambientSource.clip = findFirst(clip);
        ambientSource.loop = true;
        ambientSource.Play();
    }
    
    private AudioClip findFirst(string groupName)
    {
        foreach (var group in groups)
        {
            //if (group.name.ToUpper().Equals(groupName.ToUpper()))
            if (group.GroupName.Equals(groupName, StringComparison.OrdinalIgnoreCase))
            {
                return group.GetNext();
            }
        }

        throw new ArgumentException($"No such clip group: {groupName}");
    }
    
    private void PlayEffect(AudioClip clip)
    {
        if (clip == null) return;

        if (pool.Count > 0)
        {
            var source = pool.Dequeue();
            source.PlayOneShot(clip);
            StartCoroutine(ReturnToPoolWhenDone(source, clip.length));
        }
        else
        {
            Debug.LogWarning("Нет свободных AudioSource в пуле!");
        }
    }

    private void PlayEffect(AudioClip clip, Vector3 p)
    {
        if (clip == null) return;

        if (pool.Count > 0)
        {
            var source = pool.Dequeue();
            
            source.spatialBlend = 1.0f;
            source.transform.position = p;
            
            source.PlayOneShot(clip);
            StartCoroutine(ReturnToPoolWhenDone(source, clip.length));
        }
        else
        {
            Debug.LogWarning("Нет свободных AudioSource в пуле!");
        }
    }
    
    private IEnumerator ReturnToPoolWhenDone(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);
        pool.Enqueue(source);
    }
}

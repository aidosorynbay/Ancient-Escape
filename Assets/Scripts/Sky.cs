using UnityEditor.Rendering;
using UnityEngine;

public class Sky : MonoBehaviour
{
    [SerializeField] AudioClip daySound;
    [SerializeField] AudioClip nightSound;
    [SerializeField] AudioSource audioSource;

    public void PlayDaySound()
    {
        audioSource.clip = daySound;
        audioSource.Play();
    }
    public void PlayNightSound()
    {
        audioSource.clip = nightSound;
        audioSource.Play();
    }
}

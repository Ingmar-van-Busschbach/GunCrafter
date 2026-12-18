using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GunAudio : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip audioClip;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       audioSource = GetComponent<AudioSource>(); 
    }

    public void ShootAudio()
    {
        audioSource.PlayOneShot(audioClip);
    }
}

using UnityEngine;

public class Breathing : MonoBehaviour
{
    //Variables
    private AudioSource audioSource;
    [SerializeField] AudioClip breath0;
    [SerializeField] AudioClip breath1;
    [SerializeField] AudioClip breath2;
    AudioClip[] breaths;

    void Start(){
        audioSource = GetComponent<AudioSource>();
        breaths = new AudioClip[] {breath0, breath1, breath2};
    }
    
    void Update(){
        if(!audioSource.isPlaying){
            int random = Random.Range(0, breaths.Length);
            audioSource.clip = breaths[random];
            audioSource.Play();
        }
    }
}

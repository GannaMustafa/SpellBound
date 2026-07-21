using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public static AudioManager instance;
    public AudioClip shoot;
    public AudioClip gather;
    public AudioClip monsterHit;
    public AudioClip monsterDeath;
    public AudioSource audioSource;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }   
    }

    public void PlayShootSound()
    {
        audioSource.PlayOneShot(shoot);
    }
    public void PlayGatherSound()
    {
        audioSource.PlayOneShot(gather);
    }

    public void PlayEnemyHitSound()
    {
        audioSource.PlayOneShot(monsterHit);
    }

    public void PlayEnemyDeathSound()
    {
        audioSource.PlayOneShot(monsterDeath);
    }




}

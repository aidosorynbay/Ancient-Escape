using UnityEngine;

public class SFXmanager : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    public AudioClip coinSound;
    public AudioClip doubleJumpSound;
    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip shieldSound;
    public AudioClip shieldBrokeSound;
    public void PlaySFX(string clipToPlay)
    {
        // if (clipToPlay == "Coin")
        // {
        //     audioSource.clip = coinSound;
        // }
        // else if (clipToPlay == "DoubleJump")
        // {
        //     audioSource.clip = doubleJumpSound;
        // }
        // else if (clipToPlay == "Jump")
        // {
        //     audioSource.clip = jumpSound;
        // }
        // else if (clipToPlay == "Land")
        // {
        //     audioSource.clip = landSound;
        // }
        // else if (clipToPlay == "PowerupShield")
        // {
        //     audioSource.clip = shieldSound;
        // }
        // else if (clipToPlay == "ShieldBreak")
        // {
        //     audioSource.clip = shieldBrokeSound;
        // }
        switch (clipToPlay)
        {
            case "Coin":
                audioSource.clip = jumpSound;
                break;
            case "DoubleJump":
                audioSource.clip = doubleJumpSound;
                break;
            case "Jump":
                audioSource.clip = jumpSound;
                break;
            case "Land":
                audioSource.clip = landSound;
                break;
            case "PowerupShield":
                audioSource.clip = shieldSound;
                break;
            case "ShieldBreak":
                audioSource.clip = shieldBrokeSound;
                break;
        }
        audioSource.Play();
    }
}

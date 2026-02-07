using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BallAudio : MonoBehaviour
{
    public AudioClip bounceSound;
    public AudioClip rimClankSound;
    public AudioClip backboardSound;
    public AudioClip netSound;

    public float minCollisionVelocity = 0.5f;
    public float volumeMultiplier = 0.15f;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 1.0f;
        audioSource.playOnAwake = false;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.minDistance = 1.0f;
        audioSource.maxDistance = 20.0f;
    }

    private void OnCollisionEnter(Collision collision)
    {
        float impactForce = collision.relativeVelocity.magnitude;

        if (impactForce < minCollisionVelocity) return;

        AudioClip clipToPlay = null;
        string objectName = collision.gameObject.name.ToLower();
        string objectTag = collision.gameObject.tag;

        if (objectName.Contains("rim"))
        {
            clipToPlay = rimClankSound;
        }
        else if (objectName.Contains("backboard"))
        {
            clipToPlay = backboardSound;
        }
        else if (objectName.Contains("net"))
        {
            clipToPlay = netSound;
        }
        else if (objectName.Contains("floor") || objectName.Contains("line") || objectName.Contains("arc") || objectName.Contains("center") || objectName.Contains("side") || objectName.Contains("paint"))
        {
            clipToPlay = bounceSound;
        }
        else
        {
            return;
        }

        if (clipToPlay != null)
        {
            float volume = Mathf.Clamp(impactForce * volumeMultiplier, 0.05f, 1.0f);
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(clipToPlay, volume);
        }
    }
}

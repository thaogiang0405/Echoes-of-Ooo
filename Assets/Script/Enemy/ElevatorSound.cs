
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ElevatorSound : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public AudioSource audioSource;

    [Header("Sound Settings")]
    [Range(0f, 1f)]
    public float maxVolume = 0.5f;

    public float minDistance = 2f;
    public float maxDistance = 12f;
    public float fadeSpeed = 5f;

    [Header("Movement Detection")]
    public float moveThreshold = 0.01f;

    private Vector3 lastPosition;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 0f;
        audioSource.Stop();

        lastPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0f)
            return;

        float speed = Vector2.Distance(
            transform.position, lastPosition
        ) / Time.deltaTime;

        bool isMoving = speed > moveThreshold;

        lastPosition = transform.position;

        float targetVolume = 0f;

        if (isMoving && player != null)
        {
            float distance = Vector2.Distance(
                transform.position, player.position
            );

            float attenuation = 1f - Mathf.InverseLerp(
                minDistance, maxDistance, distance
            );

            targetVolume = maxVolume * attenuation;
        }

        if (targetVolume > 0f && !audioSource.isPlaying)
        {
            audioSource.Play();
        }

        audioSource.volume = Mathf.MoveTowards(
            audioSource.volume,
            targetVolume,
            fadeSpeed * Time.deltaTime
        );

        if (targetVolume <= 0f &&
            audioSource.volume <= 0.001f &&
            audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}

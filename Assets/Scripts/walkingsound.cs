using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class walkingsound : MonoBehaviour
{
    public float minSpeed = 0.1f;    // How fast counts as walking
    public float stopDelay = 0.15f;  // Brief grace period so it doesn't stutter

    private AudioSource source;
    private Vector3 lastPos;
    private float stillTime = 0f;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        lastPos = transform.position;
    }

    void Update()
    {
        Vector3 moved = transform.position - lastPos;
        moved.y = 0;
        lastPos = transform.position;

        float speed = moved.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);

        if (speed > minSpeed)
        {
            stillTime = 0f;
            if (!source.isPlaying) source.Play();
        }
        else
        {
            stillTime += Time.deltaTime;
            if (stillTime > stopDelay && source.isPlaying) source.Pause();
        }
    }
}
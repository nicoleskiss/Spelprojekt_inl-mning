using UnityEngine;
using UnityEngine.AI;

public class PoliceCar : MonoBehaviour
{
    [Header("Chase Settings")]
    public float chaseSpeed = 15f;
    public float arrestDistance = 5f;

    [Header("Siren")]
    public AudioClip sirenClip;
    private AudioSource audioSource;

    private Transform player;
    private NavMeshAgent agent;

    void Start()
    {
        // Find player
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        // Set up agent
        agent = GetComponent<NavMeshAgent>();
        agent.speed = 0f;
        agent.isStopped = true;

        // Set up audio
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.clip = sirenClip;
        audioSource.loop = true;
        audioSource.spatialBlend = 1f;   // 3D sound — gets louder as police gets closer
        audioSource.maxDistance = 80f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (player == null || agent == null) return;

        if (LawBreaker.isWanted)
        {
            // Chase player
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);

            // Turn siren on
            if (sirenClip != null && !audioSource.isPlaying)
                audioSource.Play();

            // Arrest if close enough
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist < arrestDistance)
                ArrestPlayer();
        }
        else
        {
            // Not wanted — stop and silence
            agent.isStopped = true;
            agent.speed = 0f;

            if (audioSource.isPlaying)
                audioSource.Stop();
        }
    }

    void ArrestPlayer()
    {
        audioSource.Stop();
        GameManager.instance.PlayerLost();
    }
}
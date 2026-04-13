using UnityEngine;
using UnityEngine.AI;

public class PedestrianWander : MonoBehaviour
{
    public float wanderRadius = 20f;
    private NavMeshAgent agent;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        SetNewDestination();
    }

    void Update()
    {
        float speed = agent.velocity.magnitude;
        animator.SetFloat("Speed", speed);

        if (!agent.pathPending && agent.remainingDistance < 1f)
            SetNewDestination();
    }

    void SetNewDestination()
    {
        Vector3 randomPoint = Random.insideUnitSphere * wanderRadius + transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, wanderRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }
}
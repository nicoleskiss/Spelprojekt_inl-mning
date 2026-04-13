using UnityEngine;
using UnityEngine.AI;

public class PedestrianHealth : MonoBehaviour
{
    public float minSpeedToKill = 3f;
    public float despawnTime = 4f;
    private bool isDead = false;

    void OnCollisionEnter(Collision col)
    {
        if (isDead) return;

        if (col.gameObject.CompareTag("Player") || col.gameObject.CompareTag("NPCCar"))
        {
            Rigidbody carRb = col.gameObject.GetComponent<Rigidbody>();
            if (carRb == null) return;

            if (carRb.linearVelocity.magnitude >= minSpeedToKill)
                Die(col.contacts[0].point, col.relativeVelocity);
        }
    }

    void Die(Vector3 hitPoint, Vector3 hitDirection)
    {
        isDead = true;

        // Stop walking
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        PedestrianWander wander = GetComponent<PedestrianWander>();
        if (wander != null) wander.enabled = false;

        // Play death animation
        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.SetTrigger("Die");

        if (LawBreaker.instance != null)
            LawBreaker.instance.TriggerWanted();

        // Fly from impact
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.AddForceAtPosition(hitDirection * 300f + Vector3.up * 150f, hitPoint, ForceMode.Impulse);
        }

        Invoke("Despawn", despawnTime);
    }

    void Despawn()
    {
        Destroy(gameObject);
    }
}
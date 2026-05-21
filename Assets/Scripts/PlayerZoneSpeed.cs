using UnityEngine;
using UnityEngine.AI;

public class PlayerZoneSpeed : MonoBehaviour
{
    private NavMeshAgent agent;

    public float roadSpeed = 6f;
    public float fieldSpeed = 3.5f;
    public float swampSpeed = 1.5f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Road"))
        {
            agent.speed = roadSpeed;
        }
        else if (other.CompareTag("Field"))
        {
            agent.speed = fieldSpeed;
        }
        else if (other.CompareTag("Swamp"))
        {
            agent.speed = swampSpeed;
        }
    }
}
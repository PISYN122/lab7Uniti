using UnityEngine;
using UnityEngine.AI;

public class EnemyZoneChase : MonoBehaviour
{
    public Transform player;
    public string allowedZoneTag;

    private NavMeshAgent agent;
    private string currentPlayerZone = "";

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        if (currentPlayerZone == allowedZoneTag)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            agent.ResetPath();
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.transform == player)
        {
            currentPlayerZone = other.GetComponent<PlayerZoneTracker>().currentZone;
        }
    }
}
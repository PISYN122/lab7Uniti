using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PayerController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;

    public GameObject projectilePrefab;
    public Transform firePoint;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;

        if (agent == null)
        {
            Debug.LogError("На Player немає NavMeshAgent.");
        }

        if (mainCamera == null)
        {
            Debug.LogError("У сцені немає Main Camera.");
        }
    }

    void Update()
    {
        if (agent == null || mainCamera == null)
            return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    Shoot(hit.collider.transform);
                }
                else if (hit.collider.CompareTag("Ground") ||
                         hit.collider.CompareTag("Road") ||
                         hit.collider.CompareTag("Field") ||
                         hit.collider.CompareTag("Swamp"))
                {
                    agent.SetDestination(hit.point);
                }
            }
        }
    }

    void Shoot(Transform enemy)
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("Не призначено Projectile Prefab або FirePoint.");
            return;
        }

        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Vector3 dir = enemy.position - firePoint.position;

        Projectile projectileScript = bullet.GetComponent<Projectile>();
        if (projectileScript != null)
        {
            projectileScript.SetDirection(dir);
        }
    }
}
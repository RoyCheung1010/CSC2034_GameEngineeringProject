using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

public class Ghost : MonoBehaviour
{
    [SerializeField] private Fellow player;
    [SerializeField] private Material scaredMaterial;
    [SerializeField] private Material normalMaterial;
    [SerializeField] private float movementRadius = 8.0f;
    [SerializeField] private float destinationThreshold = 0.7f;

    private bool hiding = false;
    private Vector3 startPosition;
    private NavMeshAgent agent;
    private Renderer rend;

    private GhostAI ghostAI;
    

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponent<Renderer>();

        // Assign player if not done in Inspector
        if (player == null)
        {
            player = FindObjectOfType<Fellow>();
        }

        if (normalMaterial == null)
        {
            normalMaterial = rend.material;
        }

        startPosition = transform.position;
        agent.destination = PickRandomPosition();

        ghostAI = GetComponent<GhostAI>(); 
    }

    public void ResetGhost()
    {
        transform.position = startPosition;
        agent.ResetPath();
        hiding = false;
        rend.material = normalMaterial;
        agent.destination = PickRandomPosition();
    }

    void Update()
    {
        if (player == null) return;
    
        if (ghostAI != null)
        {
            ghostAI.UpdateAI();
        }

        // Optional: visualize path in Scene view
        Debug.DrawLine(transform.position, agent.destination, Color.red);
    }

    Vector3 PickRandomPosition()
    {
        Vector3 randomDirection = UnityEngine.Random.insideUnitCircle * movementRadius;
        Vector3 destination = new Vector3(
            transform.position.x + randomDirection.x,
            transform.position.y,
            transform.position.z + randomDirection.y
        );

        if (NavMesh.SamplePosition(destination, out NavMeshHit navHit, movementRadius, NavMesh.AllAreas))
        {
            return navHit.position;
        }

        return transform.position;
    }

    Vector3 PickHidingPlace()
    {
        Vector3 directionToPlayer = (player.transform.position - transform.position).normalized;
        Vector3 hidePosition = transform.position - (directionToPlayer * movementRadius);

        if (NavMesh.SamplePosition(hidePosition, out NavMeshHit navHit, movementRadius, NavMesh.AllAreas))
        {
            return navHit.position;
        }

        return transform.position;
    }

    bool CanSeePlayer()
    {
        Vector3 rayPos = transform.position;
        Vector3 rayDir = (player.transform.position - rayPos).normalized;

        if (Physics.Raycast(rayPos, rayDir, out RaycastHit info))
        {
            return info.transform.CompareTag("Fellow");
        }

        return false;
    }

    public void ChasePlayerDirectly()
    {
        if (agent.remainingDistance < destinationThreshold || !agent.hasPath)
        {
            agent.destination = player.transform.position;
        }
        rend.material = normalMaterial;
        hiding = false;
    }

    public void HideFromPlayer()
    {
        if (!hiding || agent.remainingDistance < destinationThreshold)
        {
            hiding = true;
            rend.material = scaredMaterial;
            agent.destination = PickHidingPlace();
        }
    }

    public void SetDestination(Vector3 position)
    {
        if (agent != null)
        {
            agent.destination = position;
        }
    }

    public void SetMaterialToNormal()
    {
        if (hiding)
        {
            rend.material = normalMaterial;
            hiding = false;
        }
    }


}

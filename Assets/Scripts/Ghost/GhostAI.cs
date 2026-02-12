using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class GhostAI : MonoBehaviour
{
    protected Fellow player;
    protected NavMeshAgent agent;
    protected Ghost ghost;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = FindObjectOfType<Fellow>();
        ghost = GetComponent<Ghost>();
    }

    public abstract void UpdateAI();
}

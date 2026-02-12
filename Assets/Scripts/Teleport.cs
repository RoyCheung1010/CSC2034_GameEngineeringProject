using System.Collections.Generic;
using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [SerializeField] private Transform destinationTeleporter;
    [SerializeField] private float cooldownTime = 1.0f; 

    private static Dictionary<GameObject, float> lastTeleportTime = new Dictionary<GameObject, float>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fellow") || other.CompareTag("Ghost"))
        {
            if (CanTeleport(other.gameObject))
            {
                Vector3 offset = other.transform.position - transform.position;
                Vector3 newPosition = destinationTeleporter.position + offset;
                other.transform.position = newPosition;
                Debug.Log("You have teleported");

                lastTeleportTime[other.gameObject] = Time.time;
            }
        }
    }

    private bool CanTeleport(GameObject obj)
    {
        if (!lastTeleportTime.ContainsKey(obj))
            return true;

        return Time.time - lastTeleportTime[obj] >= cooldownTime;
    }
}

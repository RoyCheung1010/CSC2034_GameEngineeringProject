using UnityEngine;

public class PinkyAI : GhostAI
{
    [SerializeField] private float predictionDistance = 4f;

    public override void UpdateAI()
    {
        if (player == null || ghost == null) return;

        if (player.PowerupActive())
        {
            ghost.HideFromPlayer();
        }
        else
        {
            ghost.SetMaterialToNormal();  
            Vector3 predictedPosition = player.transform.position + player.GetDirection() * predictionDistance;
            ghost.SetDestination(predictedPosition);
        }
    }
}

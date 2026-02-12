using UnityEngine;

public class BlinkyAI : GhostAI
{
    public override void UpdateAI()
    {
        if (player == null || ghost == null) return;

        if (player.PowerupActive())
        {
            ghost.HideFromPlayer();
        }
        else
        {
            ghost.ChasePlayerDirectly();
        }
    }
}

using UnityEngine;

namespace MonoPath
{
    public class HazardZone : MonoBehaviour
    {
        public string deathReason = "Struck by hazard";

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<PlayerController2D>(out var player))
            {
                player.Die(deathReason);
            }
        }

        private void OnCollisionEnter2D(Collision2D col)
        {
            if (col.collider.TryGetComponent<PlayerController2D>(out var player))
            {
                player.Die(deathReason);
            }
        }
    }
}

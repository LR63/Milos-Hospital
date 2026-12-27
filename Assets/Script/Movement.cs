using UnityEngine;

namespace Assets.Script
{
    public class Movement : MonoBehaviour
    {
        public static void Move(Vector2 movement, float moveSpeed, Rigidbody2D rigidbody)
        {
            var targetSpeed = movement * moveSpeed;
            var diff = targetSpeed - rigidbody.linearVelocity;
            rigidbody.AddForce(Vector2.one * diff, ForceMode2D.Impulse);
        }

        public static Vector2 CoordinatesToFollowPlayer(Transform self, Transform playerTransform, float distanceNearPlayer)
        {
            if (playerTransform == null) return Vector2.zero; // Fallback : si on a pas trouvé le joueur, on ne fait rien

            Vector2 direction = playerTransform.position - self.position; // direction vers le joueur
            var distance = direction.magnitude; // distance entre self et le joueur

            if (distance > distanceNearPlayer)
            {
                return direction.normalized; // Vecteur unitaire de direction
            }
            return Vector2.zero;
        }
    }
}
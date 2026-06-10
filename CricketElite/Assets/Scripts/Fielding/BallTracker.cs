using UnityEngine;

namespace CricketElite.Fielding
{
    public class BallTracker
    {
        public Vector3 PredictLanding(Rigidbody ball, int simulationSteps = 60)
        {
            Vector3 pos = ball.position;
            Vector3 vel = ball.linearVelocity;
            float dt = 0.05f;
            float gravity = Physics.gravity.y;

            for (int i = 0; i < simulationSteps; i++)
            {
                vel.y += gravity * dt;
                pos += vel * dt;
                if (pos.y <= 0.05f) return new Vector3(pos.x, 0f, pos.z);
            }
            return pos;
        }

        public float TimeToReach(Vector3 from, Vector3 target, float speed) =>
            Vector3.Distance(from, target) / speed;
    }
}

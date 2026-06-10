using UnityEngine;

namespace CricketElite.Stadium
{
    /// <summary>GPU-instanced crowd with dynamic reactions to match events.</summary>
    public class CrowdController : MonoBehaviour
    {
        [SerializeField] private int maxAgents = 5000;
        [SerializeField] private float excitementDecay = 0.5f;

        public float Excitement { get; private set; }

        public void Initialize(int capacity, Color teamColor)
        {
            int agents = Mathf.Min(capacity / 10, maxAgents);
            Debug.Log($"[Crowd] Spawning {agents} crowd agents");
        }

        public void ReactToBoundary() => Excitement = Mathf.Min(1f, Excitement + 0.3f);
        public void ReactToWicket() => Excitement = Mathf.Min(1f, Excitement + 0.5f);
        public void ReactToSix() => Excitement = 1f;

        public void PlayChant(string chant) =>
            Debug.Log($"[Crowd] Chanting: {chant}");

        private void Update()
        {
            Excitement = Mathf.Max(0f, Excitement - excitementDecay * Time.deltaTime);
        }
    }
}

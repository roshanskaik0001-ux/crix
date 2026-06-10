using UnityEngine;
using CricketElite.Data;

namespace CricketElite.Fielding
{
    [RequireComponent(typeof(Animator))]
    public class FielderAgent : MonoBehaviour
    {
        public PlayerStats Stats;
        public float MoveSpeed = 7f;
        public float DiveSpeed = 12f;
        public float DistanceToBall { get; private set; }

        private Animator _anim;
        private Vector3 _targetPos;
        private bool _isPursuing;

        public void Initialize() => _anim = GetComponent<Animator>();

        public void PursueBall(Vector3 landingPos, float ballSpeed)
        {
            _targetPos = landingPos;
            _isPursuing = true;
            DistanceToBall = Vector3.Distance(transform.position, landingPos);
            MoveSpeed = ballSpeed > 30f ? DiveSpeed : MoveSpeed;
            _anim.SetBool("IsRunning", true);
        }

        private void Update()
        {
            if (!_isPursuing) return;
            transform.position = Vector3.MoveTowards(transform.position, _targetPos, MoveSpeed * Time.deltaTime);
            DistanceToBall = Vector3.Distance(transform.position, _targetPos);

            if (DistanceToBall < 0.5f)
            {
                _isPursuing = false;
                _anim.SetBool("IsRunning", false);
            }
        }

        public void PlayDiveAnimation() => _anim.SetTrigger("Dive");
        public void PlayThrowAnimation() => _anim.SetTrigger("Throw");
    }
}

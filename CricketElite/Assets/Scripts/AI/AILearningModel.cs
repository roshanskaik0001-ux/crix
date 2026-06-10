using System.Collections.Generic;
using CricketElite.Core;

namespace CricketElite.AI
{
    /// <summary>Lightweight learning model tracking player tendencies.</summary>
    public class AILearningModel
    {
        public float SkillFactor { get; private set; }
        private readonly Dictionary<ShotType, int> _shotFrequency = new();
        private readonly Dictionary<BowlingType, int> _bowlingFrequency = new();

        public AILearningModel(float skillFactor) => SkillFactor = skillFactor;

        public void RecordShot(ShotType shot)
        {
            if (!_shotFrequency.ContainsKey(shot)) _shotFrequency[shot] = 0;
            _shotFrequency[shot]++;
        }

        public void RecordBowlingChoice(BowlingType type, MatchSituation situation)
        {
            if (!_bowlingFrequency.ContainsKey(type)) _bowlingFrequency[type] = 0;
            _bowlingFrequency[type]++;
        }

        public ShotType PredictLikelyShot()
        {
            ShotType best = ShotType.CoverDrive;
            int max = 0;
            foreach (var kv in _shotFrequency)
            {
                if (kv.Value > max) { max = kv.Value; best = kv.Key; }
            }
            return best;
        }

        public void Adapt(float learningRate)
        {
            SkillFactor = System.Math.Min(1f, SkillFactor + learningRate);
        }
    }
}

using EvolveThisMatch.Core;
using UnityEngine;

namespace EvolveThisMatch.Battle
{
    public class AgentLimitSystem : MonoBehaviour, IBattleSystem
    {
        private CrystalSystem _crystalSystem;

        public void Initialize()
        {
            _crystalSystem = BattleManager.Instance.GetSubSystem<CrystalSystem>();
        }

        public void Deinitialize()
        {
            _crystalSystem = null;
        }

        /// <summary>
        /// 승격 제한 업그레이드 요청
        /// </summary>
        public int RequestUpgradeLimit(AgentBattleData data)
        {
            if (data.limit.rarity == EAgentRarity.Myth) return -2;

            int needCrystal = 1;

            if (!_crystalSystem.PayCrystal(needCrystal)) return -3;

            var token = data.PrepareUpgradeLimit();
            return data.ApplyUpgradeLimit(token);
        }
    }
}
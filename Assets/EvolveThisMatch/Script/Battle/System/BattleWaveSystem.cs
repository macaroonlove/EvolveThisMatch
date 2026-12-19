using EvolveThisMatch.Core;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace EvolveThisMatch.Battle
{
    public class BattleWaveSystem : WaveSystem
    {
        private int _currentCategoryIndex;
        private int _currentChapterIndex;

        public int waveIndex => _currentChapterIndex * 10 + currentWaveIndex;
        public WaveCategory waveCategory => _waveLibrary.categorys[_currentCategoryIndex];

        public event UnityAction<int, float> onWaveChanged;

        private void Awake()
        {
            _currentCategoryIndex = BattleContext.category;
        }

        protected override IEnumerator CoUpdateWave()
        {
            _currentChapterIndex = 0;
            int totalWaveIndex = 1;
            while (!isWaveEnd)
            {
                if (_currentChapterIndex >= waveCategory.chapters.Count)
                {
                    isWaveEnd = true;
                    yield break;
                }

                var chapter = waveCategory.chapters[_currentChapterIndex];

                // 챕터 종료 시, 다음 챕터로 이동
                if (currentWaveIndex >= chapter.waves.Count)
                {
                    _currentChapterIndex++;
                    currentWaveIndex = 0;
                    continue;
                }

                var currentWave = chapter.waves[currentWaveIndex];

                bool isBossWave = currentWave.id % 10 == 0;

                // 웨이브 시작
                if (isBossWave)
                {
                    StartCoroutine(SpawnBossWave(currentWave));
                }
                else
                {
                    StartCoroutine(SpawnWave(currentWave));
                }

                // 현재 웨이브 시간 알림
                onWaveChanged?.Invoke(totalWaveIndex, currentWave.waveTime);

                // 웨이브 유지 시간만큼 대기
                yield return new WaitForSeconds(currentWave.waveTime);

                currentWaveIndex++;
                totalWaveIndex++;
            }
        }

        protected IEnumerator SpawnBossWave(WaveTemplate wave)
        {
            isSpawnEnd = false;

            // 연출 대기
            yield return new WaitForSeconds(1.5f);

            // 중앙 생성
            Vector3 spawnPos = spawnPoint.position;
            spawnPos.y = 3.15f;

            var bossData = wave.GetEnemyData(EEnemyRarity.Boss);

            _enemySpawnSystem.SpawnUnit(bossData, spawnPos);

            isSpawnEnd = true;

            Debug.Log($"보스 {_currentChapterIndex + 1} >= {waveCategory.chapters.Count}");
            if (_currentChapterIndex + 1 >= waveCategory.chapters.Count)
            {
                Debug.Log("웨이브 종료");
                isWaveEnd = true;
            }
        }
    }
}
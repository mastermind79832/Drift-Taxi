using System;
using UnityEngine;

namespace Echo.Persistant
{

	public class LevelManager : MonoBehaviour
	{

		[SerializeField] private LevelDataListSO m_levelDataListSO;
		public LevelDataSO[] LevelDataList { get { return m_levelDataListSO.LevelDatas; } }

		internal void Initialize()
		{

		}

		// function that gets if the level is unlocked and updated the player save data
		public void UpdateLevelData(int levelNumber, bool isUnlocked, int highestScore)
		{
			LevelDataSO levelData = Array.Find(LevelDataList, x => x.LevelNumber == levelNumber);

			if (levelData.LevelNumber == 0)
			{
				Debug.LogError($"Level {levelNumber} not found in level data.");
				return;
			}
			PersistantServiceLocator.Instance.PlayerDataRef.SaveNewLevelData(levelNumber, isUnlocked, highestScore);
		}

	}
}

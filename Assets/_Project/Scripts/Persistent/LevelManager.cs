using System;
using UnityEngine;

namespace Echo.Persistant
{

	public class LevelManager : MonoBehaviour
	{

		[SerializeField] private LevelData[] m_LevelDataList;
		public LevelData[] LevelDataList { get { return m_LevelDataList; } }

		internal void Initialize()
		{

		}

		// function that gets if the level is unlocked and updated the player save data
		public void UpdateLevelData(int levelNumber, bool isUnlocked, int highestScore)
		{
			LevelData levelData = Array.Find(m_LevelDataList, x => x.LevelNumber == levelNumber);

			if (levelData.LevelNumber == 0)
			{
				Debug.LogError($"Level {levelNumber} not found in level data.");
				return;
			}
			PersistantServiceLocator.Instance.PlayerDataRef.SaveNewLevelData(levelNumber, isUnlocked, highestScore);
		}

	}
}

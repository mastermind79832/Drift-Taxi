using System;
using System.Linq;
using UnityEngine;

namespace Echo.Persistant
{
	[Serializable]
	public struct PlayerSaveData
	{
		public int TotalDriftScore;
		public int Money;
		public LevelSaveData[] LevelDataList;
	}

	[Serializable]
	public struct LevelSaveData
	{
		public int Level;
		public bool IsUnlocked;
		public int HighestScore;
	}

    public class PlayerData : MonoBehaviour
    {
		private const string SAVEDATA = "SaveData";

		private PlayerSaveData m_SaveData;
		public PlayerSaveData SaveData {  get { return m_SaveData; } }	
		
		internal void Initialize()
		{
			string JsonSave = PlayerPrefs.GetString(SAVEDATA, string.Empty);

			if (string.IsNullOrEmpty(JsonSave)) CreateNewSave();
			else
			{
				m_SaveData = JsonUtility.FromJson<PlayerSaveData>(JsonSave);
			}
		}

		private void CreateNewSave()
		{
			m_SaveData = new()
			{
				TotalDriftScore = 0,
				Money = 0,
				LevelDataList = PersistantServiceLocator.Instance.LevelManagerRef.LevelDataList
					.Select(levelData => new LevelSaveData
					{
						Level = levelData.LevelNumber,
						IsUnlocked = (levelData.LevelNumber == 1),
						HighestScore = 0
					})
					.ToArray() // Convert the result to an array
			};

			SaveDataToPlayerPrefs();
		}

		private void SaveDataToPlayerPrefs()
		{		
			string JsonSave = JsonUtility.ToJson(m_SaveData, true);
			PlayerPrefs.SetString(SAVEDATA, JsonSave);
			PlayerPrefs.Save();

		}

		public void SaveNewLevelData(int LevelNumber, bool isNextLevelUnlocked, int highestScore)
		{
			var levelDataList = m_SaveData.LevelDataList.ToList(); // Convert array to a List for modification

			LevelSaveData levelSaveData = levelDataList.Find(x => x.Level == LevelNumber);
			if (levelSaveData.Level == 0)
			{
				Debug.LogError($"Level {LevelNumber} not found in save data.");
				return;
			}
			levelSaveData.IsUnlocked = true;

			int nextLevel = LevelNumber + 1;
			LevelSaveData nextLevelSaveData = levelDataList.Find(x => x.Level == nextLevel);
			if (nextLevelSaveData.Level != 0)
			{
				nextLevelSaveData.IsUnlocked = isNextLevelUnlocked;
			}

			// Setting Level scores
			levelSaveData.HighestScore = Mathf.Max(levelSaveData.HighestScore, highestScore);

			// Update the list
			levelDataList.RemoveAll(x => x.Level == LevelNumber || x.Level == nextLevel);
			levelDataList.Add(levelSaveData);
			if (nextLevelSaveData.Level != 0)
			{
				levelDataList.Add(nextLevelSaveData);
			}

			// Convert back to array
			m_SaveData.LevelDataList = levelDataList.ToArray();

			SaveDataToPlayerPrefs();
		}

	}
}

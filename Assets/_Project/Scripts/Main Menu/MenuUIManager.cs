using Echo.Persistant;
using System;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Echo.Menu
{
    public class MenuUIManager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_DriftScoreText;
        [SerializeField] private TextMeshProUGUI m_MoneyText;

		[SerializeField] private LevelSelectionButton m_LevelSelectionButtonPrefab;
		[SerializeField] private Transform m_LevelSelectionParent;

		internal void StartService(PlayerSaveData saveData, LevelDataSO[] levelDataList)
		{
			SetupDataUI(saveData.TotalDriftScore, saveData.Money);
			SetUpLevelSelectionUI(saveData.LevelDataList, levelDataList);
		}

		private void SetupDataUI(int totalDriftScore, int money)
		{
			m_DriftScoreText.text = totalDriftScore.ToString();
			m_MoneyText.text = money.ToString();
		}
		private void SetUpLevelSelectionUI(LevelSaveData[] levelSaveDataList, LevelDataSO[] levelDataList)
		{
			LevelSelectionButton newButton;
			foreach (LevelDataSO levelData in levelDataList)
			{
				newButton = CreateLevelSelectionButton();
				newButton.SetUpLevelData(levelData);

				//incase the levelSaveDataList is null or empty, we can set the default values
				if (levelSaveDataList == null || levelSaveDataList.Length == 0)
				{
					newButton.SetUpPlayerLevelData((levelData.LevelNumber == 1), 0);
					continue;
				}

				LevelSaveData SaveData = Array.Find(levelSaveDataList, x => x.Level == levelData.LevelNumber);

				if (SaveData.Level != 0) // Ensure SaveData is valid before removing
				{
					newButton.SetUpPlayerLevelData(SaveData.IsUnlocked, SaveData.HighestScore);
					levelSaveDataList = levelSaveDataList.Where(x => x.Level != SaveData.Level).ToArray(); // Fix: Remove the matched item
				}
			}
		}


		private LevelSelectionButton CreateLevelSelectionButton()
		{
			return Instantiate(m_LevelSelectionButtonPrefab, m_LevelSelectionParent);
		}
	}
}

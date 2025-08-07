using Echo.Menu;
using Echo.Persistant;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Echo
{
    public class LevelSelectionButton : MonoBehaviour
    {
        [SerializeField] private Image m_LevelImage;
        [SerializeField] private Button m_LevelSelectionButton;
        [SerializeField] private TextMeshProUGUI m_LevelTitle;
        [SerializeField] private TextMeshProUGUI m_BestDrift;
        [SerializeField] private GameObject m_BestDriftPanel;

        private int m_LevelIndex;

        public void SetUpLevelData(LevelDataSO levelData)
        {
            m_LevelImage.sprite = levelData.LevelImage;
            m_LevelTitle.text = levelData.LevelName;
            m_LevelIndex = levelData.LevelSceneIndex;

        }
        public void SetUpPlayerLevelData(bool isUnlocked, int bestDrift)
        { 
            m_LevelSelectionButton.interactable = isUnlocked;
            
            m_BestDriftPanel.SetActive(isUnlocked);
            m_BestDrift.text = bestDrift.ToString();
        }


        public void OnClick()
        {
            PersistantServiceLocator.Instance.SceneManagerRef.SwitchScene(m_LevelIndex);
            MenuServiceLocator.Instance.AudioManager.OnButtonClick();
        }
    }
}

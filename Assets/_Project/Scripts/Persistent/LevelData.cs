using UnityEngine;

namespace Echo.Persistant
{
	[CreateAssetMenu(fileName = "Level[No] Data", menuName ="EchoDot/LevelData")]
	public class LevelData : ScriptableObject
	{
		public int LevelNumber;
		public Sprite LevelImage;
		public string LevelName;
		public int LevelSceneIndex;
	}
}

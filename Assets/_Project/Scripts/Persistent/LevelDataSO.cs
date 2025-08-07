using UnityEngine;

namespace Echo.Persistant
{
	[CreateAssetMenu(fileName = "Level[No] Data", menuName ="EchoDot/Level Data")]
	public class LevelDataSO : ScriptableObject
	{
		public int LevelNumber;
		public Sprite LevelImage;
		public string LevelName;
		public int LevelSceneIndex;
	}
}

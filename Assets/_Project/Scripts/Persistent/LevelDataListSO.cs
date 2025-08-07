using Echo.Persistant;
using UnityEngine;

namespace Echo
{
	[CreateAssetMenu(fileName = "New Level Data List", menuName = "EchoDot/Level Data List")]
	public class LevelDataListSO : ScriptableObject
	{
		public LevelDataSO[] LevelDatas;
    }
}

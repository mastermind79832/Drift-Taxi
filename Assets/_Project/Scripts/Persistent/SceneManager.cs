using UnityEngine;
using UnityEngine.SceneManagement;

namespace Echo.Persistant
{
    public class SceneManager : MonoBehaviour
    {

		[SerializeField] private int StartingSceneIndex;
		private int CurrentIndex;

		[SerializeField] private GameObject LoadingScreen;

		internal void StartService()
		{
			MoveToNewScene(StartingSceneIndex);
		}

		private void MoveToNewScene(int index)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(index, LoadSceneMode.Additive);
			CurrentIndex = index;
		}

		public void SwitchScene(int index)
		{
			UnloadCurrentScene();
			MoveToNewScene(index);
		}

		private void UnloadCurrentScene()
		{
			UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(CurrentIndex);
		}
	}
}

using UnityEngine;

namespace Echo.Menu
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource m_MusicSource;
        [SerializeField] private AudioSource m_UiSoundSource;

		[SerializeField] private AudioClip m_MusicClip;
		[SerializeField] private AudioClip m_ButtonClickClip;

		internal void StartService()
		{
			m_MusicSource.clip = m_MusicClip;
			m_MusicSource.Play();
			m_MusicSource.loop = true;

			m_UiSoundSource.loop = false;
		}

		public void OnButtonClick()
		{
			m_UiSoundSource.clip = m_ButtonClickClip;
			m_UiSoundSource.Play();
		}
	}
}

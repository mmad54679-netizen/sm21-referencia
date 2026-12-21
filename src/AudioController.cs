using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
	public enum SoundToPlay
	{
		MENU_BACKGROUND,
		MATCH_BACKGROUND,
		CHALLENGE
	}

	private sealed class _003CFadeOut_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AudioSource audioSource;

		public float FadeTime;

		private float _003CstartVolume_003E5__2;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CFadeOut_003Ed__21(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	public AudioClip currentSongPlaying;

	public AudioClip buttonOnclick;

	public AudioClip playerDrop;

	public AudioClip modalShow;

	public bool menuBackgroundOn;

	public int menuBackgroundCount;

	public AudioSource audioSource;

	public static AudioController Instance;

	private int[] NumberArray;

	public List<int> list;

	public int Songplaying;

	public int SongToPlay;

	private void Awake()
	{
		throw null;
	}

	public int GetrandomNumberUnique()
	{
		throw null;
	}

	public AudioClip LoadInSong(int value)
	{
		throw null;
	}

	public string getAudioClipName(int value)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void PlayButtonOnclick()
	{
		throw null;
	}

	public void PlayTacticsPlayerDrop()
	{
		throw null;
	}

	public void PlayModalShow()
	{
		throw null;
	}

	public static IEnumerator FadeOut(AudioSource audioSource, float FadeTime)
	{
		throw null;
	}

	public void ChangeStateForAdvert(bool adShowing)
	{
		throw null;
	}

	public void changeVolume(bool volume)
	{
		throw null;
	}

	public void LoadBackgroundMusic(SoundToPlay sound)
	{
		throw null;
	}

	public AudioController()
	{
		throw null;
	}
}

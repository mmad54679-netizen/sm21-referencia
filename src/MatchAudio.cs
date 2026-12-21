using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchAudio : MonoBehaviour
{
	public class cMatchSound
	{
		public float time;

		public string type;

		public MatchAudioClip id;

		public float volume;

		public cMatchSound()
		{
			throw null;
		}
	}

	public enum MatchAudioClip
	{
		WHISTLE,
		BALL,
		CROWD,
		GOAL,
		MISS,
		FAR_MISS,
		ROAR,
		JEER,
		BOO,
		CLAPPING
	}

	private sealed class _003CStopPlayingCrowd_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MatchAudio _003C_003E4__this;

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

		public _003CStopPlayingCrowd_003Ed__32(int _003C_003E1__state)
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

	public AudioClip[] audioClips;

	private bool soundEnabled;

	private bool playedMatchOutroSound;

	private bool soundPaused;

	private SeController seController;

	private cSoccerEngine soccerEngine;

	private float soundTime;

	private List<cMatchSound> matchSounds;

	private float soundStart;

	private bool crowdOn;

	private bool roarOn;

	private float VOLUME_BALL;

	private float VOLUME_WHISTLE;

	private float VOLUME_CROWD;

	private float VOLUME_ROAR;

	private float VOLUME_JEER;

	private AudioSource[] audioSources;

	private static MatchAudio instance;

	public bool ForceByReplay;

	private int clipIndex;

	public bool SoundEnabled
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public static MatchAudio Instance
	{
		get
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	public void RegisterSeController(SeController seController, cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public bool PlaySound(MatchAudioClip clipID, float volume = 1f, bool loop = false)
	{
		throw null;
	}

	public void StopCrowd()
	{
		throw null;
	}

	public void UpdateSound()
	{
		throw null;
	}

	private IEnumerator StopPlayingCrowd()
	{
		throw null;
	}

	public void SoundPause()
	{
		throw null;
	}

	public void SoundUnPause()
	{
		throw null;
	}

	public void SoundStop()
	{
		throw null;
	}

	public MatchAudio()
	{
		throw null;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;

public class ChallengeSceneController : MonoBehaviour
{
	public enum ChallengeCutScenes
	{
		WinLeague,
		Promotion,
		Relegation,
		Trophies,
		Conti,
		Failed
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ChallengeCompleted, bool> _003C_003E9__18_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CInitScene_003Eb__18_0(ChallengeCompleted i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public int current;

		public ChallengeCutScenes[] scenes;

		public ChallengeSceneController _003C_003E4__this;

		public Action done;

		public ChallengeCutScenes scene;

		public _003C_003Ec__DisplayClass27_0()
		{
			throw null;
		}

		internal void _003CPlaySequence_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public Action done;

		public _003C_003Ec__DisplayClass28_0()
		{
			throw null;
		}

		internal void _003CPlayCutscene_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003CPlayCutscene_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action done;

		public float delay;

		public ChallengeSceneController _003C_003E4__this;

		public ChallengeCutScenes cutscene;

		private _003C_003Ec__DisplayClass28_0 _003C_003E8__1;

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

		public _003CPlayCutscene_003Ed__28(int _003C_003E1__state)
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

	public static ChallengeCutScenes Current;

	public ChallengeTrophy TrophyType;

	private Action DoneCallback;

	private bool PlayingSequence;

	public GameObject[] CutSceneObjects;

	public Camera Camera;

	public MatchAudio MatchAudio;

	public Sprite BronzeTrophy;

	public Sprite SilverTrophy;

	public Sprite GoldTrophy;

	public static ChallengeSceneController instance;

	public FixtureKitHelper kitHelper;

	private PlayableDirector director;

	public List<SeFixtureInfo.SePlayerInfo> playerInfo;

	private bool playingCutscene;

	public GameObject LoadingScreen;

	public const float modelHeight = 1.8f;

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void InitScene()
	{
		throw null;
	}

	private string GetRewardString()
	{
		throw null;
	}

	private void GiveReward(string rewardID)
	{
		throw null;
	}

	private static void GiveRewardCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void Play(ChallengeCutScenes cut_scene, Action done)
	{
		throw null;
	}

	private void OnPlayableDirectorStopped(PlayableDirector director)
	{
		throw null;
	}

	public void Stop()
	{
		throw null;
	}

	public void CutSceneFinished()
	{
		throw null;
	}

	public void ShowTransition()
	{
		throw null;
	}

	private void PlaySequence(ChallengeCutScenes[] scenes, int current, Action done)
	{
		throw null;
	}

	private IEnumerator PlayCutscene(ChallengeCutScenes cutscene, float delay, Action done = null)
	{
		throw null;
	}

	private void ShowModal()
	{
		throw null;
	}

	private void GetProgressImage(Image image)
	{
		throw null;
	}

	private List<SeFixtureInfo.SePlayerInfo> CreatePlayerInfo()
	{
		throw null;
	}

	private void SetupPrefab(GameObject playerInstance, float height)
	{
		throw null;
	}

	private void SetBannerText()
	{
		throw null;
	}

	public ChallengeSceneController()
	{
		throw null;
	}

	static ChallengeSceneController()
	{
		throw null;
	}
}

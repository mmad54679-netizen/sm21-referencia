using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MainChallenge : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<OptionalChallenge, bool> _003C_003E9__22_0;

		public static Action<OptionalChallenge> _003C_003E9__22_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CGiveCompletedReward_003Eb__22_0(OptionalChallenge i)
		{
			throw null;
		}

		internal void _003CGiveCompletedReward_003Eb__22_1(OptionalChallenge i)
		{
			throw null;
		}
	}

	private sealed class _003CLoadChallengeScene_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private AsyncOperation _003Casync_003E5__2;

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

		public _003CLoadChallengeScene_003Ed__34(int _003C_003E1__state)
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

	public int ID;

	public ChallengeType Type;

	public ChallengeSubType SubType;

	public List<OptionalChallenge> OptionalChallenge;

	public ChallengeLimitation Limitation;

	public Dictionary<int, int> History;

	public short ClubID;

	public int LeagueID;

	public int AssociationID;

	public int SeasonLength;

	public int Difficulty;

	public string BronzeRewardID;

	public string SilverRewardID;

	public string GoldRewardID;

	public bool Enabled;

	public string Description;

	public string Title;

	public int EndSeasonID;

	public bool Completed;

	public MainChallenge()
	{
		throw null;
	}

	public abstract int GetRequirement();

	public void SetProperties()
	{
		throw null;
	}

	public void GiveCompletedReward()
	{
		throw null;
	}

	public void CompleteDomesticCupObjective()
	{
		throw null;
	}

	public void AddExtraSeasons(int seasons)
	{
		throw null;
	}

	public int GetSeasonAmount()
	{
		throw null;
	}

	public int GetEndSeasonsPlayed()
	{
		throw null;
	}

	public abstract string GetProgressString(int historyIndex);

	public abstract string GetTitleString();

	public abstract string GetDescriptionString();

	public void UpdateHistory(int value)
	{
		throw null;
	}

	public void UpdateHistory(ContinentalComp comp, bool notInComp = false)
	{
		throw null;
	}

	public bool HaveSeasonsLeft()
	{
		throw null;
	}

	public void SetCutscene(bool success)
	{
		throw null;
	}

	public IEnumerator LoadChallengeScene()
	{
		throw null;
	}

	public bool LeagueChallenge()
	{
		throw null;
	}

	public bool ContiChallenge()
	{
		throw null;
	}

	public bool TrophyChallenge()
	{
		throw null;
	}

	public int GetDifficulty()
	{
		throw null;
	}

	public int GetClubID()
	{
		throw null;
	}

	public int GetSeasonLength()
	{
		throw null;
	}

	public abstract void CheckChallengeProgress();

	public abstract void CompleteChallenge();

	public abstract void FailedChallenge();

	public abstract void SetUniqueProperties();

	public abstract T GetField<T>(string name);
}

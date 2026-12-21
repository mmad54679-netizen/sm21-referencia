using System;
using UnityEngine;
using UnityEngine.Networking;

public class ScoutActionScreen : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public ScoutActionScreen _003C_003E4__this;

		public ScoutSearch search;

		public int cost;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerScoutInProgress_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawPlayerScoutInProgress_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public ScoutActionScreen _003C_003E4__this;

		public ScoutSearch search;

		public int cost;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CDrawCountryScoutInProgress_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawCountryScoutInProgress_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public int slot;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal void _003CDrawAvailableScout_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action _003C_003E9__19_0;

		public static Action _003C_003E9__20_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CBuyScoutFinish_003Eb__19_0()
		{
			throw null;
		}

		internal void _003CScoutFinishCallback_003Eb__20_0()
		{
			throw null;
		}
	}

	private int MaxScoutAmount;

	private int CurrentUnlockLevelCount;

	private string FinishSearchID;

	public ScoutSearch RewardVidSearch;

	public void DrawScreen()
	{
		throw null;
	}

	private void DrawHeaders()
	{
		throw null;
	}

	private void DrawScouts()
	{
		throw null;
	}

	public void DrawInProgressScoutAssignment(int slot)
	{
		throw null;
	}

	private int GetScoutFinishCost(ScoutSearch search)
	{
		throw null;
	}

	private void DrawPlayerScoutInProgress(ScoutSearch search, GameObject scoutBox)
	{
		throw null;
	}

	private void DrawCountryScoutInProgress(ScoutSearch search, GameObject scoutBox)
	{
		throw null;
	}

	private void DrawLeagueScoutInProgress(ScoutSearch search, GameObject scoutBox)
	{
		throw null;
	}

	private void DrawClubScoutInProgress(ScoutSearch search, GameObject scoutBox)
	{
		throw null;
	}

	private void DisableUnusedScoutAttributes(GameObject scoutBox, int start)
	{
		throw null;
	}

	private void DrawAvailableScout(int slot)
	{
		throw null;
	}

	private string GetScoutGameObjectPath(int slot)
	{
		throw null;
	}

	private void DrawLockedScout(int slot)
	{
		throw null;
	}

	private int GetNextUnlockLevel()
	{
		throw null;
	}

	private void DrawLevelInfo()
	{
		throw null;
	}

	private void BuyScoutFinish(string searchID, int cost)
	{
		throw null;
	}

	private void ScoutFinishCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void WatchRewardAd(ScoutSearch search)
	{
		throw null;
	}

	private void DrawTopBar()
	{
		throw null;
	}

	public ScoutActionScreen()
	{
		throw null;
	}
}

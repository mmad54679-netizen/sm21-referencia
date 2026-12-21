using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

public class ChallengeController
{
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public int ID;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal bool _003CAddCompletedChallenges_003Eb__0(ChallengeCompleted i)
		{
			throw null;
		}

		internal bool _003CAddCompletedChallenges_003Eb__1(ChallengeCompleted i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public int ID;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal bool _003CAddTrophyAwarded_003Eb__0(ChallengeCompleted i)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action<MainChallenge> _003C_003E9__11_1;

		public static Action<ChallengeData> _003C_003E9__11_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CGetChallengeList_003Eb__11_0(ChallengeData i)
		{
			throw null;
		}

		internal void _003CGetChallengeList_003Eb__11_1(MainChallenge j)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public int challengeID;

		public _003C_003Ec__DisplayClass13_0()
		{
			throw null;
		}

		internal bool _003CHasCompletedChallenge_003Eb__0(ChallengeCompleted c)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public int challengeID;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal bool _003CGetBestCompletedTrophyForChallenge_003Eb__0(ChallengeCompleted c)
		{
			throw null;
		}
	}

	public static List<ChallengeData> StaticChallengeData;

	public static List<ChallengeCompleted> ChallengesCompleted;

	public static List<ChallengeRewards> ChallengeRewards;

	public static List<ChallengeOptional> FacilityOpChallenges;

	public const string SaveFileChallenges = "sm21_Challenges";

	public static void LoadChallengesCompleted()
	{
		throw null;
	}

	public static void SaveChallengesCompleted()
	{
		throw null;
	}

	public static void AddCompletedChallenges(int ID, bool optionalCompleted, int seasonLength)
	{
		throw null;
	}

	private static void AddCompletedChallengeToList(int ID, bool optionalCompleted, int seasonLength)
	{
		throw null;
	}

	private static void AddTrophyAwarded(int ID)
	{
		throw null;
	}

	public static ChallengeTrophy GetTrophyAwarded(bool optionalCompleted, int seasonLength)
	{
		throw null;
	}

	public static void GetChallengeList()
	{
		throw null;
	}

	private static void PopulateFacilityOpChallengeList()
	{
		throw null;
	}

	public static bool HasCompletedChallenge(int challengeID, ChallengeTrophy trophyType)
	{
		throw null;
	}

	public static int GetBestCompletedTrophyForChallenge(int challengeID)
	{
		throw null;
	}

	public static void SetRewardsFromMetaData(JToken rewardData)
	{
		throw null;
	}

	public static void SendChallengeEndEvent(bool complete, int trophyType = 0)
	{
		throw null;
	}

	public static bool HasChallengeLimitation(ChallengeLimitations limitation)
	{
		throw null;
	}

	public static bool TransferLimitationApplies(int playerID)
	{
		throw null;
	}

	public static bool HasHistoryForSeason()
	{
		throw null;
	}

	public static float GetLimitationValue()
	{
		throw null;
	}

	public static int ApplyMoraleLimitation(int morale)
	{
		throw null;
	}

	public static bool ManagerTraitLimitationApplicable()
	{
		throw null;
	}

	public static void CheckDomesticCupChallenge(int ID)
	{
		throw null;
	}

	public static void CheckTrophyChallenge(int WinnerID)
	{
		throw null;
	}

	public static bool CheckTaskForChallengeMode(TaskType type)
	{
		throw null;
	}

	private static bool CanTaskBeCreated(TaskType type)
	{
		throw null;
	}

	public static void ShowSaveLoadChallengeModal(bool isLoadGame, bool isNewGame = false)
	{
		throw null;
	}

	public static void CheckChallengeAfterMatch()
	{
		throw null;
	}

	public ChallengeController()
	{
		throw null;
	}

	static ChallengeController()
	{
		throw null;
	}
}

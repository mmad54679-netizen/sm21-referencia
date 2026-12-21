using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class DebugTools : MonoBehaviour
{
	public enum TabType
	{
		Schedule,
		Respawn,
		PlayerRatings,
		Facilities,
		Player,
		Data,
		Training
	}

	private enum CheckpointType
	{
		Weekly,
		Monthly,
		Seasonally
	}

	public enum RespawnTabType
	{
		RespawnLog,
		UnitTests
	}

	public enum PlayerRatingsTabType
	{
		ClubPlayers,
		PlayerPotential,
		PlayerAttributes,
		Training
	}

	private enum AdvanceUnit
	{
		Days,
		Months
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public GameObject tools;

		public Button enableButton;

		public Button tutorialButton;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__9()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__21()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__25()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_1
	{
		public DateTime lastFixtureDate;

		public _003C_003Ec__DisplayClass10_1()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__28()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__10_0;

		public static UnityAction _003C_003E9__10_1;

		public static UnityAction _003C_003E9__10_2;

		public static UnityAction _003C_003E9__10_3;

		public static UnityAction _003C_003E9__10_4;

		public static UnityAction _003C_003E9__10_5;

		public static UnityAction _003C_003E9__10_6;

		public static UnityAction _003C_003E9__10_7;

		public static UnityAction _003C_003E9__10_8;

		public static UnityAction _003C_003E9__10_10;

		public static UnityAction _003C_003E9__10_11;

		public static UnityAction _003C_003E9__10_12;

		public static UnityAction _003C_003E9__10_13;

		public static UnityAction _003C_003E9__10_14;

		public static UnityAction _003C_003E9__10_15;

		public static UnityAction _003C_003E9__10_16;

		public static UnityAction _003C_003E9__10_17;

		public static UnityAction _003C_003E9__10_18;

		public static UnityAction _003C_003E9__10_19;

		public static UnityAction _003C_003E9__10_20;

		public static UnityAction _003C_003E9__10_22;

		public static UnityAction _003C_003E9__10_23;

		public static UnityAction _003C_003E9__10_24;

		public static UnityAction _003C_003E9__10_26;

		public static UnityAction _003C_003E9__10_27;

		public static UnityAction _003C_003E9__24_0;

		public static UnityAction _003C_003E9__24_1;

		public static UnityAction _003C_003E9__24_2;

		public static UnityAction _003C_003E9__24_3;

		public static UnityAction _003C_003E9__30_0;

		public static UnityAction _003C_003E9__30_1;

		public static UnityAction _003C_003E9__30_2;

		public static UnityAction _003C_003E9__30_3;

		public static Func<float, bool> _003C_003E9__32_0;

		public static Func<float, bool> _003C_003E9__32_1;

		public static UnityAction _003C_003E9__36_0;

		public static UnityAction _003C_003E9__36_1;

		public static Func<int[], bool> _003C_003E9__41_0;

		public static Func<int[], int> _003C_003E9__41_1;

		public static Func<int, string> _003C_003E9__41_2;

		public static UnityAction _003C_003E9__43_2;

		public static Func<PlayerData, float> _003C_003E9__61_0;

		public static Func<PlayerData, byte> _003C_003E9__61_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_0()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_1()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_2()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_3()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_4()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_5()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_6()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_7()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_8()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_10()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_11()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_12()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_13()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_14()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_15()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_16()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_17()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_18()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_19()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_20()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_22()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_23()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_24()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_26()
		{
			throw null;
		}

		internal void _003CDrawDebugTools_003Eb__10_27()
		{
			throw null;
		}

		internal void _003CDrawRespawnDebug_003Eb__24_0()
		{
			throw null;
		}

		internal void _003CDrawRespawnDebug_003Eb__24_1()
		{
			throw null;
		}

		internal void _003CDrawRespawnDebug_003Eb__24_2()
		{
			throw null;
		}

		internal void _003CDrawRespawnDebug_003Eb__24_3()
		{
			throw null;
		}

		internal void _003CDrawPlayerRatingsDebug_003Eb__30_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerRatingsDebug_003Eb__30_1()
		{
			throw null;
		}

		internal void _003CDrawPlayerRatingsDebug_003Eb__30_2()
		{
			throw null;
		}

		internal void _003CDrawPlayerRatingsDebug_003Eb__30_3()
		{
			throw null;
		}

		internal bool _003CDrawClubPlayerRatings_003Eb__32_0(float i)
		{
			throw null;
		}

		internal bool _003CDrawClubPlayerRatings_003Eb__32_1(float i)
		{
			throw null;
		}

		internal void _003CDrawTraining_003Eb__36_0()
		{
			throw null;
		}

		internal void _003CDrawTraining_003Eb__36_1()
		{
			throw null;
		}

		internal bool _003CDrawScoutAttributeRecommendations_003Eb__41_0(int[] i)
		{
			throw null;
		}

		internal int _003CDrawScoutAttributeRecommendations_003Eb__41_1(int[] i)
		{
			throw null;
		}

		internal string _003CDrawScoutAttributeRecommendations_003Eb__41_2(int i)
		{
			throw null;
		}

		internal void _003CDrawPlayerDebug_003Eb__43_2()
		{
			throw null;
		}

		internal float _003CCreateMostExpensivePlayersTSVForGoalDotCom_003Eb__61_0(PlayerData x)
		{
			throw null;
		}

		internal byte _003CCreateMostExpensivePlayersTSVForGoalDotCom_003Eb__61_1(PlayerData x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public GameObject panel;

		public _003C_003Ec__DisplayClass20_0()
		{
			throw null;
		}

		internal void _003CDrawMainDebug_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawMainDebug_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawMainDebug_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawMainDebug_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawMainDebug_003Eb__4()
		{
			throw null;
		}

		internal void _003CDrawMainDebug_003Eb__5()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public Transform child;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerPotential_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass34_0
	{
		public Dictionary<int, PlayerData> playerData;

		public _003C_003Ec__DisplayClass34_0()
		{
			throw null;
		}

		internal int _003CFilterPlayerPotentialList_003Eb__0(int a, int b)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public GameObject topPanel;

		public GameObject content;

		public _003C_003Ec__DisplayClass35_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerAttributes_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawPlayerAttributes_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public GameObject trainingPanel;

		public _003C_003Ec__DisplayClass36_0()
		{
			throw null;
		}

		internal void _003CDrawTraining_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawTraining_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public Dropdown dropdown;

		public GameObject playerpanel;

		public _003C_003Ec__DisplayClass43_0()
		{
			throw null;
		}

		internal void _003CDrawPlayerDebug_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawPlayerDebug_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public GameObject facilitiesPanel;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal void _003CDrawFacilitiesDebug_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawFacilitiesDebug_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawFacilitiesDebug_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawFacilitiesDebug_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawFacilitiesDebug_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public Dropdown youthDropdown;

		public GameObject panel;

		public _003C_003Ec__DisplayClass49_0()
		{
			throw null;
		}

		internal void _003CDrawTrainingTab_003Eb__0(int _003Cp0_003E)
		{
			throw null;
		}

		internal void _003CDrawTrainingTab_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003CContinueAfterMatchEngine_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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

		public _003CContinueAfterMatchEngine_003Ed__53(int _003C_003E1__state)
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

	public static Game game;

	private static CheckpointType SaveCheckpointType;

	private static bool UseSaveCheckpoints;

	private static DateTime DateLastSaved;

	private static int LastSaveMonth;

	private static bool SavedThisSeason;

	private DateTime theDate;

	public void Update()
	{
		throw null;
	}

	public static void DrawDebugTools()
	{
		throw null;
	}

	private static void ToggleDailyLoginEnabled(Transform button)
	{
		throw null;
	}

	private static void ToggleTutorialModeEnabled(Transform button)
	{
		throw null;
	}

	private static void TutorialClearHistory()
	{
		throw null;
	}

	public static void ChangeTab(TabType tabType)
	{
		throw null;
	}

	private static void ToggleSaveCheckpoints()
	{
		throw null;
	}

	private static void SelectCheckpointType(CheckpointType selected)
	{
		throw null;
	}

	private static void UpdateSaveCheckpointUI()
	{
		throw null;
	}

	private static void UpdateCheckpointOptionsUI()
	{
		throw null;
	}

	public static void DrawScheduleDebug()
	{
		throw null;
	}

	public static void DrawMainDebug()
	{
		throw null;
	}

	private static void DebugAddCreditCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void RefreshScheduleDebug()
	{
		throw null;
	}

	public static void DrawRespawnDebug()
	{
		throw null;
	}

	public static void ChangeRespawnTab(RespawnTabType tabType)
	{
		throw null;
	}

	public static void AddRespawnLogMessage(string log)
	{
		throw null;
	}

	public static void DrawRespawnLog()
	{
		throw null;
	}

	public static void RunRespawnUnitTests()
	{
		throw null;
	}

	public static void DrawPlayerRatingsDebug()
	{
		throw null;
	}

	public static void ChangePlayerRatingsTab(PlayerRatingsTabType tabType)
	{
		throw null;
	}

	public static void DrawClubPlayerRatings()
	{
		throw null;
	}

	public static void DrawPlayerPotential()
	{
		throw null;
	}

	public static void FilterPlayerPotentialList(string filterAge)
	{
		throw null;
	}

	private static void DrawPlayerAttributes()
	{
		throw null;
	}

	public static void DrawTraining()
	{
		throw null;
	}

	public static void SetNewTrainingValues(GameObject trainingPanel)
	{
		throw null;
	}

	public static void ResetTrainingValues(GameObject trainingPanel)
	{
		throw null;
	}

	public static void RunTraining()
	{
		throw null;
	}

	private static void SearchPlayerAttributes(int playerDataId, bool refresh = false)
	{
		throw null;
	}

	private static void DrawScoutAttributeRecommendations(int playerId, PlayerAttributes playerAttributes)
	{
		throw null;
	}

	private static void FillPlayerAttributeRow(GameObject row, int attrId, float attrValue, bool isKeeper, float increaseAttrValue = 0f)
	{
		throw null;
	}

	public static void DrawPlayerDebug()
	{
		throw null;
	}

	private static void PopulatePlayerDropdown(Dropdown dropdown)
	{
		throw null;
	}

	private static int GetPlayerIDFromIndex(short clubid, int index)
	{
		throw null;
	}

	public static void DrawDataTool()
	{
		throw null;
	}

	public static void DrawFacilitiesDebug()
	{
		throw null;
	}

	private static void ClearChildObjects(GameObject parent, int leaveRows = 1)
	{
		throw null;
	}

	public static void DrawTrainingTab()
	{
		throw null;
	}

	public static void RunDebugTraining(int weeks)
	{
		throw null;
	}

	public static bool GetSaveCheckpointsEnabled()
	{
		throw null;
	}

	public static void SetDate(DateTime date)
	{
		throw null;
	}

	public static IEnumerator ContinueAfterMatchEngine()
	{
		throw null;
	}

	private static void SetSkipToDate(DateTime date)
	{
		throw null;
	}

	private static void AdvanceSkipToDate(int amount, AdvanceUnit unit)
	{
		throw null;
	}

	public static void DoContinue()
	{
		throw null;
	}

	private static void DoSaveCheckpoints()
	{
		throw null;
	}

	public static void InjurePlayer(int playerID, int days)
	{
		throw null;
	}

	public static void SuspendPlayerFromLeagueDebug(int playerID, int matches)
	{
		throw null;
	}

	public static void CreateMostExpensivePlayersTSVForGoalDotCom()
	{
		throw null;
	}

	public static string TEST_IllegalUnplayedGames()
	{
		throw null;
	}

	public static string TEST_FixtureTimesValid()
	{
		throw null;
	}

	public static string TEST_PlayerAges(int maxPlayerAge)
	{
		throw null;
	}

	public static string TEST_PlayerRespawnDistribution(float diff)
	{
		throw null;
	}

	public static string TEST_PlayerPotential()
	{
		throw null;
	}

	public DebugTools()
	{
		throw null;
	}

	static DebugTools()
	{
		throw null;
	}
}

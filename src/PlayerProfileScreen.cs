using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PlayerProfileScreen : MonoBehaviour
{
	private enum CoachReportStatus
	{
		None,
		InProgress,
		Completed
	}

	private enum StatsTabs
	{
		Stats,
		Awards,
		Transfers,
		Injuries,
		Career
	}

	public enum PlayerTabs
	{
		Profile,
		Contract,
		SquadSelect,
		ComparePlayer,
		Attributes,
		History,
		Report
	}

	public enum PlayerActions
	{
		AddToTransferList,
		RemoveFromTransferList,
		AddToLoanList,
		RemoveFromLoanList,
		ReleasePlayer,
		ScoutPlayer,
		AddToShortlist,
		RemoveFromShortlist,
		MakeContractOffer,
		MakeTransferBid,
		MakeLoanBid,
		MoveToReserve,
		MoveToFirst,
		RespondToBid,
		RecallFromLoan,
		WithdrawBid,
		GetCoachReport,
		OfferNewContract,
		WithdrawContract,
		TerminateLoan
	}

	public enum BonusActions
	{
		SignPlayer,
		HealPlayer,
		BoostMoral,
		BoostFitness,
		BoostSuspension,
		CashInjection,
		RewardAdMorale,
		RewardAdFitness,
		RewardAdHeal,
		RewardAdSuspension,
		RewardAdChemistry,
		BoostChemistry
	}

	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public GameObject cameraLoc;

		public GameObject eventSysLoc;

		public _003C_003Ec__DisplayClass48_0()
		{
			throw null;
		}

		internal void _003CInitPlayerProfileScreen_003Eb__1()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__48_0;

		public static UnityAction _003C_003E9__53_7;

		public static UnityAction _003C_003E9__53_10;

		public static UnityAction _003C_003E9__53_16;

		public static UnityAction _003C_003E9__53_17;

		public static Func<TransferBid, bool> _003C_003E9__53_18;

		public static Func<TransferBid, bool> _003C_003E9__53_19;

		public static UnityAction _003C_003E9__66_1;

		public static UnityAction _003C_003E9__67_3;

		public static UnityAction _003C_003E9__76_0;

		public static Func<TransferBid, bool> _003C_003E9__100_0;

		public static Func<TacticsPlayer, bool> _003C_003E9__125_0;

		public static Func<TacticsPlayer, bool> _003C_003E9__127_0;

		public static Action _003C_003E9__128_0;

		public static Func<TacticsPlayer, bool> _003C_003E9__130_0;

		public static Func<TacticsPlayer, bool> _003C_003E9__132_0;

		public static Func<TacticsPlayer, bool> _003C_003E9__134_0;

		public static UnityAction _003C_003E9__138_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CInitPlayerProfileScreen_003Eb__48_0()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__53_7()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__53_10()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__53_16()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__53_17()
		{
			throw null;
		}

		internal bool _003CInitActionsMenu_003Eb__53_18(TransferBid x)
		{
			throw null;
		}

		internal bool _003CInitActionsMenu_003Eb__53_19(TransferBid x)
		{
			throw null;
		}

		internal void _003CInitBonusActionsMenu_003Eb__66_1()
		{
			throw null;
		}

		internal void _003CDrawSuspensionsPanel_003Eb__67_3()
		{
			throw null;
		}

		internal void _003CSetupToolTipHandler_003Eb__76_0()
		{
			throw null;
		}

		internal bool _003CRefreshActionTabButtons_003Eb__100_0(TransferBid x)
		{
			throw null;
		}

		internal bool _003CHealPlayerCallback_003Eb__125_0(TacticsPlayer i)
		{
			throw null;
		}

		internal bool _003CChemistryBoostPlayerCallback_003Eb__127_0(TacticsPlayer i)
		{
			throw null;
		}

		internal void _003CShowNotEnoughCreditsModal_003Eb__128_0()
		{
			throw null;
		}

		internal bool _003CReduceSuspensionCallback_003Eb__130_0(TacticsPlayer i)
		{
			throw null;
		}

		internal bool _003CBoostMoralCallback_003Eb__132_0(TacticsPlayer i)
		{
			throw null;
		}

		internal bool _003CBoostFitnessCallback_003Eb__134_0(TacticsPlayer i)
		{
			throw null;
		}

		internal void _003CDrawContractTabContent_003Eb__138_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public PlayerProfileScreen _003C_003E4__this;

		public short managedClubID;

		public _003C_003Ec__DisplayClass53_0()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__0()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__1()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__2()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__3()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__4()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__5()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__6()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__8()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__9()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__11()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__12()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__13()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__14()
		{
			throw null;
		}

		internal void _003CInitActionsMenu_003Eb__15()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass66_0
	{
		public GameObject cameraLoc;

		public GameObject eventSysLoc;

		public _003C_003Ec__DisplayClass66_0()
		{
			throw null;
		}

		internal void _003CInitBonusActionsMenu_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public int boostAmountSus;

		public GameObject BoostExpand;

		public int maxBoostsSus;

		public _003C_003Ec__DisplayClass67_0()
		{
			throw null;
		}

		internal void _003CDrawSuspensionsPanel_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawSuspensionsPanel_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawSuspensionsPanel_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass68_0
	{
		public int boostAmountMorale;

		public GameObject BoostExpand;

		public int maxBoostsMorale;

		public byte playerMorale;

		public _003C_003Ec__DisplayClass68_0()
		{
			throw null;
		}

		internal void _003CDrawMoralePanel_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawMoralePanel_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawMoralePanel_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawMoralePanel_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass69_0
	{
		public Transform chemistryTransform;

		public _003C_003Ec__DisplayClass69_0()
		{
			throw null;
		}

		internal void _003CDrawChemistryPanel_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass69_1
	{
		public float boostAmountChemistry;

		public GameObject BoostExpand;

		public int maxBoostsChemistry;

		public _003C_003Ec__DisplayClass69_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass69_1()
		{
			throw null;
		}

		internal void _003CDrawChemistryPanel_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawChemistryPanel_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawChemistryPanel_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass70_0
	{
		public float playerFitness;

		public _003C_003Ec__DisplayClass70_0()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__7()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass70_1
	{
		public int boostAmountHeal;

		public GameObject BoostExpand;

		public int maxBoostsHeal;

		public _003C_003Ec__DisplayClass70_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass70_1()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass70_2
	{
		public int boostAmountFitness;

		public GameObject BoostExpand;

		public int maxBoostsFitness;

		public _003C_003Ec__DisplayClass70_0 CS_0024_003C_003E8__locals2;

		public _003C_003Ec__DisplayClass70_2()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__4()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__5()
		{
			throw null;
		}

		internal void _003CDrawFitnessPanel_003Eb__6()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass81_0
	{
		public PlayerProfileScreen _003C_003E4__this;

		public int playerID;

		public _003C_003Ec__DisplayClass81_0()
		{
			throw null;
		}

		internal void _003CDrawDesktopReportPanel_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawDesktopReportPanel_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawDesktopReportPanel_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawDesktopReportPanel_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass81_1
	{
		public int idx;

		public _003C_003Ec__DisplayClass81_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass81_1()
		{
			throw null;
		}

		internal void _003CDrawDesktopReportPanel_003Eb__4()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass93_0
	{
		public TrainingPlayer trainingPlayer;

		public _003C_003Ec__DisplayClass93_0()
		{
			throw null;
		}

		internal float _003CDrawAttributesContent_003Eb__0(float a, int i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass141_0
	{
		public int idx;

		public PlayerProfileScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass141_0()
		{
			throw null;
		}

		internal void _003CDrawCoachreport_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass141_1
	{
		public int idx;

		public PlayerProfileScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass141_1()
		{
			throw null;
		}

		internal void _003CDrawCoachreport_003Eb__3()
		{
			throw null;
		}
	}

	public Text Att1Value;

	public Text Att2Value;

	public Text Att3Value;

	public Text Att4Value;

	public Text Att5Value;

	public Text Att1Text;

	public Text Att2Text;

	public Text Att3Text;

	public Text Att4Text;

	public Text Att5Text;

	public Text fitHeader;

	public Text actionsButtonText;

	public Button actionsButton;

	public static GameObject PlayerCardDetails;

	public Sprite goldStarImg;

	public Sprite halfGoldStarImg;

	public Sprite noStarImg;

	private GameObject playerInfoContainer;

	private GameObject playerProfileNavBar;

	private GameObject playerProfileContent;

	private Dictionary<PlayerTabs, GameObject> tabButtons;

	private static Dictionary<PlayerTabs, GameObject> tabContent;

	private Dictionary<PlayerActions, GameObject> playerActions;

	private PlayerTabs currentTab;

	private GameObject actionsTabs;

	private static PlayerProfileContractScreen contractScreen;

	private static Dictionary<BonusActions, GameObject> bonusActions;

	private SquadList squadList;

	private GameObject awardPanel;

	private GameObject prevButton;

	private GameObject nextButton;

	private static bool ownPlayer;

	private static bool isOutOnLoan;

	public static int playerID;

	private static short clubID;

	private static short parentClubID;

	private static short loanClubID;

	private int SelectedSeasonIx;

	private List<string> AllStatsSeasons;

	private List<PlayerTabs> DrawnTabs;

	public static bool skipAnimation;

	public static bool skipParticles;

	public static GameObject ParticleObject;

	public void InitPlayerProfileScreenCard(bool isOwnPlayer, int playerid, short clubid)
	{
		throw null;
	}

	public void OpenModal(Animator anim)
	{
		throw null;
	}

	public void DisplayMatchOnlyView()
	{
		throw null;
	}

	public void InitPlayerProfileScreen(bool isOwnPlayer, int playerid, short clubid)
	{
		throw null;
	}

	private void TranslatenavBar(GameObject navBar)
	{
		throw null;
	}

	private void InitNavBarDesktop()
	{
		throw null;
	}

	private void InitNavBar()
	{
		throw null;
	}

	private void InitScreens()
	{
		throw null;
	}

	private void InitActionsMenu()
	{
		throw null;
	}

	private void GetNewCoachReport()
	{
		throw null;
	}

	private CoachReport GenerateCoachReport()
	{
		throw null;
	}

	private void InitCoachReport()
	{
		throw null;
	}

	private void TranslateCoachReport()
	{
		throw null;
	}

	private void TranslatePlayerProfile()
	{
		throw null;
	}

	private void TranslateProfileContent()
	{
		throw null;
	}

	private void TranslateScoutReportContent()
	{
		throw null;
	}

	private void RequestCoachReport(int playerID)
	{
		throw null;
	}

	private void CompleteReport(int PlayerID)
	{
		throw null;
	}

	private void CompleteCoachReportCallback(UnityWebRequest response)
	{
		throw null;
	}

	private int GetCompleteCoachReportCost()
	{
		throw null;
	}

	private int getPlayerCreditValue(int playerid)
	{
		throw null;
	}

	public static void InitBonusActionsMenu()
	{
		throw null;
	}

	public static void DrawSuspensionsPanel()
	{
		throw null;
	}

	public static void DrawMoralePanel()
	{
		throw null;
	}

	public static void DrawChemistryPanel()
	{
		throw null;
	}

	public static void DrawFitnessPanel()
	{
		throw null;
	}

	public static void RefreshBoostAmountPanel(GameObject modal, string type, int playerID, int boostAmount)
	{
		throw null;
	}

	private static void DrawPlayerStats()
	{
		throw null;
	}

	private static void DrawPlayerConcerns()
	{
		throw null;
	}

	public static void InitFitnessMoraleOtherTeamPlayer()
	{
		throw null;
	}

	public void ShowPlayer(int id, bool isOwnPlayer)
	{
		throw null;
	}

	private void SetupToolTipHandler()
	{
		throw null;
	}

	private void DrawTransferStatus()
	{
		throw null;
	}

	public static void DrawPlayerBasicInfo()
	{
		throw null;
	}

	private static List<double> GetPlayerHistoryData(int playerID)
	{
		throw null;
	}

	private static void DrawProfileContent(int playerID)
	{
		throw null;
	}

	private void DrawDesktopReportPanel(int playerID)
	{
		throw null;
	}

	private void DrawPitchPositions()
	{
		throw null;
	}

	private int SwitchPosXFormationData(int posX)
	{
		throw null;
	}

	private void DrawHistoryContent()
	{
		throw null;
	}

	private int DrawPlayersTransfer(IEnumerable<Transfer> transferList, GameObject statsPanel)
	{
		throw null;
	}

	private void drawTransferPlayerRow(GameObject statsPanel, int playerID, short OldclubID, short NewclubID, int amount, DateTime date)
	{
		throw null;
	}

	private void PrevSeasonBtnHandler()
	{
		throw null;
	}

	private void NextSeasonBtnHandler()
	{
		throw null;
	}

	private int DrawStatsRows(PlayerCareerStats AllStats, GameObject statsRow, GameObject statsPanel, string SeasonToShow = null)
	{
		throw null;
	}

	private void DrawSeasonAwards(string seasonID)
	{
		throw null;
	}

	private void SwitchHistoryTabs(StatsTabs selectedTab)
	{
		throw null;
	}

	private void DrawAwardRows(List<PlayerAwardContainer> awards, GameObject awardRow, GameObject awardPanel)
	{
		throw null;
	}

	private void DrawAttributesContent(int playerID, bool isOwnPlayer)
	{
		throw null;
	}

	private void drawAttributeRows(GameObject helper, GameObject parent, Dictionary<int, KeyValuePair<string, float>> data, bool isOwnPlayer)
	{
		throw null;
	}

	private void DrawRadarChart()
	{
		throw null;
	}

	private void DrawScoutReportContent(int playerId)
	{
		throw null;
	}

	private void showLoanedPlayerActionTabs(int playerID)
	{
		throw null;
	}

	private void ShowOwnPlayerActionTabs(int playerID)
	{
		throw null;
	}

	public void ShowOtherPlayerActionTabs()
	{
		throw null;
	}

	public void RefreshActionTabButtons()
	{
		throw null;
	}

	public void HideOfferContractBtn()
	{
		throw null;
	}

	public void ShowContractNegotiations()
	{
		throw null;
	}

	public void ShowTransferRespondOffers()
	{
		throw null;
	}

	private void ScoutPlayer()
	{
		throw null;
	}

	private void AddToTransferList()
	{
		throw null;
	}

	private void RemoveFromTransferList()
	{
		throw null;
	}

	private void AddToLoanList()
	{
		throw null;
	}

	private void RemoveFromLoanList()
	{
		throw null;
	}

	private void AddToShortlist()
	{
		throw null;
	}

	private void RemoveFromShortlist()
	{
		throw null;
	}

	private void LifeContract()
	{
		throw null;
	}

	private void LifeContractCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void MoveToFirstTeam()
	{
		throw null;
	}

	private void MoveToReserveTeam()
	{
		throw null;
	}

	private void InitSelectSquad()
	{
		throw null;
	}

	public void ComparePlayer(int player2)
	{
		throw null;
	}

	private void DrawStatBars(int playerID1, int playerID2)
	{
		throw null;
	}

	private void SetupStatTitles(bool isKeeper)
	{
		throw null;
	}

	private float GetPercentageDiff(float num1, float num2)
	{
		throw null;
	}

	private void updateStatsBarWidth(GameObject statBar, float player1Val, float player2Val)
	{
		throw null;
	}

	public static void HealPlayer(int amount, bool ShouldSkip = false, bool ShouldSkipParticles = false)
	{
		throw null;
	}

	private static void HealPlayerCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void ChemistryBoostPlayer(int amount, bool ShouldSkip = false, bool ShouldSkipParticles = false)
	{
		throw null;
	}

	private static void ChemistryBoostPlayerCallback(UnityWebRequest response)
	{
		throw null;
	}

	private static void ShowNotEnoughCreditsModal()
	{
		throw null;
	}

	public static void ReduceSuspension(int amount, bool ShouldSkip = false)
	{
		throw null;
	}

	private static void ReduceSuspensionCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void BoostMoral(int amount, bool ShouldSkip = false)
	{
		throw null;
	}

	private static void BoostMoralCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void BoostFitness(int amount, bool ShouldSkip = false)
	{
		throw null;
	}

	private static void BoostFitnessCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void RecallFromLoan()
	{
		throw null;
	}

	public void RedrawRadarChart()
	{
		throw null;
	}

	public void SwitchTab(PlayerTabs selectedTab)
	{
		throw null;
	}

	public void DrawContractTabContent()
	{
		throw null;
	}

	private void DrawSquadStatus()
	{
		throw null;
	}

	private void DrawChangeSquadStatus(bool ownClub)
	{
		throw null;
	}

	public void DrawCoachreport()
	{
		throw null;
	}

	private void DrawCoachReportInProgressContent()
	{
		throw null;
	}

	private int GetDaysRemainingUntilCoachReportComplete()
	{
		throw null;
	}

	private void DrawCoachReportStarRating(CoachReport report)
	{
		throw null;
	}

	private void DrawCoachReportSimilarPlayers(CoachReport report)
	{
		throw null;
	}

	private CoachReportStatus GetReportStatus()
	{
		throw null;
	}

	public PlayerProfileScreen()
	{
		throw null;
	}

	static PlayerProfileScreen()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_0()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_1()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_2()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_3()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_4()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_5()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_6()
	{
		throw null;
	}

	private void _003CInitNavBar_003Eb__51_7()
	{
		throw null;
	}

	private void _003CDrawHistoryContent_003Eb__84_0()
	{
		throw null;
	}

	private void _003CDrawHistoryContent_003Eb__84_1()
	{
		throw null;
	}

	private void _003CDrawHistoryContent_003Eb__84_2()
	{
		throw null;
	}

	private void _003CDrawHistoryContent_003Eb__84_3()
	{
		throw null;
	}

	private void _003CDrawHistoryContent_003Eb__84_4()
	{
		throw null;
	}

	private void _003CDrawHistoryContent_003Eb__84_5()
	{
		throw null;
	}

	private void _003CDrawHistoryContent_003Eb__84_6()
	{
		throw null;
	}

	private void _003CComparePlayer_003Eb__116_0()
	{
		throw null;
	}

	private void _003CDrawChangeSquadStatus_003Eb__140_0(ePlayerSquadStatus newSquadStatus)
	{
		throw null;
	}

	private void _003CDrawCoachreport_003Eb__141_0()
	{
		throw null;
	}

	private void _003CDrawCoachreport_003Eb__141_2()
	{
		throw null;
	}
}

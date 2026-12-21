using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.Networking;

public class Game : MonoBehaviour
{
	public enum GameAccess
	{
		FullAccess,
		BlockNewGames,
		BlockLoadGame
	}

	public enum DebugForceResults
	{
		OFF,
		WIN,
		LOSE,
		DRAW
	}

	public enum MatchAdvertProvider
	{
		NO_EXTERNAL_ADS = 0,
		SELF_HOSTED = 1,
		BIDSTACK = 2,
		OTHER = 99
	}

	public enum PackState
	{
		Unknown,
		WaitForNextPack,
		PackAvailable,
		RewardVideoPackAvailable,
		Offline
	}

	public struct PlayedGameInfo
	{
		public int homeScore;

		public int awayScore;
	}

	private sealed class _003CContinue_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game _003C_003E4__this;

		private int _003Ccounter_003E5__2;

		private int _003ChourOfDay_003E5__3;

		private bool _003CmanagedClubHasMatchNow_003E5__4;

		private bool _003CshowToolTip_003E5__5;

		private int _003ChoursToolTip_003E5__6;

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

		public _003CContinue_003Ed__2(int _003C_003E1__state)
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

	private sealed class _003CDelayLoadingScreen_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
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

		public _003CDelayLoadingScreen_003Ed__3(int _003C_003E1__state)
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

	private sealed class _003CDrawToolTip_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game _003C_003E4__this;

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

		public _003CDrawToolTip_003Ed__5(int _003C_003E1__state)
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

	private sealed class _003CdelayedShowMaintenenceModal_003Ed__710 : IEnumerator<object>, IEnumerator, IDisposable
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

		public _003CdelayedShowMaintenenceModal_003Ed__710(int _003C_003E1__state)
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

	private sealed class _003CUnloadUnusedAssets_003Ed__711 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private AsyncOperation _003Cunloading_003E5__2;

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

		public _003CUnloadUnusedAssets_003Ed__711(int _003C_003E1__state)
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

	private sealed class _003CWaitForInitialResponse_003Ed__716 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game _003C_003E4__this;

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

		public _003CWaitForInitialResponse_003Ed__716(int _003C_003E1__state)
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

	private sealed class _003CWaitAndShowChangeNameModal_003Ed__717 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool startGame;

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

		public _003CWaitAndShowChangeNameModal_003Ed__717(int _003C_003E1__state)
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

	private sealed class _003CWaitAndShowTermsModal_003Ed__718 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float waitTime;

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

		public _003CWaitAndShowTermsModal_003Ed__718(int _003C_003E1__state)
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

	private sealed class _003CWaitAndShowChinaAndroidStartModal_003Ed__719 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float waitTime;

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

		public _003CWaitAndShowChinaAndroidStartModal_003Ed__719(int _003C_003E1__state)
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

	private sealed class _003CChangeScene_003Ed__740 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string sceneName;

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

		public _003CChangeScene_003Ed__740(int _003C_003E1__state)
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

	private sealed class _003CLoadBackToMainScene_003Ed__742 : IEnumerator<object>, IEnumerator, IDisposable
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

		public _003CLoadBackToMainScene_003Ed__742(int _003C_003E1__state)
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

	private sealed class _003CInit_003Ed__754 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game _003C_003E4__this;

		public short managedClubId;

		public int seed;

		public bool gameLoading;

		private int _003CleagueCountry_003E5__2;

		private int _003CexistingManagerId_003E5__3;

		private string _003ClatestSeasonID_003E5__4;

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

		public _003CInit_003Ed__754(int _003C_003E1__state)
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

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, string>, string> _003C_003E9__772_0;

		public static Comparison<int> _003C_003E9__823_0;

		public static Comparison<int> _003C_003E9__823_1;

		public static Comparison<int> _003C_003E9__823_2;

		public static Func<int, StadiumPiece> _003C_003E9__830_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CGetCountriesFromContinent_003Eb__772_0(KeyValuePair<int, string> key)
		{
			throw null;
		}

		internal int _003CSquadHealthCheck_003Eb__823_0(int x, int y)
		{
			throw null;
		}

		internal int _003CSquadHealthCheck_003Eb__823_1(int x, int y)
		{
			throw null;
		}

		internal int _003CSquadHealthCheck_003Eb__823_2(int x, int y)
		{
			throw null;
		}

		internal StadiumPiece _003C_002Ector_003Eb__830_0(int i)
		{
			throw null;
		}
	}

	private sealed class _003CShowXPToastAfterMatch_003Ed__817 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ManagerPointAward award;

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

		public _003CShowXPToastAfterMatch_003Ed__817(int _003C_003E1__state)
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

	private sealed class _003CsetupScreenAftermatch_003Ed__821 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Game _003C_003E4__this;

		private GameObject _003CmatchReportScreen_003E5__2;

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

		public _003CsetupScreenAftermatch_003Ed__821(int _003C_003E1__state)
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

	private const int MaxHoursToProgress = 72;

	public static readonly DateTime GameStartDate;

	public static Game instance;

	public DateTime WageExceedingIncomeDetectionDate;

	public GameAccess gameAccess;

	public short blockGameAccessPromoAd;

	public int androidAuthRetries;

	public bool DEBUG_TOOLS_PROCESSING;

	public bool DEBUG_TOOLS_PROCESSING_MATCH_ENGINE;

	public DateTime DEBUG_TOOLS_PROCESSING_DATE;

	public string processEndOfSeasonErrorLogMessage;

	public bool showErrorReportBugModal;

	public bool hasShownErrorReportBugModal;

	public string lastErrorMessage;

	public static DebugForceResults debugForceResults;

	public static bool debugFast2DPitchEngine;

	public static bool debugAutoPickTeam;

	public bool debugUnlimitedTraining;

	public List<string> betaKnownIssues;

	public List<string> betaFixedIssues;

	public static bool ChallengeMode;

	public static bool ReturningFromChallengeCutScene;

	private List<int> _003CChosenCountries_003Ek__BackingField;

	private static System.Random _003CRand_003Ek__BackingField;

	private RNG _003CRandom_003Ek__BackingField;

	private int _003CSeed_003Ek__BackingField;

	private int _003Cg_currUser_003Ek__BackingField;

	private byte _003CdrillInjuryDay_003Ek__BackingField;

	private SeFixtureInfo _003Cg_fixInfo_003Ek__BackingField;

	private Fixture _003Cg_matchday_nextfix_003Ek__BackingField;

	private List<LiveScoresOutput> _003Cg_LiveScores_003Ek__BackingField;

	private List<LiveScoresOutput> _003Cg_allGames_003Ek__BackingField;

	private List<LiveTableOutput> _003Cg_LiveTable_003Ek__BackingField;

	private Dictionary<int, CoachReport> _003Cg_coachReports_003Ek__BackingField;

	private int _003Cg_matchday_saveseed_003Ek__BackingField;

	private List<ScheduledMessage> _003Cg_scheduledMessages_003Ek__BackingField;

	private DateTime _003Cg_nextScheduledMessageDate_003Ek__BackingField;

	private TacticInfo _003Cg_tacticinfo_003Ek__BackingField;

	private TacticAction _003Cg_tacticaction_003Ek__BackingField;

	private int[] _003Cg_tm_aim_003Ek__BackingField;

	private UI _003Cui_003Ek__BackingField;

	private bool _003Cg_bringUpToDate_003Ek__BackingField;

	private int _003Cg_matchday_flowpos_003Ek__BackingField;

	private bool _003CClubMessagesEnabled_003Ek__BackingField;

	private bool _003Cg_loadingSaveGame_003Ek__BackingField;

	private Dictionary<int, AssociationSeasonLogList> _003Cg_association_seasonlog_003Ek__BackingField;

	private Dictionary<int, ContinentalComp> _003Cg_continentalCompetitions_003Ek__BackingField;

	private List<ContinentalSeasonLogDictionary> _003Cg_continental_seasonlog_003Ek__BackingField;

	private Team[] _003Cg_tm_003Ek__BackingField;

	private Season _003Cg_season_003Ek__BackingField;

	private Dictionary<int, Association> _003Cg_association_003Ek__BackingField;

	private InjuredPlayers _003Cg_injuredPlayers_003Ek__BackingField;

	private List<int> _003Cg_recentbans_003Ek__BackingField;

	private Dictionary<int, CountryData> _003Cg_CountryData_003Ek__BackingField;

	private Dictionary<int, PlayerData> _003Cg_PlayerData_003Ek__BackingField;

	private int _003Cg_PlayerData_NextPlayerID_003Ek__BackingField;

	private Dictionary<int, int> _003Cg_playerDataIDLookup_003Ek__BackingField;

	private Dictionary<short, Club> _003Cg_ClubData_003Ek__BackingField;

	private int _003Cg_ClubDataLastClubIndex_003Ek__BackingField;

	private Dictionary<short, short> _003Cg_ClubDataIDLookup_003Ek__BackingField;

	private Dictionary<int, LeagueData> _003Cg_LeagueData_003Ek__BackingField;

	private Dictionary<int, LeagueData> _003Cg_UnplayableLeagueData_003Ek__BackingField;

	private Dictionary<int, LeagueFinances> _003Cg_LeagueFinances_003Ek__BackingField;

	private Dictionary<int, DateTime> _003Cg_LeagueFinanceSchedule_003Ek__BackingField;

	private Dictionary<int, PlayerCareerStats> _003Cg_playerCareerStats_003Ek__BackingField;

	private Dictionary<int, CupData> _003Cg_CupData_003Ek__BackingField;

	private StadiumPiece[] _003Cg_StadiumPieces_003Ek__BackingField;

	private DateTime _003Cg_StadiumPieceConstructionFinish_003Ek__BackingField;

	private bool _003Cg_StadiumUpgradeInProgress_003Ek__BackingField;

	private int _003Cg_AddedStadiumSeats_003Ek__BackingField;

	private int _003Cg_BuildingSeats_003Ek__BackingField;

	private int _003Cg_PrevStandLevel_003Ek__BackingField;

	private Dictionary<int, StadiumData> _003Cg_StadiumData_003Ek__BackingField;

	private Dictionary<int, int> _003Cg_StadiumDataIDLookup_003Ek__BackingField;

	private Dictionary<int, ManagerData> _003Cg_ManagerData_003Ek__BackingField;

	private Dictionary<int, int> _003Cg_ManagerDataIDLookup_003Ek__BackingField;

	private Dictionary<short, PlayerSquad> _003Cg_ClubPlayer_003Ek__BackingField;

	private Dictionary<short, ListInt> _003Cg_clubdata_playerswantingbigclubtransfer_003Ek__BackingField;

	private Dictionary<int, DateTime> _003Cg_clubdata_lastloandate_003Ek__BackingField;

	private Dictionary<int, ManagedRatingList> _003Cg_PlayerData_ManagedRating_003Ek__BackingField;

	private Dictionary<int, ManagedAttributesList> _003Cg_PlayerData_ManagedAttributes_003Ek__BackingField;

	private FacilityManager _003CFacilityManager_003Ek__BackingField;

	private Dictionary<int, Scout> _003Cg_Scouts_003Ek__BackingField;

	private List<ScoutSearch> _003Cg_ScoutingSearch_003Ek__BackingField;

	private ScoutSearch _003Cg_lastScoutSearch_003Ek__BackingField;

	private List<int> _003Cg_lastScoutCountries_003Ek__BackingField;

	private Dictionary<int, ScoutedAttributesPlayer> _003Cg_PlayersScouted_003Ek__BackingField;

	private TrainingDrillManager _003Cg_trainingDrillManager_003Ek__BackingField;

	private TrainingManager _003Cg_trainingManager_003Ek__BackingField;

	private YouthManager _003Cg_youthManager_003Ek__BackingField;

	private TasklistManager _003Cg_taskListManager_003Ek__BackingField;

	private Dictionary<int, Staff> _003Cg_staffdata_003Ek__BackingField;

	private int _003Cg_staffdata_nextstaffid_003Ek__BackingField;

	private List<int> _003CstaffCreationQueue_003Ek__BackingField;

	private List<TransferBid> _003Cg_stafftransferbids_003Ek__BackingField;

	private Dictionary<int, ArrayInt> _003Cg_staffdata_attributes_003Ek__BackingField;

	private Dictionary<int, double> _003Cg_playersExpectedGames_003Ek__BackingField;

	private bool _003Cg_vipPackage_003Ek__BackingField;

	private string _003Cg_vipCountryCode_003Ek__BackingField;

	private int _003Cg_vip_respawnid_003Ek__BackingField;

	private string _003Cg_vip_respawn_firstname_003Ek__BackingField;

	private string _003Cg_vip_respawn_lastname_003Ek__BackingField;

	private string _003CgoogleServerAuthCode_003Ek__BackingField;

	private string _003CiosCode_003Ek__BackingField;

	private string _003CsteamCode_003Ek__BackingField;

	private string _003CfacebookCode_003Ek__BackingField;

	private int _003CplatformType_003Ek__BackingField;

	private string _003CplatformID_003Ek__BackingField;

	private string _003CsteamId_003Ek__BackingField;

	private string _003CfacebookId_003Ek__BackingField;

	private PushNotifications _003CpushNotifications_003Ek__BackingField;

	private string _003CfacebookName_003Ek__BackingField;

	private float _003CfbCurrencyOffset_003Ek__BackingField;

	private float _003CfbUsdExchange_003Ek__BackingField;

	private float _003CfbUsdExchangeInverse_003Ek__BackingField;

	private string _003CfbUserCurrency_003Ek__BackingField;

	private int _003CmatchAdvertType_003Ek__BackingField;

	private int _003CmatchAdvertLength_003Ek__BackingField;

	private int _003CmatchAdsToRequest_003Ek__BackingField;

	private string[] _003CselfHostedAdvertURLs_003Ek__BackingField;

	private int _003CpercentageOfMatchesToShowOurAds_003Ek__BackingField;

	public bool hasCustomFixture;

	private string _003CCustomerCountryCode_003Ek__BackingField;

	private string _003CCustomerLang_003Ek__BackingField;

	private PlayerRespawnProfile _003Cg_player_respawnprofile_003Ek__BackingField;

	private List<EngineQuick_TmStats> _003Cg_eq_tmstats_003Ek__BackingField;

	private DateTime _003Cg_fixtureTime_003Ek__BackingField;

	private int _003Cg_boardConfidencePercentage_003Ek__BackingField;

	private ManagedClub[] _003CmanagedClub_003Ek__BackingField;

	private ManagedClubProfile _003CManagedClubProfile_003Ek__BackingField;

	public int ManagedCountry;

	private short _003Cg_startClubID_003Ek__BackingField;

	private int _003Cg_startLeagueID_003Ek__BackingField;

	private int _003Cg_clubRating_003Ek__BackingField;

	private static bool _003CdrawUnmanagedStadium_003Ek__BackingField;

	private bool _003CmatchReportVisible_003Ek__BackingField;

	private bool _003CshowLevelUpModalOnContinue_003Ek__BackingField;

	private bool _003CshowRateAppModalOnContinue_003Ek__BackingField;

	private bool _003CshowRewardModal_003Ek__BackingField;

	private bool _003CalwaysAppStore_003Ek__BackingField;

	private bool _003CmaintenenceMode_003Ek__BackingField;

	private bool _003ChasShownUpcomingMaintenence_003Ek__BackingField;

	private bool _003CusePremLogos_003Ek__BackingField;

	private bool _003CEndOfSeasonScreen_003Ek__BackingField;

	private JobApplicationManager _003CjobApplicationManager_003Ek__BackingField;

	private DateTime _003CBalanceSheetTime_003Ek__BackingField;

	private int _003CNumUnreadSupportMsgs_003Ek__BackingField;

	private int _003CinfoDate_003Ek__BackingField;

	private PackState _003CfreePackState_003Ek__BackingField;

	private AchievementsTracker _003CachievementsTracker_003Ek__BackingField;

	private PlayerConcernsScheduler _003CplayerConcernsScheduler_003Ek__BackingField;

	public UsersChallenge UsersChallenge;

	private MatchdayBoost _003CmatchdayBoost_003Ek__BackingField;

	private int _003CManagerPoints_003Ek__BackingField;

	private static bool _003CsaveError_003Ek__BackingField;

	private static bool _003CisOutOfMemoryError_003Ek__BackingField;

	private static string _003ClatestVersion_003Ek__BackingField;

	private static bool _003CenableInHouseInterstitial_003Ek__BackingField;

	private static bool _003CSaveNextContinue_003Ek__BackingField;

	private static bool _003CShowOffineText_003Ek__BackingField;

	private static bool _003CcheckForAutoDownload_003Ek__BackingField;

	private static bool _003CisBackupAfterSwitchAccount_003Ek__BackingField;

	private static string _003CloginResultString_003Ek__BackingField;

	private bool _003ChasSetSession_003Ek__BackingField;

	public int NumGamesPlayedThisSession;

	private int _003CNumGamesPlayedThisSave_003Ek__BackingField;

	private int _003CNumSeasonsPlayedThisSave_003Ek__BackingField;

	private int _003CNumTimesPromotedThisSave_003Ek__BackingField;

	private int _003CNumTimesRelegatedThisSave_003Ek__BackingField;

	private int _003CNumLeaguesWonThisSave_003Ek__BackingField;

	private int _003CNumCupsWonThisSave_003Ek__BackingField;

	private string _003CQuickSDKUsername_003Ek__BackingField;

	private string _003CQuickSDKUid_003Ek__BackingField;

	private string _003CQuickSDKToken_003Ek__BackingField;

	private int _003CManagerLevel_003Ek__BackingField;

	private int _003CclubPoints_003Ek__BackingField;

	private static SFOnlineUser _003CsfUser_003Ek__BackingField;

	private bool _003CrestartAppOneSDK_003Ek__BackingField;

	private ShopPricesData _003CshopPricesData_003Ek__BackingField;

	private FacebookRewardData _003CfreePackData_003Ek__BackingField;

	private FacebookInviteData _003CinviteData_003Ek__BackingField;

	private string _003CwanCMSLoginSign_003Ek__BackingField;

	private string _003CwanCMSLogintime_003Ek__BackingField;

	private string _003CtencentUsername_003Ek__BackingField;

	private string _003CtencentToken_003Ek__BackingField;

	private string _003CtencentUserid_003Ek__BackingField;

	public List<int> screenStack;

	public List<object> screenStackOpts;

	public List<RandEvReaction> g_futureRespQueue;

	public SaveFileUpload upload;

	public Transfers transferInstance;

	public static bool forceClubImageUpdate;

	public static string CurrencySymbol;

	public static double CurrencyConversionRate;

	public bool isUltraThinDevice;

	public bool ReturningFromMatchday;

	public bool SkipMatch;

	public SQLiteDataService sqLiteDataService;

	public SQLiteService sqLiteService;

	public static float AdTimer;

	public static bool ShowAd;

	public static int AdInterval;

	public DateTime CurrentDate;

	public DateTime StartDate;

	private Color redTextColour;

	private Color orangeTextColour;

	private Color oliveTextColour;

	private Color greenTextColour;

	private Color redTextColourFitness;

	private Color darkOrangeColourFitness;

	private Color orangeTextColourFitness;

	private Color darkerYellowTextColourFitness;

	private Color brigherYellowTextColourFitness;

	private Color slightGreenTextColourFitness;

	private Color brighterGreenTextColourFitness;

	private Color greenTextColourFitness;

	public List<int> ChosenCountries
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

	public static System.Random Rand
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

	public RNG Random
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

	public int Seed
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

	public int g_currUser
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

	public byte drillInjuryDay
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

	public SeFixtureInfo g_fixInfo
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

	public Fixture g_matchday_nextfix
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

	public List<LiveScoresOutput> g_LiveScores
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

	public List<LiveScoresOutput> g_allGames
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

	public List<LiveTableOutput> g_LiveTable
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

	public Dictionary<int, CoachReport> g_coachReports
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

	public int g_matchday_saveseed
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

	public List<ScheduledMessage> g_scheduledMessages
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

	public DateTime g_nextScheduledMessageDate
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

	public TacticInfo g_tacticinfo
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

	public TacticAction g_tacticaction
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

	public int[] g_tm_aim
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

	public UI ui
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

	public bool g_bringUpToDate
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

	public int g_matchday_flowpos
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

	public bool ClubMessagesEnabled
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

	public bool g_loadingSaveGame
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

	public Dictionary<int, AssociationSeasonLogList> g_association_seasonlog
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

	public Dictionary<int, ContinentalComp> g_continentalCompetitions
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

	public List<ContinentalSeasonLogDictionary> g_continental_seasonlog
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

	public Team[] g_tm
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

	public Season g_season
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

	public Dictionary<int, Association> g_association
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

	public InjuredPlayers g_injuredPlayers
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

	public List<int> g_recentbans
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

	public Dictionary<int, CountryData> g_CountryData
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

	public Dictionary<int, PlayerData> g_PlayerData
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

	public int g_PlayerData_NextPlayerID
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

	public Dictionary<int, int> g_playerDataIDLookup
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

	public Dictionary<short, Club> g_ClubData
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

	public int g_ClubDataLastClubIndex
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

	public Dictionary<short, short> g_ClubDataIDLookup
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

	public Dictionary<int, LeagueData> g_LeagueData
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

	public Dictionary<int, LeagueData> g_UnplayableLeagueData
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

	public Dictionary<int, LeagueFinances> g_LeagueFinances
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

	public Dictionary<int, DateTime> g_LeagueFinanceSchedule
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

	public Dictionary<int, PlayerCareerStats> g_playerCareerStats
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

	public Dictionary<int, CupData> g_CupData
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

	public StadiumPiece[] g_StadiumPieces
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

	public DateTime g_StadiumPieceConstructionFinish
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

	public bool g_StadiumUpgradeInProgress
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

	public int g_AddedStadiumSeats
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

	public int g_BuildingSeats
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

	public int g_PrevStandLevel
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

	public Dictionary<int, StadiumData> g_StadiumData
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

	public Dictionary<int, int> g_StadiumDataIDLookup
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

	public Dictionary<int, ManagerData> g_ManagerData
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

	public Dictionary<int, int> g_ManagerDataIDLookup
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

	public Dictionary<short, PlayerSquad> g_ClubPlayer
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

	public Dictionary<short, ListInt> g_clubdata_playerswantingbigclubtransfer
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

	public Dictionary<int, DateTime> g_clubdata_lastloandate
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

	public Dictionary<int, ManagedRatingList> g_PlayerData_ManagedRating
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

	public Dictionary<int, ManagedAttributesList> g_PlayerData_ManagedAttributes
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

	public FacilityManager FacilityManager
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

	public Dictionary<int, Scout> g_Scouts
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

	public List<ScoutSearch> g_ScoutingSearch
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

	public ScoutSearch g_lastScoutSearch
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

	public List<int> g_lastScoutCountries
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

	public Dictionary<int, ScoutedAttributesPlayer> g_PlayersScouted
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

	public TrainingDrillManager g_trainingDrillManager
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

	public TrainingManager g_trainingManager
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

	public YouthManager g_youthManager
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

	public TasklistManager g_taskListManager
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

	public Dictionary<int, Staff> g_staffdata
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

	public int g_staffdata_nextstaffid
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

	public List<int> staffCreationQueue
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

	public List<TransferBid> g_stafftransferbids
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

	public Dictionary<int, ArrayInt> g_staffdata_attributes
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

	public Dictionary<int, double> g_playersExpectedGames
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

	public bool g_vipPackage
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

	public string g_vipCountryCode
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

	public int g_vip_respawnid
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

	public string g_vip_respawn_firstname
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

	public string g_vip_respawn_lastname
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

	private string googleServerAuthCode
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

	public string iosCode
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

	private string steamCode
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

	private string facebookCode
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

	private int platformType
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

	private string platformID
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

	private string steamId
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

	private string facebookId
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

	public PushNotifications pushNotifications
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

	public string facebookName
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

	public float fbCurrencyOffset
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

	public float fbUsdExchange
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

	public float fbUsdExchangeInverse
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

	public string fbUserCurrency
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

	public int matchAdvertType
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

	public int matchAdvertLength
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

	public int matchAdsToRequest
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

	public string[] selfHostedAdvertURLs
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

	public int percentageOfMatchesToShowOurAds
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

	public string CustomerCountryCode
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

	public string CustomerLang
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

	public PlayerRespawnProfile g_player_respawnprofile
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

	public List<EngineQuick_TmStats> g_eq_tmstats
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

	public DateTime g_fixtureTime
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

	public int g_boardConfidencePercentage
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

	public ManagedClub[] managedClub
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

	public ManagedClubProfile ManagedClubProfile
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

	public short g_startClubID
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

	public int g_startLeagueID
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

	public int g_clubRating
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

	public static bool drawUnmanagedStadium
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

	public bool matchReportVisible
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

	public bool showLevelUpModalOnContinue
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

	public bool showRateAppModalOnContinue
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

	public bool showRewardModal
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

	public bool alwaysAppStore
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

	public bool maintenenceMode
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

	public bool hasShownUpcomingMaintenence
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

	public bool usePremLogos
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

	public bool EndOfSeasonScreen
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

	public JobApplicationManager jobApplicationManager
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

	public DateTime BalanceSheetTime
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

	public int NumUnreadSupportMsgs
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

	public int infoDate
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

	public PackState freePackState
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

	public AchievementsTracker achievementsTracker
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

	public PlayerConcernsScheduler playerConcernsScheduler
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

	public MatchdayBoost matchdayBoost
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

	public int ManagerPoints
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

	public static bool saveError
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

	public static bool isOutOfMemoryError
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

	public static string latestVersion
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

	public static bool enableInHouseInterstitial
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

	public static bool SaveNextContinue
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

	public static bool ShowOffineText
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

	public static bool checkForAutoDownload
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

	public static bool isBackupAfterSwitchAccount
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

	public static string loginResultString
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

	public bool hasSetSession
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

	public int NumGamesPlayedThisSave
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

	public int NumSeasonsPlayedThisSave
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

	public int NumTimesPromotedThisSave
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

	public int NumTimesRelegatedThisSave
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

	public int NumLeaguesWonThisSave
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

	public int NumCupsWonThisSave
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

	public string QuickSDKUsername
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

	public string QuickSDKUid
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

	public string QuickSDKToken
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

	public int ManagerLevel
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

	private int clubPoints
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

	public static SFOnlineUser sfUser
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

	public bool restartAppOneSDK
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

	public ManagedClub CurrentManagedClub
	{
		get
		{
			throw null;
		}
	}

	public short CurrentManagedClubId
	{
		get
		{
			throw null;
		}
	}

	public int ClubPoints
	{
		get
		{
			throw null;
		}
	}

	public ShopPricesData shopPricesData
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

	public FacebookRewardData freePackData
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

	public FacebookInviteData inviteData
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

	private string wanCMSLoginSign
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

	private string wanCMSLogintime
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

	private string tencentUsername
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

	private string tencentToken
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

	private string tencentUserid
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

	public static string GameName
	{
		get
		{
			throw null;
		}
	}

	public bool IsGermanUser
	{
		get
		{
			throw null;
		}
	}

	public IEnumerator Continue()
	{
		throw null;
	}

	public IEnumerator DelayLoadingScreen()
	{
		throw null;
	}

	public void HideLoadingScreenInfo()
	{
		throw null;
	}

	public IEnumerator DrawToolTip()
	{
		throw null;
	}

	private string toolTipText(int toolTips)
	{
		throw null;
	}

	private bool Continue_DebugTransfers(int hourOfDay)
	{
		throw null;
	}

	public void isFacebookConnectFreePackAvailable()
	{
		throw null;
	}

	public void SetFacebookFreePackUnlocked()
	{
		throw null;
	}

	public void SetFacebookConnectFreePackClaimed()
	{
		throw null;
	}

	public bool HasEverConnectedFacebook()
	{
		throw null;
	}

	public void SetConnectedFacebook()
	{
		throw null;
	}

	public void AddVIP(GameObject source)
	{
		throw null;
	}

	public void Start()
	{
		throw null;
	}

	public void GameStart()
	{
		throw null;
	}

	public void InitGame()
	{
		throw null;
	}

	public void StartGameServerLogicUpdate()
	{
		throw null;
	}

	private IEnumerator delayedShowMaintenenceModal()
	{
		throw null;
	}

	public IEnumerator UnloadUnusedAssets()
	{
		throw null;
	}

	public AwardsContainerList Goal50Awards(string seasonid)
	{
		throw null;
	}

	public AwardsContainerList NxGnU19Awards(string seasonid)
	{
		throw null;
	}

	public AwardsContainer GetLeagueSeasonAward(AwardType awardType, string seasonId, int leagueDataId)
	{
		throw null;
	}

	private void CheckForTicketPriceError()
	{
		throw null;
	}

	private IEnumerator WaitForInitialResponse()
	{
		throw null;
	}

	private IEnumerator WaitAndShowChangeNameModal(float waitTime, bool startGame)
	{
		throw null;
	}

	private IEnumerator WaitAndShowTermsModal(float waitTime)
	{
		throw null;
	}

	private IEnumerator WaitAndShowChinaAndroidStartModal(float waitTime)
	{
		throw null;
	}

	public void InitialiseInAppPurchasing()
	{
		throw null;
	}

	public void UnityToAndroid(string functionName)
	{
		throw null;
	}

	public void UnityToAndroid(string functionName, string jsonParameter)
	{
		throw null;
	}

	public bool IsNewUser()
	{
		throw null;
	}

	public void StartBackendSyncCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void BetaIssuesCallback(WWW response)
	{
		throw null;
	}

	public void doOnesdkExit()
	{
		throw null;
	}

	private void doOnesdkLogin()
	{
		throw null;
	}

	public void doOnesdkLogout()
	{
		throw null;
	}

	public void setOnesdknRoleData(int customerID, string userName, int balance, string clanName)
	{
		throw null;
	}

	public void onesdkCharge(string code)
	{
		throw null;
	}

	private void onesdkPaymentCallback(string result)
	{
		throw null;
	}

	private void ExitResult(string result)
	{
		throw null;
	}

	private void LoginResult(string result)
	{
		throw null;
	}

	public void LoginResultAction()
	{
		throw null;
	}

	public void ProcessQuickSDKLogin(string username, string uid, string token)
	{
		throw null;
	}

	public void CreateQuickSDKRole(int customerId, string username, int balance, string partyName)
	{
		throw null;
	}

	public void ResetOnesSDKApp()
	{
		throw null;
	}

	private IEnumerator ChangeScene(string sceneName)
	{
		throw null;
	}

	public void RestartApp()
	{
		throw null;
	}

	private IEnumerator LoadBackToMainScene()
	{
		throw null;
	}

	public void WanCMSLogin()
	{
		throw null;
	}

	public void WanCMSLoginFail(string failResult)
	{
		throw null;
	}

	public float GetShopPriceData(string id)
	{
		throw null;
	}

	public string GetShopItemName(string id, int price = 0)
	{
		throw null;
	}

	public void WanCMSPaymentInitAndroid(string code)
	{
		throw null;
	}

	public void WanCMSPaymentInit(string name)
	{
		throw null;
	}

	public void Awake()
	{
		throw null;
	}

	public static Game GetInstance()
	{
		throw null;
	}

	public bool IsStartingNewSavesBlocked()
	{
		throw null;
	}

	public bool IsLoadingSavesBlocked()
	{
		throw null;
	}

	public IEnumerator Init(short managedClubID)
	{
		throw null;
	}

	public IEnumerator Init(short managedClubId, int seed, bool gameLoading)
	{
		throw null;
	}

	private void createStartGameScoutReports()
	{
		throw null;
	}

	private void InitialiseTrackingVariables()
	{
		throw null;
	}

	private void TrackNewGameEvent(short managedClubId)
	{
		throw null;
	}

	private void InitRGYBCodes()
	{
		throw null;
	}

	public void TakeJobOffer(short managedClubDataId, short oldClubID)
	{
		throw null;
	}

	public static void MoveManager(int managerID, short clubID)
	{
		throw null;
	}

	public static bool Validator(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		throw null;
	}

	private void ClearStaticData()
	{
		throw null;
	}

	public bool ProcessManagerSacking()
	{
		throw null;
	}

	public int CalculateBoardExpectations(DateTime thedate)
	{
		throw null;
	}

	public static ManagedClub GetCurrentUserClub(int currUser)
	{
		throw null;
	}

	public static short GetCurrentUserClubID()
	{
		throw null;
	}

	public static int GetCurrentUserClubAssociation()
	{
		throw null;
	}

	public List<int> GetAllContinents()
	{
		throw null;
	}

	public List<int> GetCountriesFromContinent(int continentid)
	{
		throw null;
	}

	public void ScheduleMessage(object[] msgTypeAndParams, DateTime date)
	{
		throw null;
	}

	public List<FirstFixtureDetails> GetImportantFixtures(int clubid)
	{
		throw null;
	}

	public List<FirstFixtureDetails> GetFriendlyFixtures(int clubID)
	{
		throw null;
	}

	public List<int> getLeagueIDsForAssoc(int associd)
	{
		throw null;
	}

	public void sendScheduledMessages()
	{
		throw null;
	}

	public void sendUserProgressMessage()
	{
		throw null;
	}

	public void BringSeasonsUpToDate()
	{
		throw null;
	}

	private void TrackSeasonCompleteEvent()
	{
		throw null;
	}

	public void ProcessMonthsRetirementsAndRespawns(int currentMonth)
	{
		throw null;
	}

	public List<NextFixtureInfo> GetNextThisWeeksFixtures(short clubid, int? comptype = null)
	{
		throw null;
	}

	public List<NextFixtureInfo> GetNextFixtureMultiple(int amount, short clubid)
	{
		throw null;
	}

	public List<NextFixtureInfo> GetNextFixtureMultiple(int amount, short clubid, int? comptype)
	{
		throw null;
	}

	public NextFixtureInfo GetNextFixture(short clubid, int? comptype = null)
	{
		throw null;
	}

	public NextFixtureInfo GetLastFixture(short clubid, int? comptype = null)
	{
		throw null;
	}

	public void SetStartDate(int LeagueDataID)
	{
		throw null;
	}

	public static void ReInitialiseCups(List<int> assocsToInitialise)
	{
		throw null;
	}

	public static bool ReInitialiseContinentalCompetitions(DateTime currentdate, int currentMonth)
	{
		throw null;
	}

	private static void _DebugMatchDayMoraleChange(int playerId, bool isAvailable, int moraleChange, bool isTopPlayer, bool isBigMatch, Constants.MatchOutcome outcome, int performance, int matchEventMorale)
	{
		throw null;
	}

	public static Fixture ClubHasUnplayedMatchToday(int clubid)
	{
		throw null;
	}

	public static Fixture ClubHasUnplayedMatchOnDate(int clubid, DateTime thedate)
	{
		throw null;
	}

	public static Fixture AssociationHasUnplayedMatchToday(DateTime thedate)
	{
		throw null;
	}

	public static bool AssociationHasUnplayedMatch(int associd)
	{
		throw null;
	}

	public static bool AssociationHasUnplayedMatch(int associd, DateTime thedate)
	{
		throw null;
	}

	public static bool AssociationHasUnplayedMatch(int associd, DateTime thedate, bool? includeContinentalComps)
	{
		throw null;
	}

	public DateTime getLastLoanDate(int id)
	{
		throw null;
	}

	private List<int> calculatePointsForManagerAward(int club1Rating, int club2Rating, int club1Score, int club2Score)
	{
		throw null;
	}

	private DateTime getTeamAwardMinDate(bool isSeason)
	{
		throw null;
	}

	public Color getColourForText(float Value)
	{
		throw null;
	}

	public Color getColourForFitnessText(float Value)
	{
		throw null;
	}

	public double getIncome()
	{
		throw null;
	}

	public double getWeekIncome()
	{
		throw null;
	}

	public void SetClubPoints(int points)
	{
		throw null;
	}

	private IEnumerator ShowXPToastAfterMatch(ManagerPointAward award)
	{
		throw null;
	}

	public float GetCashAmount(long cashAmount)
	{
		throw null;
	}

	public void ResumeGameAfterMatch()
	{
		throw null;
	}

	private void TrackMatchCompleteEvent()
	{
		throw null;
	}

	public IEnumerator setupScreenAftermatch()
	{
		throw null;
	}

	public int playerDataIDToIndex(int playerDataID)
	{
		throw null;
	}

	public void SquadHealthCheck()
	{
		throw null;
	}

	public void SeasonLogHealthCheck()
	{
		throw null;
	}

	public static void CheckManagedClubPlayers()
	{
		throw null;
	}

	public static void LogConsole(string log)
	{
		throw null;
	}

	public static void LogEvent(eNotifyableEvent WhichEvent)
	{
		throw null;
	}

	public void trackPlayerTransfer(int playerID, short clubToID, short clubFromID, int value, short managedClubId)
	{
		throw null;
	}

	public static bool CanHaveSpecialOffer()
	{
		throw null;
	}

	public Game()
	{
		throw null;
	}

	static Game()
	{
		throw null;
	}
}

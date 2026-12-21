using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
	public enum SocialMedia
	{
		facebook,
		instagram,
		forum,
		youtube,
		twitter,
		games,
		wiki
	}

	public enum ShopScreenOption
	{
		ShopScreenGroup,
		ShopModal,
		ShopModalScroll,
		ShopScreenScroll
	}

	private sealed class _003CPollForSaveError_003Ed__179 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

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

		public _003CPollForSaveError_003Ed__179(int _003C_003E1__state)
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

	private sealed class _003CResizeDesktopScreen_003Ed__185 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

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

		public _003CResizeDesktopScreen_003Ed__185(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass193_0
	{
		public Button continueBtn;

		public UI _003C_003E4__this;

		public _003C_003Ec__DisplayClass193_0()
		{
			throw null;
		}

		internal void _003CAddOverlayOnclicks_003Eb__0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__193_2;

		public static UnityAction _003C_003E9__246_0;

		public static UnityAction _003C_003E9__246_1;

		public static UnityAction _003C_003E9__246_2;

		public static UnityAction _003C_003E9__246_3;

		public static UnityAction _003C_003E9__246_4;

		public static Action _003C_003E9__266_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CAddOverlayOnclicks_003Eb__193_2()
		{
			throw null;
		}

		internal void _003CCreateScreen_003Eb__246_0()
		{
			throw null;
		}

		internal void _003CCreateScreen_003Eb__246_1()
		{
			throw null;
		}

		internal void _003CCreateScreen_003Eb__246_2()
		{
			throw null;
		}

		internal void _003CCreateScreen_003Eb__246_3()
		{
			throw null;
		}

		internal void _003CCreateScreen_003Eb__246_4()
		{
			throw null;
		}

		internal void _003CClubTakeoverCallBack_003Eb__266_0()
		{
			throw null;
		}
	}

	private sealed class _003CFixTopBarAfterAccountSwitch_003Ed__194 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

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

		public _003CFixTopBarAfterAccountSwitch_003Ed__194(int _003C_003E1__state)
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

	private sealed class _003C_003Ec__DisplayClass195_0
	{
		public UI _003C_003E4__this;

		public Button continueBtn;

		public _003C_003Ec__DisplayClass195_0()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__0()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__1()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__2()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__3()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__4()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__5()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__6()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__7()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__8()
		{
			throw null;
		}

		internal void _003CDesktopAddOverlayOnclicks_003Eb__9()
		{
			throw null;
		}
	}

	private sealed class _003CShowHideSidebar_003Ed__196 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

		private GameObject _003CmenuBar_003E5__2;

		private Vector3 _003CcurrentPos_003E5__3;

		private Vector3 _003CnewPos_003E5__4;

		private float _003Ctime_003E5__5;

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

		public _003CShowHideSidebar_003Ed__196(int _003C_003E1__state)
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

	private sealed class _003CSlideScreenTransition_003Ed__197 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

		public GameObject screenEntering;

		public int screenID;

		private Vector3 _003CcurrentPos_003E5__2;

		private Vector3 _003CstartPos_003E5__3;

		private float _003Ctime_003E5__4;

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

		public _003CSlideScreenTransition_003Ed__197(int _003C_003E1__state)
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

	private sealed class _003CContinueButtonClick_003Ed__203 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

		public Button continueButton;

		public Button secondaryButton;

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

		public _003CContinueButtonClick_003Ed__203(int _003C_003E1__state)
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

	private sealed class _003CChangeScene_003Ed__206 : IEnumerator<object>, IEnumerator, IDisposable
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

		public _003CChangeScene_003Ed__206(int _003C_003E1__state)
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

	private sealed class _003CNewChallengeCoroutine_003Ed__223 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

		public bool checkDataPackAge;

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

		public _003CNewChallengeCoroutine_003Ed__223(int _003C_003E1__state)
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

	private sealed class _003CNewGameCoroutine_003Ed__224 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

		public bool checkDataPackAge;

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

		public _003CNewGameCoroutine_003Ed__224(int _003C_003E1__state)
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

	private sealed class _003CLoadCompletedChallenge_003Ed__225 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

		public int slotID;

		private GameObject _003CloadingPanel_003E5__2;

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

		public _003CLoadCompletedChallenge_003Ed__225(int _003C_003E1__state)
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

	private sealed class _003CLoadSaveGameButtonClickHandler_003Ed__226 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UI _003C_003E4__this;

		public int slotID;

		private GameObject _003CloadingPanel_003E5__2;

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

		public _003CLoadSaveGameButtonClickHandler_003Ed__226(int _003C_003E1__state)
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

	private sealed class _003CChangeScreenSizeForDesktop_003Ed__252 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject loadedObject;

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

		public _003CChangeScreenSizeForDesktop_003Ed__252(int _003C_003E1__state)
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

	private sealed class _003CSlideScreen_003Ed__262 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject screen;

		private Vector3 _003CorginalPos_003E5__2;

		private Vector3 _003CnewPos_003E5__3;

		private float _003Ctime_003E5__4;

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

		public _003CSlideScreen_003Ed__262(int _003C_003E1__state)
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

	[StructLayout(3)]
	private struct _003CFetchFireBaseCheckForChanges_003Ed__268 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		public UI _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(3)]
	private struct _003CReFetchFireBaseData_003Ed__270 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static bool isFirstDraw;

	public int g_currentscreen;

	public InboxScreen inboxScreen;

	public WorldNewsScreen worldNewsScreen;

	public Squad squadScreen;

	public BoardScreen boardScreen;

	public ClubPickerScreen clubPickerScreen;

	public ClubWorldScreen clubWorldScreen;

	private ScreenGroupHorizontal homeScreenGroup;

	private ScreenGroupHorizontal squadScreenGroup;

	private ScreenGroupHorizontal managerScreenGroup;

	private ScreenGroupHorizontal financeScreenGroup;

	private ScreenGroupHorizontal tacticsScreenGroup;

	private ScreenGroupHorizontal youthScreenGroup;

	private ScreenGroupHorizontal scoutScreenGroup;

	private ScreenGroupHorizontal trainingScreenGroup;

	private ScreenGroupHorizontal transfersScreenGroup;

	private ScreenGroupHorizontal clubzoneScreenGroup;

	private ScreenGroupHorizontal leagueScreenGroup;

	private ScreenGroupHorizontal domesticcupsScreenGroup;

	private ScreenGroupHorizontal continentalcupsScreenGroup;

	private ScreenGroupHorizontal shopScreenGroup;

	private ScreenGroupHorizontal scheduleScreenGroup;

	private ScreenGroupHorizontal searchesScreenGroup;

	private KeyValuePair<bool, Constants.eScreenGroup> screenGroupLookup;

	private bool showingNewGroup;

	public OverviewScreen overviewScreen;

	public OverviewScreen unmanagedOverviewScreen;

	public ScheduleScreen scheduleScreen;

	public TacticsScreen tacticsScreen;

	public ClubProfileScreen clubProfileScreen;

	public PlayerCompareScreen playerCompareScreen;

	public ManagerScreen managerScreen;

	public ClubSearchScreen searchScreen;

	public ClubSearchScreen playerTransfersSearchScreen;

	public SearchClubScreen searchClubScreen;

	public Squad unmanagedSquadScreen;

	public StadiumScreen unmanagedStadiumScreen;

	public ScheduleScreen unmanagedScheduleScreen;

	public ClubTransfersScreen unmanagedTransfersScreen;

	public FinanceScreen financeScreen;

	public MatchdayResultsFixturesScreen matchdayResultsFixturesScreen;

	public TrainingScreen trainingScreen;

	public ClubListScreen clubListScreen;

	public MatchPreviewScreen matchPreviewScreen;

	public MatchReportScreen matchReportScreen;

	public ScheduleDebugScreen scheduleDebugScreen;

	public CupDrawScreen cupDrawScreen;

	public ClubTransfersScreen clubTransfersScreen;

	public ClubSearchScreen transferPlayerSearchScreen;

	public WorldTransfersScreen worldTransfersScreen;

	public StadiumScreen stadiumScreen;

	public ShopScreen shopScreen;

	public FacilitiesOverviewScreen facilitiesOverviewScreen;

	public Facilities3D facilities3D;

	public TransferScreen transferScreen;

	public ChallengeSelectScreen ChallengeSelectScreen;

	public ChallengeScreen ChallengeScreen;

	public Coroutine clubContinueImage;

	public bool inGame;

	public GameObject overlayCanvas;

	private Vector3 overlayCanvasPosition;

	public GameObject gameCanvas;

	public Canvas gameCanvasRef;

	private Vector3 gameCanvasPosition;

	private Vector3 gameCanvasScale;

	private Vector3 gameCanvasEuler;

	public GameObject backgroundCanvas;

	private Vector3 backgroundCanvasPosition;

	private bool facilityMode;

	public bool facilityCameraNeedsResetting;

	public GameObject background;

	public GameObject screenHolder;

	public GameObject topBar;

	private GameObject modalController;

	private static UI instance;

	private Toast toast;

	private Toast saveToast;

	private Toast musicToast;

	private Toast challengeToast;

	private GameObject ClubBtn;

	private GameObject CompetitionsBtn;

	private GameObject SearchBtn;

	private GameObject TransfersBtn;

	private GameObject ShopBtn;

	public static Dictionary<int, GameObject> screens;

	private bool menuShown;

	public bool mainMenuMoving;

	private bool screenMoving;

	private GameObject movingScreen;

	public bool backBtnPressed;

	private Dictionary<int, Vector3> screenStartPos;

	public Dictionary<int, Sprite> countryFlagImages;

	private short oppClubID;

	public Sprite arrow1;

	public Sprite arrow2;

	public Sprite arrow3;

	public Sprite arrow4;

	public Sprite arrow5;

	public Sprite arrow6;

	public Sprite arrow7;

	public Sprite arrow8;

	public Sprite arrow9;

	public Sprite arrow10;

	public Sprite arrowNeutral;

	public Sprite StarOn;

	public Sprite StarOff;

	public Sprite StarHalf;

	public Sprite FitnessBoost;

	public Sprite MoraleBoost;

	public Sprite HealBoost;

	public Sprite SuspensionBoost;

	public GameObject pointsToken;

	private bool topBarManagerPointsIncreasing;

	private int addedManagerPoints;

	private bool loadingUI;

	private GameObject settingsBlob;

	private GameObject helpBlob;

	public bool firstTacticsScreen;

	public bool firstHomeScreen;

	public bool firstClubScreen;

	public bool firstFacilitiesScreen;

	public bool firstShopScreen;

	private GameObject clubTabs;

	private GameObject oppClubTabs;

	private GameObject facilitiesTab;

	private GameObject competitionTabs;

	private GameObject transfersTabs;

	private GameObject searchTabs;

	private GameObject communityTabs;

	private GameObject shopTabs;

	private GameObject settingsTabs;

	private GameObject squadTab;

	private GameObject tacticsTab;

	private GameObject scheduleTab;

	private GameObject clubTransferTab;

	private GameObject financeTab;

	private GameObject managerTab;

	public GameObject facilities3DPrefab;

	private int _newsFeedCount;

	private List<int> DesktopScreensToExcludeFromResize;

	private float worldToPixelRatio;

	public bool isUltraThinScreen;

	public bool isIPhoneX;

	private const float IPHONE_X_WIDTH = 2160f;

	public float screenMargin;

	private float desktopScreenWidth;

	private float desktopScreenHeight;

	private bool desktopResizeStarted;

	public bool isSecondBarHoverShowing;

	public bool isBackBtnPressed;

	public bool instantMatchMode;

	private Vector2 screenReferenceResolution;

	private int debugToolsKeyRequired;

	private int debugToolsKeyCount;

	public bool canSwipeScreen;

	public bool TopBarVisable;

	public int lastUsedScreenID;

	public object lastUsedScreenOpts;

	public ScreenGroupHorizontal YouthScreenGroup
	{
		get
		{
			throw null;
		}
	}

	public ScreenGroupHorizontal ScoutScreenGroup
	{
		get
		{
			throw null;
		}
	}

	public ScreenGroupHorizontal TrainingScreenGroup
	{
		get
		{
			throw null;
		}
	}

	public ScreenGroupHorizontal ClubzoneScreenGroup
	{
		get
		{
			throw null;
		}
	}

	public bool FacilityMode
	{
		get
		{
			throw null;
		}
	}

	public short OppClubID
	{
		get
		{
			throw null;
		}
	}

	public float WorldToPixelRatio
	{
		get
		{
			throw null;
		}
	}

	public Vector2 ScreenReferenceResolution
	{
		get
		{
			throw null;
		}
	}

	public static event Action OnContinueClick
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public static void ContinueClick()
	{
		throw null;
	}

	public void ShowNormalModeBackground()
	{
		throw null;
	}

	public void SetupUI()
	{
		throw null;
	}

	public void SetupUIMatch()
	{
		throw null;
	}

	public void InitClubOverViewScreen()
	{
		throw null;
	}

	public void ClearScreens()
	{
		throw null;
	}

	private IEnumerator PollForSaveError()
	{
		throw null;
	}

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private IEnumerator ResizeDesktopScreen()
	{
		throw null;
	}

	public static UI GetInstance()
	{
		throw null;
	}

	private void HideInGameUI()
	{
		throw null;
	}

	public Sprite GetBoostSprite(string boost)
	{
		throw null;
	}

	public Sprite GetAttributeSprite(float attr)
	{
		throw null;
	}

	public void FillFacilityLevel(GameObject starContainer, int level)
	{
		throw null;
	}

	public Sprite GetMoralSprite(int morale)
	{
		throw null;
	}

	public Sprite GetConfidenceSprite(int confidence)
	{
		throw null;
	}

	private void AddOverlayOnclicks()
	{
		throw null;
	}

	private IEnumerator FixTopBarAfterAccountSwitch()
	{
		throw null;
	}

	private void DesktopAddOverlayOnclicks()
	{
		throw null;
	}

	private IEnumerator ShowHideSidebar()
	{
		throw null;
	}

	private IEnumerator SlideScreenTransition(GameObject screenEntering, int screenID)
	{
		throw null;
	}

	public bool CheckLastInStackScreenID(int screenID)
	{
		throw null;
	}

	public void AddToStack(int screenID)
	{
		throw null;
	}

	public void AddToStack(int screenID, object opts)
	{
		throw null;
	}

	public void ClearStack()
	{
		throw null;
	}

	public void RemoveFromStack(int index)
	{
		throw null;
	}

	public IEnumerator ContinueButtonClick(Button continueButton, Button secondaryButton = null)
	{
		throw null;
	}

	private void DoneContinuing(object result)
	{
		throw null;
	}

	public void UpdateLoadingSpinnerText()
	{
		throw null;
	}

	private IEnumerator ChangeScene(string sceneName)
	{
		throw null;
	}

	public void BackButton()
	{
		throw null;
	}

	private void BackButtonMainScene()
	{
		throw null;
	}

	public void ShowLoadGameBtn()
	{
		throw null;
	}

	public void SetCrazySportsLogoImages()
	{
		throw null;
	}

	public void CheckForCloudSaves()
	{
		throw null;
	}

	public void SetNewsFeedTime()
	{
		throw null;
	}

	private void NewsFeedTimerCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void UpdateSplashScreenSettingsBlob()
	{
		throw null;
	}

	public void UpdateNewsFeedBlob()
	{
		throw null;
	}

	private void ShowClubPickerLoadingPanel()
	{
		throw null;
	}

	private string GetSaveFileVersionType(int recentSaveID)
	{
		throw null;
	}

	public void openSocialMedia(SocialMedia selectedMedia)
	{
		throw null;
	}

	public static string GetWikiLanguageCodeFromSystemLanguage(string systemLanguage)
	{
		throw null;
	}

	public void ShowLoadGameButton()
	{
		throw null;
	}

	public void StartNewGameRoutinesFromModalController()
	{
		throw null;
	}

	public void StartNewChallengeRoutinesFromModalController()
	{
		throw null;
	}

	public IEnumerator NewChallengeCoroutine(bool checkDataPackAge = true)
	{
		throw null;
	}

	public IEnumerator NewGameCoroutine(bool checkDataPackAge = true)
	{
		throw null;
	}

	public IEnumerator LoadCompletedChallenge(int slotID)
	{
		throw null;
	}

	public IEnumerator LoadSaveGameButtonClickHandler(int slotID)
	{
		throw null;
	}

	public void ShowGenericLoading(string specificText = null)
	{
		throw null;
	}

	public void HideGenericLoading()
	{
		throw null;
	}

	public void ShowNoConnectionOnFirstAppLaunch()
	{
		throw null;
	}

	public static void SetLoadingScreenStatus(string text, float progress = 0f)
	{
		throw null;
	}

	private void DoneLoading(object result)
	{
		throw null;
	}

	public void setInGame(bool set)
	{
		throw null;
	}

	public void DrawInGameUI()
	{
		throw null;
	}

	public void FacilitiesTopBar(bool show = false)
	{
		throw null;
	}

	public void UpdateTopBar()
	{
		throw null;
	}

	public void UpdateClubPointsBlobs()
	{
		throw null;
	}

	public void UpdateFacilitiesBlobs()
	{
		throw null;
	}

	public void UpdateFacilitiesSideBarBlobs()
	{
		throw null;
	}

	public bool IsFacilityScreen(int screenID)
	{
		throw null;
	}

	public FacilitySection.Type GetFacilityScreenType(int screenID)
	{
		throw null;
	}

	public void UpdateCountBlob(GameObject messageBlob, int count)
	{
		throw null;
	}

	public GameObject LoadScreenFromResources(ref GameObject obj, string screenName, bool sideBarIndented = false)
	{
		throw null;
	}

	public GameObject LoadScreenFromResources(ref GameObject obj, string screenName, string path, bool sideBarIndented = false)
	{
		throw null;
	}

	private static Hash128 GetHash128(string path)
	{
		throw null;
	}

	public void CreateScreen(int screenID)
	{
		throw null;
	}

	private void SetOrInitFacilitiesMap(int screenID)
	{
		throw null;
	}

	public void ResetManagerScreen()
	{
		throw null;
	}

	public void ResetClubPickerScreen()
	{
		throw null;
	}

	public void ResetFacilities3DPrefab()
	{
		throw null;
	}

	private IEnumerator ChangeScreenSizeForDesktop(GameObject loadedObject)
	{
		throw null;
	}

	public void CheckForAndCreateScreenIfNeeded(int screenID)
	{
		throw null;
	}

	private ResourceRequest LoadScreenIntoMemory(string objectName)
	{
		throw null;
	}

	public void CreateOverlayElement(Constants.OverlayElement ID)
	{
		throw null;
	}

	public void CheckForOverlayElement(Constants.OverlayElement ID)
	{
		throw null;
	}

	public void ChangeScreen(int screenID)
	{
		throw null;
	}

	public void ChangeScreen(int screenID, object opts, bool forceRedraw = false)
	{
		throw null;
	}

	public void ResetGameCanvasAndCamera()
	{
		throw null;
	}

	public IEnumerator SlideScreen(GameObject screen)
	{
		throw null;
	}

	public void ReadMessage(int messageId)
	{
		throw null;
	}

	public void ShowPlayerPage(int playerID)
	{
		throw null;
	}

	public void DrawClubScreen(short clubID)
	{
		throw null;
	}

	public void ClubTakeoverCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public void ClearAllScreens()
	{
		throw null;
	}

	private Task<bool> FetchFireBaseCheckForChanges()
	{
		throw null;
	}

	private void ScreenRedrawChecker()
	{
		throw null;
	}

	private void ReFetchFireBaseData()
	{
		throw null;
	}

	public void ScreenSpecifics(int screenID, object opts, bool forceRedraw = false)
	{
		throw null;
	}

	public void OverlaySpecifics(int screenID, int clubID = 0)
	{
		throw null;
	}

	public bool IsOppositionClubScreen(int screenID)
	{
		throw null;
	}

	public void hideScreens()
	{
		throw null;
	}

	public Toast getToast()
	{
		throw null;
	}

	public Toast getSaveToast()
	{
		throw null;
	}

	public Toast getMusicToast()
	{
		throw null;
	}

	public Toast getChallengeToast()
	{
		throw null;
	}

	public static void resetDictionaries()
	{
		throw null;
	}

	public static void ScrollToTop(RectTransform rectTransform, bool y = true, float pos = -100000f)
	{
		throw null;
	}

	public void DrawManagerFlying(GameObject source)
	{
		throw null;
	}

	public void DrawCashFlying(GameObject source)
	{
		throw null;
	}

	public void DrawSuspensionBoostFlying(GameObject source, bool isShop)
	{
		throw null;
	}

	public void DrawMoraleBoostFlying(GameObject source, bool isShop)
	{
		throw null;
	}

	public void DrawInjuryBoostFlying(GameObject source, bool isShop)
	{
		throw null;
	}

	public void DrawFitnessBoostFlying(GameObject source, bool isShop)
	{
		throw null;
	}

	public void DrawCreditsFlying(GameObject source)
	{
		throw null;
	}

	public void DrawVIPFlying(GameObject source)
	{
		throw null;
	}

	public void DrawTokensFlying(GameObject source)
	{
		throw null;
	}

	public void ChangeCompMenuToMatchCountry(int countryID, int leagueID)
	{
		throw null;
	}

	public UI()
	{
		throw null;
	}

	static UI()
	{
		throw null;
	}

	private void _003CAddOverlayOnclicks_003Eb__193_1()
	{
		throw null;
	}

	private void _003CShowNoConnectionOnFirstAppLaunch_003Eb__229_0()
	{
		throw null;
	}
}

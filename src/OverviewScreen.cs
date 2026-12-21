using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class OverviewScreen : MonoBehaviour
{
	private enum FacilitiesView
	{
		Training,
		Stadium,
		Scout,
		youth
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__40_0;

		public static UnityAction _003C_003E9__40_1;

		public static UnityAction _003C_003E9__40_2;

		public static UnityAction _003C_003E9__40_3;

		public static UnityAction _003C_003E9__40_4;

		public static UnityAction _003C_003E9__40_5;

		public static UnityAction _003C_003E9__40_6;

		public static UnityAction _003C_003E9__40_7;

		public static UnityAction _003C_003E9__40_8;

		public static UnityAction _003C_003E9__40_9;

		public static UnityAction _003C_003E9__42_0;

		public static UnityAction _003C_003E9__42_1;

		public static UnityAction _003C_003E9__42_3;

		public static UnityAction _003C_003E9__46_0;

		public static UnityAction _003C_003E9__53_0;

		public static UnityAction _003C_003E9__54_0;

		public static UnityAction _003C_003E9__54_1;

		public static UnityAction _003C_003E9__60_0;

		public static UnityAction _003C_003E9__60_1;

		public static UnityAction _003C_003E9__60_2;

		public static UnityAction _003C_003E9__71_0;

		public static UnityAction _003C_003E9__71_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_0()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_1()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_2()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_3()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_4()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_5()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_6()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_7()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_8()
		{
			throw null;
		}

		internal void _003CInitOverviewScreen_003Eb__40_9()
		{
			throw null;
		}

		internal void _003CDrawRewardSection_003Eb__42_0()
		{
			throw null;
		}

		internal void _003CDrawRewardSection_003Eb__42_1()
		{
			throw null;
		}

		internal void _003CDrawRewardSection_003Eb__42_3()
		{
			throw null;
		}

		internal void _003CDrawSpotlight_003Eb__46_0()
		{
			throw null;
		}

		internal void _003CDrawUpcomingFixturesCalendar_003Eb__53_0()
		{
			throw null;
		}

		internal void _003CDrawFacilities_003Eb__54_0()
		{
			throw null;
		}

		internal void _003CDrawFacilities_003Eb__54_1()
		{
			throw null;
		}

		internal void _003CChangeFreePackState_003Eb__60_0()
		{
			throw null;
		}

		internal void _003CChangeFreePackState_003Eb__60_1()
		{
			throw null;
		}

		internal void _003CChangeFreePackState_003Eb__60_2()
		{
			throw null;
		}

		internal void _003CDrawLeagueTable_003Eb__71_0()
		{
			throw null;
		}

		internal void _003CDrawLeagueTable_003Eb__71_1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass42_0
	{
		public Transform shopOffer;

		public _003C_003Ec__DisplayClass42_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass42_1
	{
		public string offerType;

		public _003C_003Ec__DisplayClass42_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass42_1()
		{
			throw null;
		}

		internal void _003CDrawRewardSection_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public short opponentID;

		public _003C_003Ec__DisplayClass50_0()
		{
			throw null;
		}

		internal void _003CDrawNextFixture_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public short winnerClubId;

		public _003C_003Ec__DisplayClass51_0()
		{
			throw null;
		}

		internal void _003CDrawEndSeasonPanel_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass52_0
	{
		public AwardsContainer award;

		public _003C_003Ec__DisplayClass52_0()
		{
			throw null;
		}

		internal void _003CPopulateEndSeasonAward_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public short oppClubID;

		public _003C_003Ec__DisplayClass53_0()
		{
			throw null;
		}

		internal void _003CDrawUpcomingFixturesCalendar_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_1
	{
		public short oppClubID;

		public _003C_003Ec__DisplayClass53_1()
		{
			throw null;
		}

		internal void _003CDrawUpcomingFixturesCalendar_003Eb__2()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass70_0
	{
		public int screenID;

		public _003C_003Ec__DisplayClass70_0()
		{
			throw null;
		}

		internal void _003CPopulateIndividualFacility_003Eb__0()
		{
			throw null;
		}
	}

	private Transform topPanel;

	private Transform bottomPanel;

	public Text spotlightBuyNow;

	public GameObject offerWall;

	public GameObject SpecialOffer;

	public Button spButton;

	public Text spCredits;

	public Text spCash;

	public Text spManagerXP;

	public Text spBoost;

	public Text spTimmer;

	public Sprite goldStarImg;

	public Sprite halfGoldStarImg;

	public Sprite noStarImg;

	private FixtureKitHelper fixtureKitHelper;

	private ShopScreen shopScreen;

	private float timeSinceLastTimerUpdate;

	private int PackID;

	public bool shopPackWasOpen;

	public GameObject FreePackVideo;

	public GameObject FreePackOpen;

	public GameObject FreePackClock;

	public GameObject FreePackOffline;

	private Button facebookBtn;

	private Button youtubeBtn;

	private Button instagramBtn;

	private Button twitterBtn;

	private short clubID;

	public bool spotlightWasRefreshed;

	public int cachedSpotlightSeed;

	private Text spotlightTimerText;

	private Text freePackTimerText;

	private FacilitiesView currentFacilityView;

	public void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	private void SetUpSpecialOffer()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	public void UpdateNewsFeedBlob()
	{
		throw null;
	}

	public void InitOverviewScreen()
	{
		throw null;
	}

	public void TranslateOverviewScreen()
	{
		throw null;
	}

	private void DrawRewardSection()
	{
		throw null;
	}

	private void SetClubID(short clubID)
	{
		throw null;
	}

	public void DrawOverviewScreen(short clubID = 0)
	{
		throw null;
	}

	private void ShowAutomaticModalIfRequired()
	{
		throw null;
	}

	private void DrawSpotlight()
	{
		throw null;
	}

	public void UpdateTasklist()
	{
		throw null;
	}

	public void DrawTopElements()
	{
		throw null;
	}

	private void DrawNextFixtureOrEndSeasonPanel()
	{
		throw null;
	}

	private void DrawNextFixture(NextFixtureInfo nextFixture, Transform nextFixturePanel)
	{
		throw null;
	}

	private void DrawEndSeasonPanel(Transform endSeasonPanel)
	{
		throw null;
	}

	private void PopulateEndSeasonAward(Transform awardBox, AwardType awardType, string seasonId)
	{
		throw null;
	}

	public void DrawUpcomingFixturesCalendar()
	{
		throw null;
	}

	public void DrawFacilities()
	{
		throw null;
	}

	public void DrawFreeCash(GameObject overviewScreen)
	{
		throw null;
	}

	private void InitialiseFacilitiesOnclicks()
	{
		throw null;
	}

	private void switchFacilitiesScreen(bool cycleRight)
	{
		throw null;
	}

	public void RewardAdPackBtnHandler(RewardVideoType rewardVideoType)
	{
		throw null;
	}

	public void UpdateFreePackCountDown()
	{
		throw null;
	}

	public void ChangeFreePackState(Game.PackState packState)
	{
		throw null;
	}

	private void UpdateFreePackClock()
	{
		throw null;
	}

	public void UpdateSpotlightCountdown()
	{
		throw null;
	}

	public void DrawTrainingView()
	{
		throw null;
	}

	public void DrawStadiumView()
	{
		throw null;
	}

	public void DrawYouthView()
	{
		throw null;
	}

	public void DrawScoutView()
	{
		throw null;
	}

	public void UpdateFacilityInfo()
	{
		throw null;
	}

	public void UpdateFacilityLevels()
	{
		throw null;
	}

	public void UpdateFacilitiesBlobs()
	{
		throw null;
	}

	private void PopulateIndividualFacility(GameObject container, int facilityID, int screenID)
	{
		throw null;
	}

	private void DrawLeagueTable()
	{
		throw null;
	}

	private GameObject drawLeagueRow(GameObject HelperRow, ChosenLeague league, short ClubID, int index, int pos)
	{
		throw null;
	}

	private void DrawPlayerStats()
	{
		throw null;
	}

	private void drawPlayerStatsRows(GameObject row, List<int> data)
	{
		throw null;
	}

	private void DrawCompetitions()
	{
		throw null;
	}

	private void DrawBoardConfidence()
	{
		throw null;
	}

	public OverviewScreen()
	{
		throw null;
	}

	private void _003CInitialiseFacilitiesOnclicks_003Eb__56_0()
	{
		throw null;
	}

	private void _003CInitialiseFacilitiesOnclicks_003Eb__56_1()
	{
		throw null;
	}
}

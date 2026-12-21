using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ShopScreen : MonoBehaviour
{
	public enum ScreenTypes
	{
		Front,
		Bundles,
		Spotlight,
		Boosts,
		Credits,
		Cash
	}

	public enum BoostTabs
	{
		Injury,
		Morale,
		Suspension,
		Fitness
	}

	public enum PlayerCardScreens
	{
		OVERVIEW_SCREEN_FRONT_SCREEN,
		MAIN_SHOP_PAGE,
		PLAYER_SHOP_SCREEN
	}

	private sealed class _003COnDrawActions_003Ed__335 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ShopScreen _003C_003E4__this;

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

		public _003COnDrawActions_003Ed__335(int _003C_003E1__state)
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

		public static UnityAction _003C_003E9__342_0;

		public static UnityAction _003C_003E9__342_3;

		public static UnityAction _003C_003E9__344_0;

		public static UnityAction _003C_003E9__344_1;

		public static UnityAction _003C_003E9__344_2;

		public static UnityAction _003C_003E9__344_3;

		public static UnityAction _003C_003E9__344_4;

		public static UnityAction _003C_003E9__344_5;

		public static UnityAction _003C_003E9__349_0;

		public static Comparison<int> _003C_003E9__359_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CChangeFreePackState_003Eb__342_0()
		{
			throw null;
		}

		internal void _003CChangeFreePackState_003Eb__342_3()
		{
			throw null;
		}

		internal void _003CShopOnClicks_003Eb__344_0()
		{
			throw null;
		}

		internal void _003CShopOnClicks_003Eb__344_1()
		{
			throw null;
		}

		internal void _003CShopOnClicks_003Eb__344_2()
		{
			throw null;
		}

		internal void _003CShopOnClicks_003Eb__344_3()
		{
			throw null;
		}

		internal void _003CShopOnClicks_003Eb__344_4()
		{
			throw null;
		}

		internal void _003CShopOnClicks_003Eb__344_5()
		{
			throw null;
		}

		internal void _003CShopScreensTextPriceAndTranslation_003Eb__349_0()
		{
			throw null;
		}

		internal int _003CGenerateSpotlightPlayers_003Eb__359_0(int a, int b)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass368_0
	{
		public int specialPlayerID;

		public int spotlightID1;

		public int spotlightID2;

		public int spotlightID3;

		public _003C_003Ec__DisplayClass368_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass368_1
	{
		public GameObject cameraLoc;

		public GameObject eventSysLoc;

		public _003C_003Ec__DisplayClass368_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass368_1()
		{
			throw null;
		}

		internal void _003CDrawPlayerCards_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawPlayerCards_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawPlayerCards_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawPlayerCards_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass369_0
	{
		public int specialPlayerID;

		public int spotlightID1;

		public int spotlightID2;

		public int spotlightID3;

		public _003C_003Ec__DisplayClass369_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass369_1
	{
		public GameObject cameraLoc;

		public GameObject eventSysLoc;

		public _003C_003Ec__DisplayClass369_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass369_1()
		{
			throw null;
		}

		internal void _003CDrawPlayerCardsYouth_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawPlayerCardsYouth_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawPlayerCardsYouth_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawPlayerCardsYouth_003Eb__3()
		{
			throw null;
		}
	}

	private sealed class _003CResetAllAnimatorsState_003Ed__376 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ShopScreen _003C_003E4__this;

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

		public _003CResetAllAnimatorsState_003Ed__376(int _003C_003E1__state)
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

	private const int MinSpotlightPoolSize = 40;

	private const int NumberOfSpotlightPlayers = 4;

	private const int SpotlightSpecialPlayerMinRating = 90;

	public int PackID;

	public GameObject bundlesContainer;

	public GameObject bundleItem1;

	public GameObject bundleItem2;

	public GameObject bundleItem3;

	public GameObject bundleItem4;

	public Button bundleConfirmBtn1;

	public Text bundleConfirmBtnText1;

	public Text bundleTitle1;

	public GameObject bundleOfferPanel1;

	public Text bundleCreditsText1;

	public Text bundleCashText1;

	public Text bundleBoost1;

	public Text bannerText1;

	public Button bundleConfirmBtn2;

	public Text bundleConfirmBtnText2;

	public Text bundleTitle2;

	public GameObject bundleOfferPanel2;

	public Text bundleCreditsText2;

	public Text bundleCashText2;

	public Text bundleBoost2;

	public Text bannerText2;

	public Button bundleConfirmBtn3;

	public Text bundleConfirmBtnText3;

	public Text bundleTitle3;

	public GameObject bundleOfferPanel3;

	public Text bundleCreditsText3;

	public Text bundleCashText3;

	public Text bundleBoost3;

	public Text bannerText3;

	public Button bundleConfirmBtn4;

	public Text bundleConfirmBtnText4;

	public Text bundleTitle4;

	public GameObject bundleOfferPanel4;

	public Text bundleCreditsText4;

	public Text bundleCashText4;

	public Text bundleBoost4;

	public Text bannerText4;

	public GameObject cashContainer;

	public Text cashButtonText1;

	public Text cashButtonText2;

	public Text cashButtonText3;

	public Text cashButtonText4;

	public Text cashButtonText5;

	public Text cashButtonText6;

	public Button cashBtnConfirm1;

	public Button cashBtnConfirm2;

	public Button cashBtnConfirm3;

	public Button cashBtnConfirm4;

	public Button cashBtnConfirm5;

	public Button cashBtnConfirm6;

	public Text cashConfirmBoxText1;

	public Text cashConfirmBoxText2;

	public Text cashConfirmBoxText3;

	public Text cashConfirmBoxText4;

	public Text cashConfirmBoxText5;

	public Text cashConfirmBoxText6;

	public Image cashConfirmImage1;

	public Image cashConfirmImage2;

	public Image cashConfirmImage3;

	public Image cashConfirmImage4;

	public Image cashConfirmImage5;

	public Image cashConfirmImage6;

	public Text cashAmount1;

	public Text cashAmount2;

	public Text cashAmount3;

	public Text cashAmount4;

	public Text cashAmount5;

	public Text cashAmount6;

	public Text cashBannerText2;

	public Text cashBannerText3;

	public Text cashBannerText4;

	public Text cashBannerText5;

	public Text cashBannerText6;

	public Text cashMostPopular;

	public Text cashBestValue;

	public GameObject cashBestValueObj;

	public GameObject cashMostPopularObj;

	public Text cashConfirmText1;

	public Text cashConfirmText2;

	public Text cashConfirmText3;

	public Text cashConfirmText4;

	public Text cashConfirmText5;

	public Text cashConfirmText6;

	public GameObject playercardscontainer;

	public Button refreshButtonSpotlight;

	public Button refreshButtonSpotlightYouth;

	public Text playerCardsSpotlightTitle;

	public Text playerCardsYouthSpotlightTitle;

	public Text playerCardsRefreshText;

	public Text playerCardsRefreshSpotlightYouthText;

	public GameObject PlayerCard1;

	public GameObject PlayerCard2;

	public GameObject PlayerCard3;

	public GameObject PlayerCard4;

	public Text playerOldPrice1;

	public Text playerNewPrice1;

	public Button playerSpotLightBtn1;

	public Text playerOldPrice2;

	public Text playerNewPrice2;

	public Button playerSpotLightBtn2;

	public Text playerOldPrice3;

	public Text playerNewPrice3;

	public Button playerSpotLightBtn3;

	public Text playerOldPrice4;

	public Text playerNewPrice4;

	public Button playerSpotLightBtn4;

	public GameObject PlayerCardYouth1;

	public GameObject PlayerCardYouth2;

	public GameObject PlayerCardYouth3;

	public GameObject PlayerCardYouth4;

	public Text youthOldPrice1;

	public Text youthNewPrice1;

	public Button youthSpotLightBtn1;

	public Text youthOldPrice2;

	public Text youthNewPrice2;

	public Button youthSpotLightBtn2;

	public Text youthOldPrice3;

	public Text youthNewPrice3;

	public Button youthSpotLightBtn3;

	public Text youthOldPrice4;

	public Text youthNewPrice4;

	public Button youthSpotLightBtn4;

	public Text spotlightTimmer;

	public Text spotlightTimmerYouth;

	public Text confirmBoxText1;

	public Text confirmBoxText2;

	public Text confirmBoxText3;

	public Text confirmBoxText4;

	public Text confirmBoxTextYouth1;

	public Text confirmBoxTextYouth2;

	public Text confirmBoxTextYouth3;

	public Text confirmBoxTextYouth4;

	public Text spotlightconfrimButtonText1;

	public Text spotlightconfrimButtonText2;

	public Text spotlightconfrimButtonText3;

	public Text spotlightconfrimButtonText4;

	public Text spotlightyouthconfrimButtonText1;

	public Text spotlightyouthconfrimButtonText2;

	public Text spotlightyouthconfrimButtonText3;

	public Text spotlightyouthconfrimButtonText4;

	private int specialPlayerIDcheck;

	public GameObject creditsContainer;

	public Text creditsBtnPrice1;

	public Text creditsAmountText1;

	public Image creditsImage1;

	public Button creditsConfirmButton1;

	public Text creditsBtnPrice2;

	public Text creditsAmountText2;

	public Image creditsImage2;

	public Text creditsSpecialOffer2;

	public Button creditsConfirmButton2;

	public Text creditsBtnPrice3;

	public Text creditsAmountText3;

	public Image creditsImage3;

	public Text creditsSpecialOffer3;

	public Button creditsConfirmButton3;

	public Text creditsBtnPrice4;

	public Text creditsAmountText4;

	public Image creditsImage4;

	public Text creditsSpecialOffer4;

	public Button creditsConfirmButton4;

	public Text creditsBtnPrice5;

	public Text creditsAmountText5;

	public Image creditsImage5;

	public Text creditsSpecialOffer5;

	public Button creditsConfirmButton5;

	public Text creditsBtnPrice6;

	public Text creditsAmountText6;

	public Image creditsImage6;

	public Text creditsSpecialOffer6;

	public Button creditsConfirmButton6;

	public Button SeeOffersButton;

	public GameObject offerWallOBJ;

	public Text seeOfferBrntext;

	public Text seeOffersTitle;

	public Text coinsMostPopular;

	public Text coinsBestValue;

	private GameObject shopTabs;

	private GameObject bundlesTab;

	private GameObject creditsTab;

	private GameObject clubpointsTab;

	private GameObject cashTab;

	private GameObject spotLightTab;

	public GameObject specialOfferObj;

	public Text specialOfferPanelText;

	public Text specialOfferTitle;

	public Text specialOfferCredits;

	public Text specialOfferCash;

	public Text specialOfferMP;

	public Text specialOfferBoost;

	public Text specialOfferBtnText;

	public Button specialOfferButton;

	public GameObject VIPSpecialOfferObj;

	public Text vipAddFree;

	public Text VIPspecialOfferTitle;

	public Text vipExtraSlot;

	public Text vipManagerPoints;

	public Text vipCredits;

	public Text vipDoubleRewards;

	public Button VIPspecialOfferButton;

	public Text VIPspecialOfferBtnText;

	public Text VIPspecialOfferPanelText;

	public GameObject mainPlayerSpotlight;

	public GameObject mainPlayerSpotlightCard1;

	public GameObject mainPlayerSpotlightCard2;

	public GameObject mainPlayerSpotlightCard3;

	public GameObject mainPlayerSpotlightCard4;

	public Text mainPlayerSpotlightTitleText;

	public Text mainPlayerSpotlightTimer;

	public Text mainCashAmountText;

	public Text mainCashBundleBtnText;

	public Button mainCashBundleBtn;

	public Image mainCashBundleImage;

	public Text mainManagerAmountText;

	public Text mainManagerBundleBtnText;

	public Button mainManagerBundleBtn;

	public Image mainManagerBundleImage;

	public Text mainBoostAmountText;

	public Text mainBoostBundleBtnText;

	public Button mainBoostBundleBtn;

	public Image mainBoostBundleImage;

	public Text mainCoinAmountText;

	public Text mainCoinBundleBtnText;

	public Button mainCoinBundleBtn;

	public Image mainCoinBundleImage;

	public Text freePackBtnText;

	public Text freeCreditsBtnText;

	public Button freeCreditsBtn;

	public GameObject VIPObj;

	public Text VIPtext;

	public GameObject spBundle;

	public Text spBundleButtonPrice;

	public Text spBundleTitle;

	public Text spBundleBoost;

	public Text spBundleCredits;

	public Text spBudnleCash;

	public Button spBundleButton;

	public Text boostAmountText1;

	public Text boostAmountText2;

	public Text boostAmountText3;

	public Text boostAmountText4;

	public Text boostBtnPriceText1;

	public Text boostBtnPriceText2;

	public Text boostBtnPriceText3;

	public Text boostBtnPriceText4;

	public Button boostButtonConfirm1;

	public Button boostButtonConfirm2;

	public Button boostButtonConfirm3;

	public Button boostButtonConfirm4;

	public Text boostConfirmText1;

	public Text boostConfirmText2;

	public Text boostConfirmText3;

	public Text boostConfirmText4;

	public Image boostImage1;

	public Image boostImage2;

	public Image boostImage3;

	public Image boostImage4;

	public Text boostBannerText2;

	public Text boostBannerText3;

	public Text boostBannerText4;

	public Text boostMostPopular;

	public Text boostBestValue;

	public GameObject boostBestValueObj;

	public Text boostConfirmButtonText1;

	public Text boostConfirmButtonText2;

	public Text boostConfirmButtonText3;

	public Text boostConfirmButtonText4;

	public Text MPAmountText1;

	public Text MPAmountText2;

	public Text MPAmountText3;

	public Text MPAmountText4;

	public Text MPBtnPriceText1;

	public Text MPBtnPriceText2;

	public Text MPBtnPriceText3;

	public Text MPBtnPriceText4;

	public Image MPImage1;

	public Image MPImage2;

	public Image MPImage3;

	public Button MPButtonBuyBundle1;

	public Button MPButtonBuyBundle2;

	public Button MPButtonBuyBundle3;

	public Button MPButtonBuyBundle4;

	public Button MPconfirmBox1;

	public Button MPconfirmBox2;

	public Button MPconfirmBox3;

	public Button MPconfirmBox4;

	public Text MPBannerText1;

	public Text MPBannerText2;

	public Text MPBannerText3;

	public Text MPBannerText4;

	public Text MPConfirmText1;

	public Text MPConfirmText2;

	public Text MPConfirmText3;

	public Text MPConfirmText4;

	public Text MPMostPopular;

	public GameObject MPMostPopularObj;

	public Text MPBestValue;

	public GameObject MPBestValueObj;

	public Text MPconfrimBuutonText1;

	public Text MPconfrimBuutonText2;

	public Text MPconfrimBuutonText3;

	public Text MPconfrimBuutonText4;

	public List<Animator> confirmAnimators;

	private GameObject clubPointsContainer;

	public GameObject frontContainer;

	private GameObject boostsContainer;

	private GameObject gameCanvas;

	public GameObject shopScreen;

	public GameObject shopContainer;

	private double cashBundle1Amount;

	private double cashBundle2Amount;

	private double cashBundle3Amount;

	private double cashBundle4Amount;

	private double cashBundle5Amount;

	private double cashBundle6Amount;

	private float timeSinceLastTimerUpdate;

	public bool refreshAfterPurchase;

	public bool spotlightRefreshed;

	public int cachedSpotlightSeed;

	public static ShopScreen Instance;

	public Text freePackClockText;

	public GameObject FreePackClock;

	public GameObject FreePackVideo;

	public GameObject FreePackOpen;

	public GameObject FreePackOffline;

	public bool ranOnce;

	public const int SpotLightLengths = 1;

	private void Start()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private IEnumerator OnDrawActions()
	{
		throw null;
	}

	private void OpenPackOnDraw()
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

	public void updateFreePackCountDown()
	{
		throw null;
	}

	public void ShowBoughtObjectFlying(string productID)
	{
		throw null;
	}

	public void UpdateFreePackClock()
	{
		throw null;
	}

	public void ChangeFreePackState(Game.PackState packState)
	{
		throw null;
	}

	public void FreePackBtnHandler(int packID)
	{
		throw null;
	}

	private void ShopOnClicks()
	{
		throw null;
	}

	public void RefreshPurchase()
	{
		throw null;
	}

	public void RefreshPurchaseYouth()
	{
		throw null;
	}

	public void RefreshPurchaseCallBack(UnityWebRequest response)
	{
		throw null;
	}

	public void RefreshPurchaseCallBackYouth(UnityWebRequest response)
	{
		throw null;
	}

	private void ShopScreensTextPriceAndTranslation()
	{
		throw null;
	}

	public void RefreshShop()
	{
		throw null;
	}

	public void InitShopScreen()
	{
		throw null;
	}

	private void UpdateBundlesBanners()
	{
		throw null;
	}

	private void UpdateSpecialOfferCountdown()
	{
		throw null;
	}

	public void ShowSpecialOffer()
	{
		throw null;
	}

	public void DrawShopScreen(ScreenTypes screenType)
	{
		throw null;
	}

	private void ToggleVIPObjButton()
	{
		throw null;
	}

	public void ShowSpotlight(PlayerCardScreens spotlightPlace, GameObject screen = null, bool refresh = false)
	{
		throw null;
	}

	public void ShowSpotlightYouth(PlayerCardScreens spotlightPlace, GameObject screen = null, bool refresh = false)
	{
		throw null;
	}

	private List<int> GenerateSpotlightPlayers(int rating, int minAge, int maxAge)
	{
		throw null;
	}

	private int GenerateSpecialPlayerForSpotlight(int minAge, int maxAge)
	{
		throw null;
	}

	private List<int> GetSuitablePlayersList(int averageRating, int minAge, int maxAge, int minNumPlayers)
	{
		throw null;
	}

	private bool IsPlayerSuitableForSpotlight(PlayerData playerData, int minRating)
	{
		throw null;
	}

	private List<short> GetContinentalClubs()
	{
		throw null;
	}

	public int GetCurrentSpotLightSeed()
	{
		throw null;
	}

	private bool CheckReCalcSpotLight()
	{
		throw null;
	}

	private bool CheckReCalcSpotLightYouth()
	{
		throw null;
	}

	private void DrawPlayerCards(PlayerCardScreens curScreen, GameObject screen, int spotlightID1, int spotlightID2, int spotlightID3, int specialPlayerID)
	{
		throw null;
	}

	private void DrawPlayerCardsYouth(PlayerCardScreens curScreen, GameObject screen, int spotlightID1, int spotlightID2, int spotlightID3, int specialPlayerID)
	{
		throw null;
	}

	public void ShowFront()
	{
		throw null;
	}

	public void ShowBoosts()
	{
		throw null;
	}

	public void ShowBundles()
	{
		throw null;
	}

	public void ShowCash()
	{
		throw null;
	}

	public void ShowPoints()
	{
		throw null;
	}

	public void ShowCredits()
	{
		throw null;
	}

	private IEnumerator ResetAllAnimatorsState()
	{
		throw null;
	}

	public void OpenCloseConfirmPurchaseBox(Animator anim)
	{
		throw null;
	}

	public ShopScreen()
	{
		throw null;
	}

	private void _003CChangeFreePackState_003Eb__342_1()
	{
		throw null;
	}

	private void _003CChangeFreePackState_003Eb__342_2()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_6()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_7()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_8()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_9()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_10()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_11()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_12()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_13()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_14()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_15()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_16()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_17()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_18()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_19()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_20()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_21()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_22()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_23()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_24()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_25()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_26()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_27()
	{
		throw null;
	}

	private void _003CShopOnClicks_003Eb__344_28()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_2()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_3()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_4()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_5()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_1()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_6()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_7()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_8()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_9()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_10()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_11()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_12()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_13()
	{
		throw null;
	}

	private void _003CShopScreensTextPriceAndTranslation_003Eb__349_14()
	{
		throw null;
	}

	private void _003CDrawShopScreen_003Eb__355_0()
	{
		throw null;
	}
}

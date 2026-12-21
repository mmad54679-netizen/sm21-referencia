// namespace: (global)
// kind: class
// source: dump.cs lines 532915-533560

public class ShopScreen : MonoBehaviour // TypeDefIndex: 10481
{
	// Fields
	private const int MinSpotlightPoolSize = 40;
	private const int NumberOfSpotlightPlayers = 4;
	private const int SpotlightSpecialPlayerMinRating = 90;
	public int PackID; // 0x18
	[HeaderAttribute] // RVA: 0xE475E8 Offset: 0xE475E8 VA: 0xE475E8
	public GameObject bundlesContainer; // 0x20
	public GameObject bundleItem1; // 0x28
	public GameObject bundleItem2; // 0x30
	public GameObject bundleItem3; // 0x38
	public GameObject bundleItem4; // 0x40
	public Button bundleConfirmBtn1; // 0x48
	public Text bundleConfirmBtnText1; // 0x50
	public Text bundleTitle1; // 0x58
	public GameObject bundleOfferPanel1; // 0x60
	public Text bundleCreditsText1; // 0x68
	public Text bundleCashText1; // 0x70
	public Text bundleBoost1; // 0x78
	public Text bannerText1; // 0x80
	public Button bundleConfirmBtn2; // 0x88
	public Text bundleConfirmBtnText2; // 0x90
	public Text bundleTitle2; // 0x98
	public GameObject bundleOfferPanel2; // 0xA0
	public Text bundleCreditsText2; // 0xA8
	public Text bundleCashText2; // 0xB0
	public Text bundleBoost2; // 0xB8
	public Text bannerText2; // 0xC0
	public Button bundleConfirmBtn3; // 0xC8
	public Text bundleConfirmBtnText3; // 0xD0
	public Text bundleTitle3; // 0xD8
	public GameObject bundleOfferPanel3; // 0xE0
	public Text bundleCreditsText3; // 0xE8
	public Text bundleCashText3; // 0xF0
	public Text bundleBoost3; // 0xF8
	public Text bannerText3; // 0x100
	public Button bundleConfirmBtn4; // 0x108
	public Text bundleConfirmBtnText4; // 0x110
	public Text bundleTitle4; // 0x118
	public GameObject bundleOfferPanel4; // 0x120
	public Text bundleCreditsText4; // 0x128
	public Text bundleCashText4; // 0x130
	public Text bundleBoost4; // 0x138
	public Text bannerText4; // 0x140
	[HeaderAttribute] // RVA: 0xE47620 Offset: 0xE47620 VA: 0xE47620
	public GameObject cashContainer; // 0x148
	public Text cashButtonText1; // 0x150
	public Text cashButtonText2; // 0x158
	public Text cashButtonText3; // 0x160
	public Text cashButtonText4; // 0x168
	public Text cashButtonText5; // 0x170
	public Text cashButtonText6; // 0x178
	public Button cashBtnConfirm1; // 0x180
	public Button cashBtnConfirm2; // 0x188
	public Button cashBtnConfirm3; // 0x190
	public Button cashBtnConfirm4; // 0x198
	public Button cashBtnConfirm5; // 0x1A0
	public Button cashBtnConfirm6; // 0x1A8
	public Text cashConfirmBoxText1; // 0x1B0
	public Text cashConfirmBoxText2; // 0x1B8
	public Text cashConfirmBoxText3; // 0x1C0
	public Text cashConfirmBoxText4; // 0x1C8
	public Text cashConfirmBoxText5; // 0x1D0
	public Text cashConfirmBoxText6; // 0x1D8
	public Image cashConfirmImage1; // 0x1E0
	public Image cashConfirmImage2; // 0x1E8
	public Image cashConfirmImage3; // 0x1F0
	public Image cashConfirmImage4; // 0x1F8
	public Image cashConfirmImage5; // 0x200
	public Image cashConfirmImage6; // 0x208
	public Text cashAmount1; // 0x210
	public Text cashAmount2; // 0x218
	public Text cashAmount3; // 0x220
	public Text cashAmount4; // 0x228
	public Text cashAmount5; // 0x230
	public Text cashAmount6; // 0x238
	public Text cashBannerText2; // 0x240
	public Text cashBannerText3; // 0x248
	public Text cashBannerText4; // 0x250
	public Text cashBannerText5; // 0x258
	public Text cashBannerText6; // 0x260
	public Text cashMostPopular; // 0x268
	public Text cashBestValue; // 0x270
	public GameObject cashBestValueObj; // 0x278
	public GameObject cashMostPopularObj; // 0x280
	public Text cashConfirmText1; // 0x288
	public Text cashConfirmText2; // 0x290
	public Text cashConfirmText3; // 0x298
	public Text cashConfirmText4; // 0x2A0
	public Text cashConfirmText5; // 0x2A8
	public Text cashConfirmText6; // 0x2B0
	[HeaderAttribute] // RVA: 0xE47658 Offset: 0xE47658 VA: 0xE47658
	public GameObject playercardscontainer; // 0x2B8
	public Button refreshButtonSpotlight; // 0x2C0
	public Button refreshButtonSpotlightYouth; // 0x2C8
	public Text playerCardsSpotlightTitle; // 0x2D0
	public Text playerCardsYouthSpotlightTitle; // 0x2D8
	public Text playerCardsRefreshText; // 0x2E0
	public Text playerCardsRefreshSpotlightYouthText; // 0x2E8
	public GameObject PlayerCard1; // 0x2F0
	public GameObject PlayerCard2; // 0x2F8
	public GameObject PlayerCard3; // 0x300
	public GameObject PlayerCard4; // 0x308
	public Text playerOldPrice1; // 0x310
	public Text playerNewPrice1; // 0x318
	public Button playerSpotLightBtn1; // 0x320
	public Text playerOldPrice2; // 0x328
	public Text playerNewPrice2; // 0x330
	public Button playerSpotLightBtn2; // 0x338
	public Text playerOldPrice3; // 0x340
	public Text playerNewPrice3; // 0x348
	public Button playerSpotLightBtn3; // 0x350
	public Text playerOldPrice4; // 0x358
	public Text playerNewPrice4; // 0x360
	public Button playerSpotLightBtn4; // 0x368
	public GameObject PlayerCardYouth1; // 0x370
	public GameObject PlayerCardYouth2; // 0x378
	public GameObject PlayerCardYouth3; // 0x380
	public GameObject PlayerCardYouth4; // 0x388
	public Text youthOldPrice1; // 0x390
	public Text youthNewPrice1; // 0x398
	public Button youthSpotLightBtn1; // 0x3A0
	public Text youthOldPrice2; // 0x3A8
	public Text youthNewPrice2; // 0x3B0
	public Button youthSpotLightBtn2; // 0x3B8
	public Text youthOldPrice3; // 0x3C0
	public Text youthNewPrice3; // 0x3C8
	public Button youthSpotLightBtn3; // 0x3D0
	public Text youthOldPrice4; // 0x3D8
	public Text youthNewPrice4; // 0x3E0
	public Button youthSpotLightBtn4; // 0x3E8
	public Text spotlightTimmer; // 0x3F0
	public Text spotlightTimmerYouth; // 0x3F8
	public Text confirmBoxText1; // 0x400
	public Text confirmBoxText2; // 0x408
	public Text confirmBoxText3; // 0x410
	public Text confirmBoxText4; // 0x418
	public Text confirmBoxTextYouth1; // 0x420
	public Text confirmBoxTextYouth2; // 0x428
	public Text confirmBoxTextYouth3; // 0x430
	public Text confirmBoxTextYouth4; // 0x438
	public Text spotlightconfrimButtonText1; // 0x440
	public Text spotlightconfrimButtonText2; // 0x448
	public Text spotlightconfrimButtonText3; // 0x450
	public Text spotlightconfrimButtonText4; // 0x458
	public Text spotlightyouthconfrimButtonText1; // 0x460
	public Text spotlightyouthconfrimButtonText2; // 0x468
	public Text spotlightyouthconfrimButtonText3; // 0x470
	public Text spotlightyouthconfrimButtonText4; // 0x478
	private int specialPlayerIDcheck; // 0x480
	[HeaderAttribute] // RVA: 0xE47690 Offset: 0xE47690 VA: 0xE47690
	public GameObject creditsContainer; // 0x488
	public Text creditsBtnPrice1; // 0x490
	public Text creditsAmountText1; // 0x498
	public Image creditsImage1; // 0x4A0
	public Button creditsConfirmButton1; // 0x4A8
	public Text creditsBtnPrice2; // 0x4B0
	public Text creditsAmountText2; // 0x4B8
	public Image creditsImage2; // 0x4C0
	public Text creditsSpecialOffer2; // 0x4C8
	public Button creditsConfirmButton2; // 0x4D0
	public Text creditsBtnPrice3; // 0x4D8
	public Text creditsAmountText3; // 0x4E0
	public Image creditsImage3; // 0x4E8
	public Text creditsSpecialOffer3; // 0x4F0
	public Button creditsConfirmButton3; // 0x4F8
	public Text creditsBtnPrice4; // 0x500
	public Text creditsAmountText4; // 0x508
	public Image creditsImage4; // 0x510
	public Text creditsSpecialOffer4; // 0x518
	public Button creditsConfirmButton4; // 0x520
	public Text creditsBtnPrice5; // 0x528
	public Text creditsAmountText5; // 0x530
	public Image creditsImage5; // 0x538
	public Text creditsSpecialOffer5; // 0x540
	public Button creditsConfirmButton5; // 0x548
	public Text creditsBtnPrice6; // 0x550
	public Text creditsAmountText6; // 0x558
	public Image creditsImage6; // 0x560
	public Text creditsSpecialOffer6; // 0x568
	public Button creditsConfirmButton6; // 0x570
	public Button SeeOffersButton; // 0x578
	public GameObject offerWallOBJ; // 0x580
	public Text seeOfferBrntext; // 0x588
	public Text seeOffersTitle; // 0x590
	public Text coinsMostPopular; // 0x598
	public Text coinsBestValue; // 0x5A0
	[HeaderAttribute] // RVA: 0xE476C8 Offset: 0xE476C8 VA: 0xE476C8
	private GameObject shopTabs; // 0x5A8
	private GameObject bundlesTab; // 0x5B0
	private GameObject creditsTab; // 0x5B8
	private GameObject clubpointsTab; // 0x5C0
	private GameObject cashTab; // 0x5C8
	private GameObject spotLightTab; // 0x5D0
	[HeaderAttribute] // RVA: 0xE47700 Offset: 0xE47700 VA: 0xE47700
	public GameObject specialOfferObj; // 0x5D8
	public Text specialOfferPanelText; // 0x5E0
	public Text specialOfferTitle; // 0x5E8
	public Text specialOfferCredits; // 0x5F0
	public Text specialOfferCash; // 0x5F8
	public Text specialOfferMP; // 0x600
	public Text specialOfferBoost; // 0x608
	public Text specialOfferBtnText; // 0x610
	public Button specialOfferButton; // 0x618
	public GameObject VIPSpecialOfferObj; // 0x620
	public Text vipAddFree; // 0x628
	public Text VIPspecialOfferTitle; // 0x630
	public Text vipExtraSlot; // 0x638
	public Text vipManagerPoints; // 0x640
	public Text vipCredits; // 0x648
	public Text vipDoubleRewards; // 0x650
	public Button VIPspecialOfferButton; // 0x658
	public Text VIPspecialOfferBtnText; // 0x660
	public Text VIPspecialOfferPanelText; // 0x668
	[HeaderAttribute] // RVA: 0xE47738 Offset: 0xE47738 VA: 0xE47738
	public GameObject mainPlayerSpotlight; // 0x670
	public GameObject mainPlayerSpotlightCard1; // 0x678
	public GameObject mainPlayerSpotlightCard2; // 0x680
	public GameObject mainPlayerSpotlightCard3; // 0x688
	public GameObject mainPlayerSpotlightCard4; // 0x690
	public Text mainPlayerSpotlightTitleText; // 0x698
	public Text mainPlayerSpotlightTimer; // 0x6A0
	public Text mainCashAmountText; // 0x6A8
	public Text mainCashBundleBtnText; // 0x6B0
	public Button mainCashBundleBtn; // 0x6B8
	public Image mainCashBundleImage; // 0x6C0
	public Text mainManagerAmountText; // 0x6C8
	public Text mainManagerBundleBtnText; // 0x6D0
	public Button mainManagerBundleBtn; // 0x6D8
	public Image mainManagerBundleImage; // 0x6E0
	public Text mainBoostAmountText; // 0x6E8
	public Text mainBoostBundleBtnText; // 0x6F0
	public Button mainBoostBundleBtn; // 0x6F8
	public Image mainBoostBundleImage; // 0x700
	public Text mainCoinAmountText; // 0x708
	public Text mainCoinBundleBtnText; // 0x710
	public Button mainCoinBundleBtn; // 0x718
	public Image mainCoinBundleImage; // 0x720
	public Text freePackBtnText; // 0x728
	public Text freeCreditsBtnText; // 0x730
	public Button freeCreditsBtn; // 0x738
	public GameObject VIPObj; // 0x740
	public Text VIPtext; // 0x748
	public GameObject spBundle; // 0x750
	public Text spBundleButtonPrice; // 0x758
	public Text spBundleTitle; // 0x760
	public Text spBundleBoost; // 0x768
	public Text spBundleCredits; // 0x770
	public Text spBudnleCash; // 0x778
	public Button spBundleButton; // 0x780
	[HeaderAttribute] // RVA: 0xE47770 Offset: 0xE47770 VA: 0xE47770
	public Text boostAmountText1; // 0x788
	public Text boostAmountText2; // 0x790
	public Text boostAmountText3; // 0x798
	public Text boostAmountText4; // 0x7A0
	public Text boostBtnPriceText1; // 0x7A8
	public Text boostBtnPriceText2; // 0x7B0
	public Text boostBtnPriceText3; // 0x7B8
	public Text boostBtnPriceText4; // 0x7C0
	public Button boostButtonConfirm1; // 0x7C8
	public Button boostButtonConfirm2; // 0x7D0
	public Button boostButtonConfirm3; // 0x7D8
	public Button boostButtonConfirm4; // 0x7E0
	public Text boostConfirmText1; // 0x7E8
	public Text boostConfirmText2; // 0x7F0
	public Text boostConfirmText3; // 0x7F8
	public Text boostConfirmText4; // 0x800
	public Image boostImage1; // 0x808
	public Image boostImage2; // 0x810
	public Image boostImage3; // 0x818
	public Image boostImage4; // 0x820
	public Text boostBannerText2; // 0x828
	public Text boostBannerText3; // 0x830
	public Text boostBannerText4; // 0x838
	public Text boostMostPopular; // 0x840
	public Text boostBestValue; // 0x848
	public GameObject boostBestValueObj; // 0x850
	public Text boostConfirmButtonText1; // 0x858
	public Text boostConfirmButtonText2; // 0x860
	public Text boostConfirmButtonText3; // 0x868
	public Text boostConfirmButtonText4; // 0x870
	public Text MPAmountText1; // 0x878
	public Text MPAmountText2; // 0x880
	public Text MPAmountText3; // 0x888
	public Text MPAmountText4; // 0x890
	public Text MPBtnPriceText1; // 0x898
	public Text MPBtnPriceText2; // 0x8A0
	public Text MPBtnPriceText3; // 0x8A8
	public Text MPBtnPriceText4; // 0x8B0
	public Image MPImage1; // 0x8B8
	public Image MPImage2; // 0x8C0
	public Image MPImage3; // 0x8C8
	public Button MPButtonBuyBundle1; // 0x8D0
	public Button MPButtonBuyBundle2; // 0x8D8
	public Button MPButtonBuyBundle3; // 0x8E0
	public Button MPButtonBuyBundle4; // 0x8E8
	public Button MPconfirmBox1; // 0x8F0
	public Button MPconfirmBox2; // 0x8F8
	public Button MPconfirmBox3; // 0x900
	public Button MPconfirmBox4; // 0x908
	public Text MPBannerText1; // 0x910
	public Text MPBannerText2; // 0x918
	public Text MPBannerText3; // 0x920
	public Text MPBannerText4; // 0x928
	public Text MPConfirmText1; // 0x930
	public Text MPConfirmText2; // 0x938
	public Text MPConfirmText3; // 0x940
	public Text MPConfirmText4; // 0x948
	public Text MPMostPopular; // 0x950
	public GameObject MPMostPopularObj; // 0x958
	public Text MPBestValue; // 0x960
	public GameObject MPBestValueObj; // 0x968
	public Text MPconfrimBuutonText1; // 0x970
	public Text MPconfrimBuutonText2; // 0x978
	public Text MPconfrimBuutonText3; // 0x980
	public Text MPconfrimBuutonText4; // 0x988
	[HeaderAttribute] // RVA: 0xE477A8 Offset: 0xE477A8 VA: 0xE477A8
	public List<Animator> confirmAnimators; // 0x990
	[HeaderAttribute] // RVA: 0xE477E0 Offset: 0xE477E0 VA: 0xE477E0
	private GameObject clubPointsContainer; // 0x998
	public GameObject frontContainer; // 0x9A0
	private GameObject boostsContainer; // 0x9A8
	private GameObject gameCanvas; // 0x9B0
	public GameObject shopScreen; // 0x9B8
	public GameObject shopContainer; // 0x9C0
	private double cashBundle1Amount; // 0x9C8
	private double cashBundle2Amount; // 0x9D0
	private double cashBundle3Amount; // 0x9D8
	private double cashBundle4Amount; // 0x9E0
	private double cashBundle5Amount; // 0x9E8
	private double cashBundle6Amount; // 0x9F0
	private float timeSinceLastTimerUpdate; // 0x9F8
	public bool refreshAfterPurchase; // 0x9FC
	public bool spotlightRefreshed; // 0x9FD
	public int cachedSpotlightSeed; // 0xA00
	public static ShopScreen Instance; // 0x0
	public Text freePackClockText; // 0xA08
	public GameObject FreePackClock; // 0xA10
	public GameObject FreePackVideo; // 0xA18
	public GameObject FreePackOpen; // 0xA20
	public GameObject FreePackOffline; // 0xA28
	public bool ranOnce; // 0xA30
	public const int SpotLightLengths = 1;

	// Methods

	// RVA: 0x122A2C4 Offset: 0x122A2C4 VA: 0x122A2C4
	private void Start() { }

	// RVA: 0x122A2C8 Offset: 0x122A2C8 VA: 0x122A2C8
	private void OnEnable() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F6F0 Offset: 0xE5F6F0 VA: 0xE5F6F0
	// RVA: 0x122A958 Offset: 0x122A958 VA: 0x122A958
	private IEnumerator OnDrawActions() { }

	// RVA: 0x122A9C8 Offset: 0x122A9C8 VA: 0x122A9C8
	private void OpenPackOnDraw() { }

	// RVA: 0x122AAB8 Offset: 0x122AAB8 VA: 0x122AAB8
	private void Awake() { }

	// RVA: 0x122ABCC Offset: 0x122ABCC VA: 0x122ABCC
	private void Update() { }

	// RVA: 0x122B008 Offset: 0x122B008 VA: 0x122B008
	public void updateFreePackCountDown() { }

	// RVA: 0x12248F4 Offset: 0x12248F4 VA: 0x12248F4
	public void ShowBoughtObjectFlying(string productID) { }

	// RVA: 0x122B980 Offset: 0x122B980 VA: 0x122B980
	public void UpdateFreePackClock() { }

	// RVA: 0x122B5A8 Offset: 0x122B5A8 VA: 0x122B5A8
	public void ChangeFreePackState(Game.PackState packState) { }

	// RVA: 0x122BB64 Offset: 0x122BB64 VA: 0x122BB64
	public void FreePackBtnHandler(int packID) { }

	// RVA: 0x122BBFC Offset: 0x122BBFC VA: 0x122BBFC
	private void ShopOnClicks() { }

	// RVA: 0x122C930 Offset: 0x122C930 VA: 0x122C930
	public void RefreshPurchase() { }

	// RVA: 0x122CA10 Offset: 0x122CA10 VA: 0x122CA10
	public void RefreshPurchaseYouth() { }

	// RVA: 0x122CAF0 Offset: 0x122CAF0 VA: 0x122CAF0
	public void RefreshPurchaseCallBack(UnityWebRequest response) { }

	// RVA: 0x122CD0C Offset: 0x122CD0C VA: 0x122CD0C
	public void RefreshPurchaseCallBackYouth(UnityWebRequest response) { }

	// RVA: 0x122CF04 Offset: 0x122CF04 VA: 0x122CF04
	private void ShopScreensTextPriceAndTranslation() { }

	// RVA: 0x12284B0 Offset: 0x12284B0 VA: 0x12284B0
	public void RefreshShop() { }

	// RVA: 0x1229870 Offset: 0x1229870 VA: 0x1229870
	public void InitShopScreen() { }

	// RVA: 0x1231B04 Offset: 0x1231B04 VA: 0x1231B04
	private void UpdateBundlesBanners() { }

	// RVA: 0x122B19C Offset: 0x122B19C VA: 0x122B19C
	private void UpdateSpecialOfferCountdown() { }

	// RVA: 0x1231D34 Offset: 0x1231D34 VA: 0x1231D34
	public void ShowSpecialOffer() { }

	// RVA: 0x1231668 Offset: 0x1231668 VA: 0x1231668
	public void DrawShopScreen(ShopScreen.ScreenTypes screenType) { }

	// RVA: 0x1231EF0 Offset: 0x1231EF0 VA: 0x1231EF0
	private void ToggleVIPObjButton() { }

	// RVA: 0x122A408 Offset: 0x122A408 VA: 0x122A408
	public void ShowSpotlight(ShopScreen.PlayerCardScreens spotlightPlace, GameObject screen, bool refresh = False) { }

	// RVA: 0x122A67C Offset: 0x122A67C VA: 0x122A67C
	public void ShowSpotlightYouth(ShopScreen.PlayerCardScreens spotlightPlace, GameObject screen, bool refresh = False) { }

	// RVA: 0x12324F4 Offset: 0x12324F4 VA: 0x12324F4
	private List<int> GenerateSpotlightPlayers(int rating, int minAge, int maxAge) { }

	// RVA: 0x12354D8 Offset: 0x12354D8 VA: 0x12354D8
	private int GenerateSpecialPlayerForSpotlight(int minAge, int maxAge) { }

	// RVA: 0x1235680 Offset: 0x1235680 VA: 0x1235680
	private List<int> GetSuitablePlayersList(int averageRating, int minAge, int maxAge, int minNumPlayers) { }

	// RVA: 0x1235ABC Offset: 0x1235ABC VA: 0x1235ABC
	private bool IsPlayerSuitableForSpotlight(PlayerData playerData, int minRating) { }

	// RVA: 0x1235BAC Offset: 0x1235BAC VA: 0x1235BAC
	private List<short> GetContinentalClubs() { }

	// RVA: 0x122B13C Offset: 0x122B13C VA: 0x122B13C
	public int GetCurrentSpotLightSeed() { }

	// RVA: 0x1232214 Offset: 0x1232214 VA: 0x1232214
	private bool CheckReCalcSpotLight() { }

	// RVA: 0x12346DC Offset: 0x12346DC VA: 0x12346DC
	private bool CheckReCalcSpotLightYouth() { }

	// RVA: 0x1232790 Offset: 0x1232790 VA: 0x1232790
	private void DrawPlayerCards(ShopScreen.PlayerCardScreens curScreen, GameObject screen, int spotlightID1, int spotlightID2, int spotlightID3, int specialPlayerID) { }

	// RVA: 0x12349BC Offset: 0x12349BC VA: 0x12349BC
	private void DrawPlayerCardsYouth(ShopScreen.PlayerCardScreens curScreen, GameObject screen, int spotlightID1, int spotlightID2, int spotlightID3, int specialPlayerID) { }

	// RVA: 0x1235D28 Offset: 0x1235D28 VA: 0x1235D28
	public void ShowFront() { }

	// RVA: 0x1231FFC Offset: 0x1231FFC VA: 0x1231FFC
	public void ShowBoosts() { }

	// RVA: 0x1235D2C Offset: 0x1235D2C VA: 0x1235D2C
	public void ShowBundles() { }

	// RVA: 0x123202C Offset: 0x123202C VA: 0x123202C
	public void ShowCash() { }

	// RVA: 0x1235E20 Offset: 0x1235E20 VA: 0x1235E20
	public void ShowPoints() { }

	// RVA: 0x1232120 Offset: 0x1232120 VA: 0x1232120
	public void ShowCredits() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F754 Offset: 0xE5F754 VA: 0xE5F754
	// RVA: 0x122A8E8 Offset: 0x122A8E8 VA: 0x122A8E8
	private IEnumerator ResetAllAnimatorsState() { }

	// RVA: 0x1235E50 Offset: 0x1235E50 VA: 0x1235E50
	public void OpenCloseConfirmPurchaseBox(Animator anim) { }

	// RVA: 0x1235FC0 Offset: 0x1235FC0 VA: 0x1235FC0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F7B8 Offset: 0xE5F7B8 VA: 0xE5F7B8
	// RVA: 0x1236040 Offset: 0x1236040 VA: 0x1236040
	private void <ChangeFreePackState>b__342_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F7C8 Offset: 0xE5F7C8 VA: 0xE5F7C8
	// RVA: 0x1236048 Offset: 0x1236048 VA: 0x1236048
	private void <ChangeFreePackState>b__342_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F7D8 Offset: 0xE5F7D8 VA: 0xE5F7D8
	// RVA: 0x12360C0 Offset: 0x12360C0 VA: 0x12360C0
	private void <ShopOnClicks>b__344_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F7E8 Offset: 0xE5F7E8 VA: 0xE5F7E8
	// RVA: 0x1236158 Offset: 0x1236158 VA: 0x1236158
	private void <ShopOnClicks>b__344_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F7F8 Offset: 0xE5F7F8 VA: 0xE5F7F8
	// RVA: 0x123615C Offset: 0x123615C VA: 0x123615C
	private void <ShopOnClicks>b__344_8() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F808 Offset: 0xE5F808 VA: 0xE5F808
	// RVA: 0x1236160 Offset: 0x1236160 VA: 0x1236160
	private void <ShopOnClicks>b__344_9() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F818 Offset: 0xE5F818 VA: 0xE5F818
	// RVA: 0x1236220 Offset: 0x1236220 VA: 0x1236220
	private void <ShopOnClicks>b__344_10() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F828 Offset: 0xE5F828 VA: 0xE5F828
	// RVA: 0x12362E0 Offset: 0x12362E0 VA: 0x12362E0
	private void <ShopOnClicks>b__344_11() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F838 Offset: 0xE5F838 VA: 0xE5F838
	// RVA: 0x12363A0 Offset: 0x12363A0 VA: 0x12363A0
	private void <ShopOnClicks>b__344_12() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F848 Offset: 0xE5F848 VA: 0xE5F848
	// RVA: 0x1236460 Offset: 0x1236460 VA: 0x1236460
	private void <ShopOnClicks>b__344_13() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F858 Offset: 0xE5F858 VA: 0xE5F858
	// RVA: 0x1236520 Offset: 0x1236520 VA: 0x1236520
	private void <ShopOnClicks>b__344_14() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F868 Offset: 0xE5F868 VA: 0xE5F868
	// RVA: 0x12365E0 Offset: 0x12365E0 VA: 0x12365E0
	private void <ShopOnClicks>b__344_15() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F878 Offset: 0xE5F878 VA: 0xE5F878
	// RVA: 0x12366C0 Offset: 0x12366C0 VA: 0x12366C0
	private void <ShopOnClicks>b__344_16() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F888 Offset: 0xE5F888 VA: 0xE5F888
	// RVA: 0x12367A0 Offset: 0x12367A0 VA: 0x12367A0
	private void <ShopOnClicks>b__344_17() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F898 Offset: 0xE5F898 VA: 0xE5F898
	// RVA: 0x1236880 Offset: 0x1236880 VA: 0x1236880
	private void <ShopOnClicks>b__344_18() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F8A8 Offset: 0xE5F8A8 VA: 0xE5F8A8
	// RVA: 0x1236960 Offset: 0x1236960 VA: 0x1236960
	private void <ShopOnClicks>b__344_19() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F8B8 Offset: 0xE5F8B8 VA: 0xE5F8B8
	// RVA: 0x1236AA4 Offset: 0x1236AA4 VA: 0x1236AA4
	private void <ShopOnClicks>b__344_20() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F8C8 Offset: 0xE5F8C8 VA: 0xE5F8C8
	// RVA: 0x1236BE8 Offset: 0x1236BE8 VA: 0x1236BE8
	private void <ShopOnClicks>b__344_21() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F8D8 Offset: 0xE5F8D8 VA: 0xE5F8D8
	// RVA: 0x1236D2C Offset: 0x1236D2C VA: 0x1236D2C
	private void <ShopOnClicks>b__344_22() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F8E8 Offset: 0xE5F8E8 VA: 0xE5F8E8
	// RVA: 0x1236E70 Offset: 0x1236E70 VA: 0x1236E70
	private void <ShopOnClicks>b__344_23() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F8F8 Offset: 0xE5F8F8 VA: 0xE5F8F8
	// RVA: 0x1236FB4 Offset: 0x1236FB4 VA: 0x1236FB4
	private void <ShopOnClicks>b__344_24() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F908 Offset: 0xE5F908 VA: 0xE5F908
	// RVA: 0x12370F8 Offset: 0x12370F8 VA: 0x12370F8
	private void <ShopOnClicks>b__344_25() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F918 Offset: 0xE5F918 VA: 0xE5F918
	// RVA: 0x12371D8 Offset: 0x12371D8 VA: 0x12371D8
	private void <ShopOnClicks>b__344_26() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F928 Offset: 0xE5F928 VA: 0xE5F928
	// RVA: 0x12372B8 Offset: 0x12372B8 VA: 0x12372B8
	private void <ShopOnClicks>b__344_27() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F938 Offset: 0xE5F938 VA: 0xE5F938
	// RVA: 0x1237398 Offset: 0x1237398 VA: 0x1237398
	private void <ShopOnClicks>b__344_28() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F948 Offset: 0xE5F948 VA: 0xE5F948
	// RVA: 0x1237478 Offset: 0x1237478 VA: 0x1237478
	private void <ShopScreensTextPriceAndTranslation>b__349_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F958 Offset: 0xE5F958 VA: 0xE5F958
	// RVA: 0x1237504 Offset: 0x1237504 VA: 0x1237504
	private void <ShopScreensTextPriceAndTranslation>b__349_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F968 Offset: 0xE5F968 VA: 0xE5F968
	// RVA: 0x1237590 Offset: 0x1237590 VA: 0x1237590
	private void <ShopScreensTextPriceAndTranslation>b__349_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F978 Offset: 0xE5F978 VA: 0xE5F978
	// RVA: 0x123761C Offset: 0x123761C VA: 0x123761C
	private void <ShopScreensTextPriceAndTranslation>b__349_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F988 Offset: 0xE5F988 VA: 0xE5F988
	// RVA: 0x12376A8 Offset: 0x12376A8 VA: 0x12376A8
	private void <ShopScreensTextPriceAndTranslation>b__349_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F998 Offset: 0xE5F998 VA: 0xE5F998
	// RVA: 0x1237734 Offset: 0x1237734 VA: 0x1237734
	private void <ShopScreensTextPriceAndTranslation>b__349_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F9A8 Offset: 0xE5F9A8 VA: 0xE5F9A8
	// RVA: 0x12377C0 Offset: 0x12377C0 VA: 0x12377C0
	private void <ShopScreensTextPriceAndTranslation>b__349_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F9B8 Offset: 0xE5F9B8 VA: 0xE5F9B8
	// RVA: 0x123784C Offset: 0x123784C VA: 0x123784C
	private void <ShopScreensTextPriceAndTranslation>b__349_8() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F9C8 Offset: 0xE5F9C8 VA: 0xE5F9C8
	// RVA: 0x12378D8 Offset: 0x12378D8 VA: 0x12378D8
	private void <ShopScreensTextPriceAndTranslation>b__349_9() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F9D8 Offset: 0xE5F9D8 VA: 0xE5F9D8
	// RVA: 0x1237964 Offset: 0x1237964 VA: 0x1237964
	private void <ShopScreensTextPriceAndTranslation>b__349_10() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F9E8 Offset: 0xE5F9E8 VA: 0xE5F9E8
	// RVA: 0x12379F0 Offset: 0x12379F0 VA: 0x12379F0
	private void <ShopScreensTextPriceAndTranslation>b__349_11() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F9F8 Offset: 0xE5F9F8 VA: 0xE5F9F8
	// RVA: 0x1237A7C Offset: 0x1237A7C VA: 0x1237A7C
	private void <ShopScreensTextPriceAndTranslation>b__349_12() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FA08 Offset: 0xE5FA08 VA: 0xE5FA08
	// RVA: 0x1237B08 Offset: 0x1237B08 VA: 0x1237B08
	private void <ShopScreensTextPriceAndTranslation>b__349_13() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FA18 Offset: 0xE5FA18 VA: 0xE5FA18
	// RVA: 0x1237B94 Offset: 0x1237B94 VA: 0x1237B94
	private void <ShopScreensTextPriceAndTranslation>b__349_14() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5FA28 Offset: 0xE5FA28 VA: 0xE5FA28
	// RVA: 0x1237C20 Offset: 0x1237C20 VA: 0x1237C20
	private void <DrawShopScreen>b__355_0() { }
}

// Namespace: 

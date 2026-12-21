// namespace: AppsFlyerSDK
// kind: class
// source: dump.cs lines 354555-354731

public class AppsFlyerAndroid // TypeDefIndex: 6114
{
	// Fields
	private static AndroidJavaClass appsFlyerAndroid; // 0x0

	// Methods

	// RVA: 0x2B83A2C Offset: 0x2B83A2C VA: 0x2B83A2C
	public static void initSDK(string devkey, MonoBehaviour gameObject) { }

	// RVA: 0x2B87140 Offset: 0x2B87140 VA: 0x2B87140
	public static void startSDK() { }

	// RVA: 0x2B83B98 Offset: 0x2B83B98 VA: 0x2B83B98
	public static void startSDK(bool shouldCallback, string callBackObjectName) { }

	// RVA: 0x2B83F9C Offset: 0x2B83F9C VA: 0x2B83F9C
	public static void stopSDK(bool isSDKStopped) { }

	// RVA: 0x2B84280 Offset: 0x2B84280 VA: 0x2B84280
	public static string getSdkVersion() { }

	// RVA: 0x2B871D4 Offset: 0x2B871D4 VA: 0x2B871D4
	public static void updateServerUninstallToken(string token) { }

	// RVA: 0x2B843A0 Offset: 0x2B843A0 VA: 0x2B843A0
	public static void setIsDebug(bool shouldEnable) { }

	// RVA: 0x2B872C0 Offset: 0x2B872C0 VA: 0x2B872C0
	public static void setImeiData(string aImei) { }

	// RVA: 0x2B873AC Offset: 0x2B873AC VA: 0x2B873AC
	public static void setAndroidIdData(string aAndroidId) { }

	// RVA: 0x2B84510 Offset: 0x2B84510 VA: 0x2B84510
	public static void setCustomerUserId(string id) { }

	// RVA: 0x2B87498 Offset: 0x2B87498 VA: 0x2B87498
	public static void waitForCustomerUserId(bool wait) { }

	// RVA: 0x2B875A4 Offset: 0x2B875A4 VA: 0x2B875A4
	public static void setCustomerIdAndStartSDK(string id) { }

	// RVA: 0x2B87690 Offset: 0x2B87690 VA: 0x2B87690
	public static string getOutOfStore() { }

	// RVA: 0x2B877B0 Offset: 0x2B877B0 VA: 0x2B877B0
	public static void setOutOfStore(string sourceName) { }

	// RVA: 0x2B84660 Offset: 0x2B84660 VA: 0x2B84660
	public static void setAppInviteOneLinkID(string oneLinkId) { }

	// RVA: 0x2B847B0 Offset: 0x2B847B0 VA: 0x2B847B0
	public static void setAdditionalData(Dictionary<string, string> customData) { }

	// RVA: 0x2B87BE4 Offset: 0x2B87BE4 VA: 0x2B87BE4
	public static void setUserEmails(string[] emails) { }

	// RVA: 0x2B8564C Offset: 0x2B8564C VA: 0x2B8564C
	public static void setPhoneNumber(string phoneNumber) { }

	// RVA: 0x2B854C4 Offset: 0x2B854C4 VA: 0x2B854C4
	public static void setUserEmails(EmailCryptType cryptMethod, string[] emails) { }

	// RVA: 0x2B87D6C Offset: 0x2B87D6C VA: 0x2B87D6C
	public static void setCollectAndroidID(bool isCollect) { }

	// RVA: 0x2B87E78 Offset: 0x2B87E78 VA: 0x2B87E78
	public static void setCollectIMEI(bool isCollect) { }

	// RVA: 0x2B8490C Offset: 0x2B8490C VA: 0x2B8490C
	public static void setResolveDeepLinkURLs(string[] urls) { }

	// RVA: 0x2B84A5C Offset: 0x2B84A5C VA: 0x2B84A5C
	public static void setOneLinkCustomDomain(string[] domains) { }

	// RVA: 0x2B87F84 Offset: 0x2B87F84 VA: 0x2B87F84
	public static void setIsUpdate(bool isUpdate) { }

	// RVA: 0x2B84BAC Offset: 0x2B84BAC VA: 0x2B84BAC
	public static void setCurrencyCode(string currencyCode) { }

	// RVA: 0x2B84D0C Offset: 0x2B84D0C VA: 0x2B84D0C
	public static void recordLocation(double latitude, double longitude) { }

	// RVA: 0x2B88090 Offset: 0x2B88090 VA: 0x2B88090
	public static void sendEvent(string eventName, Dictionary<string, string> eventValues) { }

	// RVA: 0x2B83D88 Offset: 0x2B83D88 VA: 0x2B83D88
	public static void sendEvent(string eventName, Dictionary<string, string> eventValues, bool shouldCallback, string callBackObjectName) { }

	// RVA: 0x2B84ECC Offset: 0x2B84ECC VA: 0x2B84ECC
	public static void anonymizeUser(bool isDisabled) { }

	// RVA: 0x2B8813C Offset: 0x2B8813C VA: 0x2B8813C
	public static void enableFacebookDeferredApplinks(bool isEnabled) { }

	// RVA: 0x2B88248 Offset: 0x2B88248 VA: 0x2B88248
	public static void setConsumeAFDeepLinks(bool doConsume) { }

	// RVA: 0x2B88354 Offset: 0x2B88354 VA: 0x2B88354
	public static void setPreinstallAttribution(string mediaSource, string campaign, string siteId) { }

	// RVA: 0x2B884A0 Offset: 0x2B884A0 VA: 0x2B884A0
	public static bool isPreInstalledApp() { }

	// RVA: 0x2B885C0 Offset: 0x2B885C0 VA: 0x2B885C0
	public static string getAttributionId() { }

	// RVA: 0x2B85034 Offset: 0x2B85034 VA: 0x2B85034
	public static string getAppsFlyerId() { }

	// RVA: 0x2B886E0 Offset: 0x2B886E0 VA: 0x2B886E0
	public static void validateAndSendInAppPurchase(string publicKey, string signature, string purchaseData, string price, string currency, Dictionary<string, string> additionalParameters, MonoBehaviour gameObject) { }

	// RVA: 0x2B84104 Offset: 0x2B84104 VA: 0x2B84104
	public static bool isSDKStopped() { }

	// RVA: 0x2B851B8 Offset: 0x2B851B8 VA: 0x2B851B8
	public static void setMinTimeBetweenSessions(int seconds) { }

	// RVA: 0x2B85338 Offset: 0x2B85338 VA: 0x2B85338
	public static void setHost(string hostPrefixName, string hostName) { }

	// RVA: 0x2B88944 Offset: 0x2B88944 VA: 0x2B88944
	public static string getHostName() { }

	// RVA: 0x2B88A64 Offset: 0x2B88A64 VA: 0x2B88A64
	public static string getHostPrefix() { }

	// RVA: 0x2B85794 Offset: 0x2B85794 VA: 0x2B85794
	public static void setSharingFilterForAllPartners() { }

	// RVA: 0x2B85910 Offset: 0x2B85910 VA: 0x2B85910
	public static void setSharingFilter(string[] partners) { }

	// RVA: 0x2B85A60 Offset: 0x2B85A60 VA: 0x2B85A60
	public static void getConversionData(string objectName) { }

	// RVA: 0x2B88B84 Offset: 0x2B88B84 VA: 0x2B88B84
	public static void initInAppPurchaseValidatorListener(MonoBehaviour gameObject) { }

	// RVA: 0x2B88CC8 Offset: 0x2B88CC8 VA: 0x2B88CC8
	public static void setCollectOaid(bool isCollect) { }

	// RVA: 0x2B85BC8 Offset: 0x2B85BC8 VA: 0x2B85BC8
	public static void attributeAndOpenStore(string promoted_app_id, string campaign, Dictionary<string, string> userParams) { }

	// RVA: 0x2B85D9C Offset: 0x2B85D9C VA: 0x2B85D9C
	public static void recordCrossPromoteImpression(string appID, string campaign, Dictionary<string, string> parameters) { }

	// RVA: 0x2B85F68 Offset: 0x2B85F68 VA: 0x2B85F68
	public static void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject) { }

	// RVA: 0x2B88DD4 Offset: 0x2B88DD4 VA: 0x2B88DD4
	public static void handlePushNotifications() { }

	// RVA: 0x2B86144 Offset: 0x2B86144 VA: 0x2B86144
	public static void addPushNotificationDeepLinkPath(string[] paths) { }

	// RVA: 0x2B862C0 Offset: 0x2B862C0 VA: 0x2B862C0
	public static void subscribeForDeepLink(string objectName) { }

	// RVA: 0x2B87CD0 Offset: 0x2B87CD0 VA: 0x2B87CD0
	private static AndroidJavaObject getEmailType(EmailCryptType cryptType) { }

	// RVA: 0x2B8789C Offset: 0x2B8789C VA: 0x2B8789C
	private static AndroidJavaObject convertDictionaryToJavaMap(Dictionary<string, string> dictionary) { }

	// RVA: 0x2B88EEC Offset: 0x2B88EEC VA: 0x2B88EEC
	public void .ctor() { }

	// RVA: 0x2B88EF4 Offset: 0x2B88EF4 VA: 0x2B88EF4
	private static void .cctor() { }
}

// Namespace: AppsFlyerSDK

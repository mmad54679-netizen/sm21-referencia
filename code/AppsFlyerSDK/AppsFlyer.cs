// namespace: AppsFlyerSDK
// kind: class
// source: dump.cs lines 354404-354545

public class AppsFlyer : MonoBehaviour // TypeDefIndex: 6112
{
	// Fields
	public static readonly string kAppsFlyerPluginVersion; // 0x0
	public static string CallBackObjectName; // 0x8
	private static EventHandler onRequestResponse; // 0x10
	private static EventHandler onInAppResponse; // 0x18
	private static EventHandler onDeepLinkReceived; // 0x20

	// Methods

	// RVA: 0x2B839C4 Offset: 0x2B839C4 VA: 0x2B839C4
	public static void initSDK(string devKey, string appID) { }

	// RVA: 0x2B83510 Offset: 0x2B83510 VA: 0x2B83510
	public static void initSDK(string devKey, string appID, MonoBehaviour gameObject) { }

	// RVA: 0x2B83600 Offset: 0x2B83600 VA: 0x2B83600
	public static void startSDK() { }

	// RVA: 0x2B83CD8 Offset: 0x2B83CD8 VA: 0x2B83CD8
	public static void sendEvent(string eventName, Dictionary<string, string> eventValues) { }

	// RVA: 0x2B83F38 Offset: 0x2B83F38 VA: 0x2B83F38
	public static void stopSDK(bool isSDKStopped) { }

	// RVA: 0x2B840A8 Offset: 0x2B840A8 VA: 0x2B840A8
	public static bool isSDKStopped() { }

	// RVA: 0x2B84224 Offset: 0x2B84224 VA: 0x2B84224
	public static string getSdkVersion() { }

	// RVA: 0x2B834AC Offset: 0x2B834AC VA: 0x2B834AC
	public static void setIsDebug(bool shouldEnable) { }

	// RVA: 0x2B844AC Offset: 0x2B844AC VA: 0x2B844AC
	public static void setCustomerUserId(string id) { }

	// RVA: 0x2B845FC Offset: 0x2B845FC VA: 0x2B845FC
	public static void setAppInviteOneLinkID(string oneLinkId) { }

	// RVA: 0x2B8474C Offset: 0x2B8474C VA: 0x2B8474C
	public static void setAdditionalData(Dictionary<string, string> customData) { }

	// RVA: 0x2B848A8 Offset: 0x2B848A8 VA: 0x2B848A8
	public static void setResolveDeepLinkURLs(string[] urls) { }

	// RVA: 0x2B849F8 Offset: 0x2B849F8 VA: 0x2B849F8
	public static void setOneLinkCustomDomain(string[] domains) { }

	// RVA: 0x2B84B48 Offset: 0x2B84B48 VA: 0x2B84B48
	public static void setCurrencyCode(string currencyCode) { }

	// RVA: 0x2B84C98 Offset: 0x2B84C98 VA: 0x2B84C98
	public static void recordLocation(double latitude, double longitude) { }

	// RVA: 0x2B84E68 Offset: 0x2B84E68 VA: 0x2B84E68
	public static void anonymizeUser(bool shouldAnonymizeUser) { }

	// RVA: 0x2B84FD8 Offset: 0x2B84FD8 VA: 0x2B84FD8
	public static string getAppsFlyerId() { }

	// RVA: 0x2B85154 Offset: 0x2B85154 VA: 0x2B85154
	public static void setMinTimeBetweenSessions(int seconds) { }

	// RVA: 0x2B852C4 Offset: 0x2B852C4 VA: 0x2B852C4
	public static void setHost(string hostPrefixName, string hostName) { }

	// RVA: 0x2B85450 Offset: 0x2B85450 VA: 0x2B85450
	public static void setUserEmails(EmailCryptType cryptMethod, string[] emails) { }

	// RVA: 0x2B855E8 Offset: 0x2B855E8 VA: 0x2B855E8
	public static void setPhoneNumber(string phoneNumber) { }

	// RVA: 0x2B85738 Offset: 0x2B85738 VA: 0x2B85738
	public static void setSharingFilterForAllPartners() { }

	// RVA: 0x2B858AC Offset: 0x2B858AC VA: 0x2B858AC
	public static void setSharingFilter(string[] partners) { }

	// RVA: 0x2B859FC Offset: 0x2B859FC VA: 0x2B859FC
	public static void getConversionData(string objectName) { }

	// RVA: 0x2B85B4C Offset: 0x2B85B4C VA: 0x2B85B4C
	public static void attributeAndOpenStore(string appID, string campaign, Dictionary<string, string> userParams, MonoBehaviour gameObject) { }

	// RVA: 0x2B85D20 Offset: 0x2B85D20 VA: 0x2B85D20
	public static void recordCrossPromoteImpression(string appID, string campaign, Dictionary<string, string> parameters) { }

	// RVA: 0x2B85EF4 Offset: 0x2B85EF4 VA: 0x2B85EF4
	public static void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject) { }

	// RVA: 0x2B860E0 Offset: 0x2B860E0 VA: 0x2B860E0
	public static void addPushNotificationDeepLinkPath(string[] paths) { }

	// RVA: 0x2B86230 Offset: 0x2B86230 VA: 0x2B86230
	public static void subscribeForDeepLink() { }

	// RVA: 0x2B863AC Offset: 0x2B863AC VA: 0x2B863AC
	public static void add_OnRequestResponse(EventHandler value) { }

	// RVA: 0x2B86450 Offset: 0x2B86450 VA: 0x2B86450
	public static void remove_OnRequestResponse(EventHandler value) { }

	// RVA: 0x2B864F4 Offset: 0x2B864F4 VA: 0x2B864F4
	public static void add_OnInAppResponse(EventHandler value) { }

	// RVA: 0x2B86598 Offset: 0x2B86598 VA: 0x2B86598
	public static void remove_OnInAppResponse(EventHandler value) { }

	// RVA: 0x2B8663C Offset: 0x2B8663C VA: 0x2B8663C
	public static void add_OnDeepLinkReceived(EventHandler value) { }

	// RVA: 0x2B866E0 Offset: 0x2B866E0 VA: 0x2B866E0
	public static void remove_OnDeepLinkReceived(EventHandler value) { }

	// RVA: 0x2B86784 Offset: 0x2B86784 VA: 0x2B86784
	public void inAppResponseReceived(string response) { }

	// RVA: 0x2B86AB0 Offset: 0x2B86AB0 VA: 0x2B86AB0
	public void requestResponseReceived(string response) { }

	// RVA: 0x2B86B80 Offset: 0x2B86B80 VA: 0x2B86B80
	public void onDeepLinking(string response) { }

	// RVA: 0x2B86854 Offset: 0x2B86854 VA: 0x2B86854
	private static AppsFlyerRequestEventArgs parseRequestCallback(string response) { }

	// RVA: 0x2B837D8 Offset: 0x2B837D8 VA: 0x2B837D8
	public static Dictionary<string, object> CallbackStringToDictionary(string str) { }

	// RVA: 0x2B83714 Offset: 0x2B83714 VA: 0x2B83714
	public static void AFLog(string methodName, string str) { }

	// RVA: 0x2B870D0 Offset: 0x2B870D0 VA: 0x2B870D0
	public void .ctor() { }

	// RVA: 0x2B870D8 Offset: 0x2B870D8 VA: 0x2B870D8
	private static void .cctor() { }
}

// Namespace: AppsFlyerSDK

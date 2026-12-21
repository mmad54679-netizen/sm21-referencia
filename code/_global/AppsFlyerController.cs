// namespace: (global)
// kind: class
// source: dump.cs lines 433472-433540

public class AppsFlyerController : MonoBehaviour, IAppsFlyerConversionData // TypeDefIndex: 8105
{
	// Fields
	private bool isSetUp; // 0x18
	private bool isDebug; // 0x19
	[CompilerGeneratedAttribute] // RVA: 0xE3D648 Offset: 0xE3D648 VA: 0xE3D648
	private static AppsFlyerController <Instance>k__BackingField; // 0x0
	public const string appsFlyerDevKey_EU = "Cn3nHZLTH9ZyRBy7KWBMkQ";
	public const string appsFlyerIOSAppstoreID_EU = "1499328884";
	public const string appsFlyerDevKey_CHINA = "";
	public const string appsFlyerIOSAppstoreID_CHINA = "Cn3nHZLTH9ZyRBy7KWBMkQ";

	// Properties
	public static AppsFlyerController Instance { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4B720 Offset: 0xE4B720 VA: 0xE4B720
	// RVA: 0x13161C8 Offset: 0x13161C8 VA: 0x13161C8
	public static AppsFlyerController get_Instance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4B730 Offset: 0xE4B730 VA: 0xE4B730
	// RVA: 0x1316218 Offset: 0x1316218 VA: 0x1316218
	private static void set_Instance(AppsFlyerController value) { }

	// RVA: 0x131626C Offset: 0x131626C VA: 0x131626C
	private void Awake() { }

	// RVA: 0x131642C Offset: 0x131642C VA: 0x131642C
	public void SetupAppsFlyer() { }

	// RVA: 0x13165AC Offset: 0x13165AC VA: 0x13165AC
	public void SetupAppsFlyerMethod() { }

	// RVA: 0x1316698 Offset: 0x1316698 VA: 0x1316698
	private void SetupAppsFlyerSoccerManager() { }

	// RVA: 0x1316768 Offset: 0x1316768 VA: 0x1316768
	private void SetupAppsFlyerCrazySports() { }

	// RVA: 0x1316524 Offset: 0x1316524 VA: 0x1316524
	public void SetCustomerUserID(string customerID) { }

	// RVA: 0x13167E8 Offset: 0x13167E8 VA: 0x13167E8
	public void TrackEvent(string eventName, string paramName, string paramValue) { }

	// RVA: 0x13168D8 Offset: 0x13168D8 VA: 0x13168D8
	public void TrackEvent(string eventName, Dictionary<string, string> eventDictionary) { }

	// RVA: 0x131697C Offset: 0x131697C VA: 0x131697C
	public void TrackValuelessEvent(string eventName) { }

	// RVA: 0x1316A64 Offset: 0x1316A64 VA: 0x1316A64 Slot: 4
	public void onConversionDataSuccess(string conversionData) { }

	// RVA: 0x1316AE4 Offset: 0x1316AE4 VA: 0x1316AE4 Slot: 5
	public void onConversionDataFail(string error) { }

	// RVA: 0x1316B58 Offset: 0x1316B58 VA: 0x1316B58 Slot: 6
	public void onAppOpenAttribution(string attributionData) { }

	// RVA: 0x1316BD8 Offset: 0x1316BD8 VA: 0x1316BD8 Slot: 7
	public void onAppOpenAttributionFailure(string error) { }

	// RVA: 0x1316C4C Offset: 0x1316C4C VA: 0x1316C4C
	public void .ctor() { }
}

// Namespace: 

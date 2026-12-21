// namespace: (global)
// kind: class
// source: dump.cs lines 354371-354403

public class AppsFlyerObjectScript : MonoBehaviour, IAppsFlyerConversionData // TypeDefIndex: 6111
{
	// Fields
	public string devKey; // 0x18
	public string appID; // 0x20
	public bool isDebug; // 0x28
	public bool getConversionData; // 0x29

	// Methods

	// RVA: 0x2B83400 Offset: 0x2B83400 VA: 0x2B83400
	private void Start() { }

	// RVA: 0x2B83698 Offset: 0x2B83698 VA: 0x2B83698
	private void Update() { }

	// RVA: 0x2B8369C Offset: 0x2B8369C VA: 0x2B8369C Slot: 4
	public void onConversionDataSuccess(string conversionData) { }

	// RVA: 0x2B83864 Offset: 0x2B83864 VA: 0x2B83864 Slot: 5
	public void onConversionDataFail(string error) { }

	// RVA: 0x2B838D4 Offset: 0x2B838D4 VA: 0x2B838D4 Slot: 6
	public void onAppOpenAttribution(string attributionData) { }

	// RVA: 0x2B8394C Offset: 0x2B8394C VA: 0x2B8394C Slot: 7
	public void onAppOpenAttributionFailure(string error) { }

	// RVA: 0x2B839BC Offset: 0x2B839BC VA: 0x2B839BC
	public void .ctor() { }
}

// Namespace: AppsFlyerSDK

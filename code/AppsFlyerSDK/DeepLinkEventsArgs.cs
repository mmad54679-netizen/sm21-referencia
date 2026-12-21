// namespace: AppsFlyerSDK
// kind: class
// source: dump.cs lines 354759-354828

public class DeepLinkEventsArgs : EventArgs // TypeDefIndex: 6116
{
	// Fields
	public Dictionary<string, object> deepLink; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE054E8 Offset: 0xE054E8 VA: 0xE054E8
	private readonly DeepLinkStatus <status>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE054F8 Offset: 0xE054F8 VA: 0xE054F8
	private readonly DeepLinkError <error>k__BackingField; // 0x1C

	// Properties
	public DeepLinkStatus status { get; }
	public DeepLinkError error { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE05528 Offset: 0xE05528 VA: 0xE05528
	// RVA: 0x2B88F7C Offset: 0x2B88F7C VA: 0x2B88F7C
	public DeepLinkStatus get_status() { }

	[CompilerGeneratedAttribute] // RVA: 0xE05538 Offset: 0xE05538 VA: 0xE05538
	// RVA: 0x2B88F84 Offset: 0x2B88F84 VA: 0x2B88F84
	public DeepLinkError get_error() { }

	// RVA: 0x2B88F8C Offset: 0x2B88F8C VA: 0x2B88F8C
	public string getMatchType() { }

	// RVA: 0x2B890A0 Offset: 0x2B890A0 VA: 0x2B890A0
	public string getDeepLinkValue() { }

	// RVA: 0x2B890F0 Offset: 0x2B890F0 VA: 0x2B890F0
	public string getClickHttpReferrer() { }

	// RVA: 0x2B89140 Offset: 0x2B89140 VA: 0x2B89140
	public string getMediaSource() { }

	// RVA: 0x2B89190 Offset: 0x2B89190 VA: 0x2B89190
	public string getCampaign() { }

	// RVA: 0x2B891E0 Offset: 0x2B891E0 VA: 0x2B891E0
	public string getCampaignId() { }

	// RVA: 0x2B89230 Offset: 0x2B89230 VA: 0x2B89230
	public string getAfSub1() { }

	// RVA: 0x2B89280 Offset: 0x2B89280 VA: 0x2B89280
	public string getAfSub2() { }

	// RVA: 0x2B892D0 Offset: 0x2B892D0 VA: 0x2B892D0
	public string getAfSub3() { }

	// RVA: 0x2B89320 Offset: 0x2B89320 VA: 0x2B89320
	public string getAfSub4() { }

	// RVA: 0x2B89370 Offset: 0x2B89370 VA: 0x2B89370
	public string getAfSub5() { }

	// RVA: 0x2B893C0 Offset: 0x2B893C0 VA: 0x2B893C0
	public bool isDeferred() { }

	// RVA: 0x2B89550 Offset: 0x2B89550 VA: 0x2B89550
	public Dictionary<string, object> getDeepLinkDictionary() { }

	// RVA: 0x2B86C50 Offset: 0x2B86C50 VA: 0x2B86C50
	public void .ctor(string str) { }

	// RVA: 0x2B88FDC Offset: 0x2B88FDC VA: 0x2B88FDC
	private string getDeepLinkParameter(string name) { }
}

// Namespace: AppsFlyerSDK

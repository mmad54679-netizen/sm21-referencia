// namespace: (global)
// kind: class
// source: dump.cs lines 442526-443461

public class IronSourceEvents : MonoBehaviour // TypeDefIndex: 8435
{
	// Fields
	private const string ERROR_CODE = "error_code";
	private const string ERROR_DESCRIPTION = "error_description";
	private const string INSTANCE_ID_KEY = "instanceId";
	private const string PLACEMENT_KEY = "placement";
	[CompilerGeneratedAttribute] // RVA: 0xE3DCD0 Offset: 0xE3DCD0 VA: 0xE3DCD0
	private static Action<IronSourceError> _onRewardedVideoAdShowFailedEvent; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE3DCE0 Offset: 0xE3DCE0 VA: 0xE3DCE0
	private static Action _onRewardedVideoAdOpenedEvent; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE3DCF0 Offset: 0xE3DCF0 VA: 0xE3DCF0
	private static Action _onRewardedVideoAdClosedEvent; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE3DD00 Offset: 0xE3DD00 VA: 0xE3DD00
	private static Action _onRewardedVideoAdStartedEvent; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE3DD10 Offset: 0xE3DD10 VA: 0xE3DD10
	private static Action _onRewardedVideoAdEndedEvent; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE3DD20 Offset: 0xE3DD20 VA: 0xE3DD20
	private static Action<IronSourcePlacement> _onRewardedVideoAdRewardedEvent; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE3DD30 Offset: 0xE3DD30 VA: 0xE3DD30
	private static Action<IronSourcePlacement> _onRewardedVideoAdClickedEvent; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE3DD40 Offset: 0xE3DD40 VA: 0xE3DD40
	private static Action<bool> _onRewardedVideoAvailabilityChangedEvent; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE3DD50 Offset: 0xE3DD50 VA: 0xE3DD50
	private static Action<string> _onRewardedVideoAdLoadedDemandOnlyEvent; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE3DD60 Offset: 0xE3DD60 VA: 0xE3DD60
	private static Action<string, IronSourceError> _onRewardedVideoAdLoadFailedDemandOnlyEvent; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE3DD70 Offset: 0xE3DD70 VA: 0xE3DD70
	private static Action<string> _onRewardedVideoAdOpenedDemandOnlyEvent; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE3DD80 Offset: 0xE3DD80 VA: 0xE3DD80
	private static Action<string> _onRewardedVideoAdClosedDemandOnlyEvent; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE3DD90 Offset: 0xE3DD90 VA: 0xE3DD90
	private static Action<string> _onRewardedVideoAdRewardedDemandOnlyEvent; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE3DDA0 Offset: 0xE3DDA0 VA: 0xE3DDA0
	private static Action<string, IronSourceError> _onRewardedVideoAdShowFailedDemandOnlyEvent; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE3DDB0 Offset: 0xE3DDB0 VA: 0xE3DDB0
	private static Action<string> _onRewardedVideoAdClickedDemandOnlyEvent; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE3DDC0 Offset: 0xE3DDC0 VA: 0xE3DDC0
	private static Action _onInterstitialAdReadyEvent; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE3DDD0 Offset: 0xE3DDD0 VA: 0xE3DDD0
	private static Action<IronSourceError> _onInterstitialAdLoadFailedEvent; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE3DDE0 Offset: 0xE3DDE0 VA: 0xE3DDE0
	private static Action _onInterstitialAdOpenedEvent; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE3DDF0 Offset: 0xE3DDF0 VA: 0xE3DDF0
	private static Action _onInterstitialAdClosedEvent; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE3DE00 Offset: 0xE3DE00 VA: 0xE3DE00
	private static Action _onInterstitialAdShowSucceededEvent; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE3DE10 Offset: 0xE3DE10 VA: 0xE3DE10
	private static Action<IronSourceError> _onInterstitialAdShowFailedEvent; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE3DE20 Offset: 0xE3DE20 VA: 0xE3DE20
	private static Action _onInterstitialAdClickedEvent; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE3DE30 Offset: 0xE3DE30 VA: 0xE3DE30
	private static Action<string> _onInterstitialAdReadyDemandOnlyEvent; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE3DE40 Offset: 0xE3DE40 VA: 0xE3DE40
	private static Action<string, IronSourceError> _onInterstitialAdLoadFailedDemandOnlyEvent; // 0xB8
	[CompilerGeneratedAttribute] // RVA: 0xE3DE50 Offset: 0xE3DE50 VA: 0xE3DE50
	private static Action<string> _onInterstitialAdOpenedDemandOnlyEvent; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE3DE60 Offset: 0xE3DE60 VA: 0xE3DE60
	private static Action<string> _onInterstitialAdClosedDemandOnlyEvent; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE3DE70 Offset: 0xE3DE70 VA: 0xE3DE70
	private static Action<string, IronSourceError> _onInterstitialAdShowFailedDemandOnlyEvent; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE3DE80 Offset: 0xE3DE80 VA: 0xE3DE80
	private static Action<string> _onInterstitialAdClickedDemandOnlyEvent; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE3DE90 Offset: 0xE3DE90 VA: 0xE3DE90
	private static Action _onOfferwallOpenedEvent; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xE3DEA0 Offset: 0xE3DEA0 VA: 0xE3DEA0
	private static Action<IronSourceError> _onOfferwallShowFailedEvent; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xE3DEB0 Offset: 0xE3DEB0 VA: 0xE3DEB0
	private static Action _onOfferwallClosedEvent; // 0xF0
	[CompilerGeneratedAttribute] // RVA: 0xE3DEC0 Offset: 0xE3DEC0 VA: 0xE3DEC0
	private static Action<IronSourceError> _onGetOfferwallCreditsFailedEvent; // 0xF8
	[CompilerGeneratedAttribute] // RVA: 0xE3DED0 Offset: 0xE3DED0 VA: 0xE3DED0
	private static Action<Dictionary<string, object>> _onOfferwallAdCreditedEvent; // 0x100
	[CompilerGeneratedAttribute] // RVA: 0xE3DEE0 Offset: 0xE3DEE0 VA: 0xE3DEE0
	private static Action<bool> _onOfferwallAvailableEvent; // 0x108
	[CompilerGeneratedAttribute] // RVA: 0xE3DEF0 Offset: 0xE3DEF0 VA: 0xE3DEF0
	private static Action _onBannerAdLoadedEvent; // 0x110
	[CompilerGeneratedAttribute] // RVA: 0xE3DF00 Offset: 0xE3DF00 VA: 0xE3DF00
	private static Action<IronSourceError> _onBannerAdLoadFailedEvent; // 0x118
	[CompilerGeneratedAttribute] // RVA: 0xE3DF10 Offset: 0xE3DF10 VA: 0xE3DF10
	private static Action _onBannerAdClickedEvent; // 0x120
	[CompilerGeneratedAttribute] // RVA: 0xE3DF20 Offset: 0xE3DF20 VA: 0xE3DF20
	private static Action _onBannerAdScreenPresentedEvent; // 0x128
	[CompilerGeneratedAttribute] // RVA: 0xE3DF30 Offset: 0xE3DF30 VA: 0xE3DF30
	private static Action _onBannerAdScreenDismissedEvent; // 0x130
	[CompilerGeneratedAttribute] // RVA: 0xE3DF40 Offset: 0xE3DF40 VA: 0xE3DF40
	private static Action _onBannerAdLeftApplicationEvent; // 0x138
	[CompilerGeneratedAttribute] // RVA: 0xE3DF50 Offset: 0xE3DF50 VA: 0xE3DF50
	private static Action<string> _onSegmentReceivedEvent; // 0x140
	[CompilerGeneratedAttribute] // RVA: 0xE3DF60 Offset: 0xE3DF60 VA: 0xE3DF60
	private static Action<IronSourceImpressionData> _onImpressionSuccessEvent; // 0x148
	[CompilerGeneratedAttribute] // RVA: 0xE3DF70 Offset: 0xE3DF70 VA: 0xE3DF70
	private static Action<string, IronSourceError> _onConsentViewDidFailToLoadWithErrorEvent; // 0x150
	[CompilerGeneratedAttribute] // RVA: 0xE3DF80 Offset: 0xE3DF80 VA: 0xE3DF80
	private static Action<string, IronSourceError> _onConsentViewDidFailToShowWithErrorEvent; // 0x158
	[CompilerGeneratedAttribute] // RVA: 0xE3DF90 Offset: 0xE3DF90 VA: 0xE3DF90
	private static Action<string> _onConsentViewDidAcceptEvent; // 0x160
	[CompilerGeneratedAttribute] // RVA: 0xE3DFA0 Offset: 0xE3DFA0 VA: 0xE3DFA0
	private static Action<string> _onConsentViewDidDismissEvent; // 0x168
	[CompilerGeneratedAttribute] // RVA: 0xE3DFB0 Offset: 0xE3DFB0 VA: 0xE3DFB0
	private static Action<string> _onConsentViewDidLoadSuccessEvent; // 0x170
	[CompilerGeneratedAttribute] // RVA: 0xE3DFC0 Offset: 0xE3DFC0 VA: 0xE3DFC0
	private static Action<string> _onConsentViewDidShowSuccessEvent; // 0x178

	// Methods

	// RVA: 0x1C01DB8 Offset: 0x1C01DB8 VA: 0x1C01DB8
	private void Awake() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C4E8 Offset: 0xE4C4E8 VA: 0xE4C4E8
	// RVA: 0x1C01E5C Offset: 0x1C01E5C VA: 0x1C01E5C
	private static void add__onRewardedVideoAdShowFailedEvent(Action<IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C4F8 Offset: 0xE4C4F8 VA: 0xE4C4F8
	// RVA: 0x1C01F10 Offset: 0x1C01F10 VA: 0x1C01F10
	private static void remove__onRewardedVideoAdShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C003A0 Offset: 0x1C003A0 VA: 0x1C003A0
	public static void add_onRewardedVideoAdShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C01FC4 Offset: 0x1C01FC4 VA: 0x1C01FC4
	public static void remove_onRewardedVideoAdShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C02054 Offset: 0x1C02054 VA: 0x1C02054
	public void onRewardedVideoAdShowFailed(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C508 Offset: 0xE4C508 VA: 0xE4C508
	// RVA: 0x1C02324 Offset: 0x1C02324 VA: 0x1C02324
	private static void add__onRewardedVideoAdOpenedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C518 Offset: 0xE4C518 VA: 0xE4C518
	// RVA: 0x1C023DC Offset: 0x1C023DC VA: 0x1C023DC
	private static void remove__onRewardedVideoAdOpenedEvent(Action value) { }

	// RVA: 0x1C00058 Offset: 0x1C00058 VA: 0x1C00058
	public static void add_onRewardedVideoAdOpenedEvent(Action value) { }

	// RVA: 0x1C02494 Offset: 0x1C02494 VA: 0x1C02494
	public static void remove_onRewardedVideoAdOpenedEvent(Action value) { }

	// RVA: 0x1C02524 Offset: 0x1C02524 VA: 0x1C02524
	public void onRewardedVideoAdOpened(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C528 Offset: 0xE4C528 VA: 0xE4C528
	// RVA: 0x1C02588 Offset: 0x1C02588 VA: 0x1C02588
	private static void add__onRewardedVideoAdClosedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C538 Offset: 0xE4C538 VA: 0xE4C538
	// RVA: 0x1C02640 Offset: 0x1C02640 VA: 0x1C02640
	private static void remove__onRewardedVideoAdClosedEvent(Action value) { }

	// RVA: 0x1C000E4 Offset: 0x1C000E4 VA: 0x1C000E4
	public static void add_onRewardedVideoAdClosedEvent(Action value) { }

	// RVA: 0x1C026F8 Offset: 0x1C026F8 VA: 0x1C026F8
	public static void remove_onRewardedVideoAdClosedEvent(Action value) { }

	// RVA: 0x1C02788 Offset: 0x1C02788 VA: 0x1C02788
	public void onRewardedVideoAdClosed(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C548 Offset: 0xE4C548 VA: 0xE4C548
	// RVA: 0x1C027EC Offset: 0x1C027EC VA: 0x1C027EC
	private static void add__onRewardedVideoAdStartedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C558 Offset: 0xE4C558 VA: 0xE4C558
	// RVA: 0x1C028A4 Offset: 0x1C028A4 VA: 0x1C028A4
	private static void remove__onRewardedVideoAdStartedEvent(Action value) { }

	// RVA: 0x1C001FC Offset: 0x1C001FC VA: 0x1C001FC
	public static void add_onRewardedVideoAdStartedEvent(Action value) { }

	// RVA: 0x1C0295C Offset: 0x1C0295C VA: 0x1C0295C
	public static void remove_onRewardedVideoAdStartedEvent(Action value) { }

	// RVA: 0x1C029EC Offset: 0x1C029EC VA: 0x1C029EC
	public void onRewardedVideoAdStarted(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C568 Offset: 0xE4C568 VA: 0xE4C568
	// RVA: 0x1C02A50 Offset: 0x1C02A50 VA: 0x1C02A50
	private static void add__onRewardedVideoAdEndedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C578 Offset: 0xE4C578 VA: 0xE4C578
	// RVA: 0x1C02B08 Offset: 0x1C02B08 VA: 0x1C02B08
	private static void remove__onRewardedVideoAdEndedEvent(Action value) { }

	// RVA: 0x1C00288 Offset: 0x1C00288 VA: 0x1C00288
	public static void add_onRewardedVideoAdEndedEvent(Action value) { }

	// RVA: 0x1C02BC0 Offset: 0x1C02BC0 VA: 0x1C02BC0
	public static void remove_onRewardedVideoAdEndedEvent(Action value) { }

	// RVA: 0x1C02C50 Offset: 0x1C02C50 VA: 0x1C02C50
	public void onRewardedVideoAdEnded(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C588 Offset: 0xE4C588 VA: 0xE4C588
	// RVA: 0x1C02CB4 Offset: 0x1C02CB4 VA: 0x1C02CB4
	private static void add__onRewardedVideoAdRewardedEvent(Action<IronSourcePlacement> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C598 Offset: 0xE4C598 VA: 0xE4C598
	// RVA: 0x1C02D6C Offset: 0x1C02D6C VA: 0x1C02D6C
	private static void remove__onRewardedVideoAdRewardedEvent(Action<IronSourcePlacement> value) { }

	// RVA: 0x1C00314 Offset: 0x1C00314 VA: 0x1C00314
	public static void add_onRewardedVideoAdRewardedEvent(Action<IronSourcePlacement> value) { }

	// RVA: 0x1C02E24 Offset: 0x1C02E24 VA: 0x1C02E24
	public static void remove_onRewardedVideoAdRewardedEvent(Action<IronSourcePlacement> value) { }

	// RVA: 0x1C02EB4 Offset: 0x1C02EB4 VA: 0x1C02EB4
	public void onRewardedVideoAdRewarded(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C5A8 Offset: 0xE4C5A8 VA: 0xE4C5A8
	// RVA: 0x1C03138 Offset: 0x1C03138 VA: 0x1C03138
	private static void add__onRewardedVideoAdClickedEvent(Action<IronSourcePlacement> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C5B8 Offset: 0xE4C5B8 VA: 0xE4C5B8
	// RVA: 0x1C031F0 Offset: 0x1C031F0 VA: 0x1C031F0
	private static void remove__onRewardedVideoAdClickedEvent(Action<IronSourcePlacement> value) { }

	// RVA: 0x1C0042C Offset: 0x1C0042C VA: 0x1C0042C
	public static void add_onRewardedVideoAdClickedEvent(Action<IronSourcePlacement> value) { }

	// RVA: 0x1C032A8 Offset: 0x1C032A8 VA: 0x1C032A8
	public static void remove_onRewardedVideoAdClickedEvent(Action<IronSourcePlacement> value) { }

	// RVA: 0x1C03338 Offset: 0x1C03338 VA: 0x1C03338
	public void onRewardedVideoAdClicked(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C5C8 Offset: 0xE4C5C8 VA: 0xE4C5C8
	// RVA: 0x1C033CC Offset: 0x1C033CC VA: 0x1C033CC
	private static void add__onRewardedVideoAvailabilityChangedEvent(Action<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C5D8 Offset: 0xE4C5D8 VA: 0xE4C5D8
	// RVA: 0x1C03484 Offset: 0x1C03484 VA: 0x1C03484
	private static void remove__onRewardedVideoAvailabilityChangedEvent(Action<bool> value) { }

	// RVA: 0x1C00170 Offset: 0x1C00170 VA: 0x1C00170
	public static void add_onRewardedVideoAvailabilityChangedEvent(Action<bool> value) { }

	// RVA: 0x1C0353C Offset: 0x1C0353C VA: 0x1C0353C
	public static void remove_onRewardedVideoAvailabilityChangedEvent(Action<bool> value) { }

	// RVA: 0x1C035CC Offset: 0x1C035CC VA: 0x1C035CC
	public void onRewardedVideoAvailabilityChanged(string stringAvailable) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C5E8 Offset: 0xE4C5E8 VA: 0xE4C5E8
	// RVA: 0x1C0365C Offset: 0x1C0365C VA: 0x1C0365C
	private static void add__onRewardedVideoAdLoadedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C5F8 Offset: 0xE4C5F8 VA: 0xE4C5F8
	// RVA: 0x1C03714 Offset: 0x1C03714 VA: 0x1C03714
	private static void remove__onRewardedVideoAdLoadedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C005D0 Offset: 0x1C005D0 VA: 0x1C005D0
	public static void add_onRewardedVideoAdLoadedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C037CC Offset: 0x1C037CC VA: 0x1C037CC
	public static void remove_onRewardedVideoAdLoadedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C0385C Offset: 0x1C0385C VA: 0x1C0385C
	public void onRewardedVideoAdLoadedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C608 Offset: 0xE4C608 VA: 0xE4C608
	// RVA: 0x1C038D0 Offset: 0x1C038D0 VA: 0x1C038D0
	private static void add__onRewardedVideoAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C618 Offset: 0xE4C618 VA: 0xE4C618
	// RVA: 0x1C03988 Offset: 0x1C03988 VA: 0x1C03988
	private static void remove__onRewardedVideoAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C00800 Offset: 0x1C00800 VA: 0x1C00800
	public static void add_onRewardedVideoAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C03A40 Offset: 0x1C03A40 VA: 0x1C03A40
	public static void remove_onRewardedVideoAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C03AD0 Offset: 0x1C03AD0 VA: 0x1C03AD0
	public void onRewardedVideoAdLoadFailedDemandOnly(string args) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C628 Offset: 0xE4C628 VA: 0xE4C628
	// RVA: 0x1C03C10 Offset: 0x1C03C10 VA: 0x1C03C10
	private static void add__onRewardedVideoAdOpenedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C638 Offset: 0xE4C638 VA: 0xE4C638
	// RVA: 0x1C03CC8 Offset: 0x1C03CC8 VA: 0x1C03CC8
	private static void remove__onRewardedVideoAdOpenedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C004B8 Offset: 0x1C004B8 VA: 0x1C004B8
	public static void add_onRewardedVideoAdOpenedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C03D80 Offset: 0x1C03D80 VA: 0x1C03D80
	public static void remove_onRewardedVideoAdOpenedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C03E10 Offset: 0x1C03E10 VA: 0x1C03E10
	public void onRewardedVideoAdOpenedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C648 Offset: 0xE4C648 VA: 0xE4C648
	// RVA: 0x1C03E84 Offset: 0x1C03E84 VA: 0x1C03E84
	private static void add__onRewardedVideoAdClosedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C658 Offset: 0xE4C658 VA: 0xE4C658
	// RVA: 0x1C03F3C Offset: 0x1C03F3C VA: 0x1C03F3C
	private static void remove__onRewardedVideoAdClosedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C00544 Offset: 0x1C00544 VA: 0x1C00544
	public static void add_onRewardedVideoAdClosedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C03FF4 Offset: 0x1C03FF4 VA: 0x1C03FF4
	public static void remove_onRewardedVideoAdClosedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C04084 Offset: 0x1C04084 VA: 0x1C04084
	public void onRewardedVideoAdClosedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C668 Offset: 0xE4C668 VA: 0xE4C668
	// RVA: 0x1C040F8 Offset: 0x1C040F8 VA: 0x1C040F8
	private static void add__onRewardedVideoAdRewardedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C678 Offset: 0xE4C678 VA: 0xE4C678
	// RVA: 0x1C041B0 Offset: 0x1C041B0 VA: 0x1C041B0
	private static void remove__onRewardedVideoAdRewardedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C0065C Offset: 0x1C0065C VA: 0x1C0065C
	public static void add_onRewardedVideoAdRewardedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C04268 Offset: 0x1C04268 VA: 0x1C04268
	public static void remove_onRewardedVideoAdRewardedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C042F8 Offset: 0x1C042F8 VA: 0x1C042F8
	public void onRewardedVideoAdRewardedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C688 Offset: 0xE4C688 VA: 0xE4C688
	// RVA: 0x1C0436C Offset: 0x1C0436C VA: 0x1C0436C
	private static void add__onRewardedVideoAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C698 Offset: 0xE4C698 VA: 0xE4C698
	// RVA: 0x1C04424 Offset: 0x1C04424 VA: 0x1C04424
	private static void remove__onRewardedVideoAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C006E8 Offset: 0x1C006E8 VA: 0x1C006E8
	public static void add_onRewardedVideoAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C044DC Offset: 0x1C044DC VA: 0x1C044DC
	public static void remove_onRewardedVideoAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C0456C Offset: 0x1C0456C VA: 0x1C0456C
	public void onRewardedVideoAdShowFailedDemandOnly(string args) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C6A8 Offset: 0xE4C6A8 VA: 0xE4C6A8
	// RVA: 0x1C046AC Offset: 0x1C046AC VA: 0x1C046AC
	private static void add__onRewardedVideoAdClickedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C6B8 Offset: 0xE4C6B8 VA: 0xE4C6B8
	// RVA: 0x1C04764 Offset: 0x1C04764 VA: 0x1C04764
	private static void remove__onRewardedVideoAdClickedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C00774 Offset: 0x1C00774 VA: 0x1C00774
	public static void add_onRewardedVideoAdClickedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C0481C Offset: 0x1C0481C VA: 0x1C0481C
	public static void remove_onRewardedVideoAdClickedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C048AC Offset: 0x1C048AC VA: 0x1C048AC
	public void onRewardedVideoAdClickedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C6C8 Offset: 0xE4C6C8 VA: 0xE4C6C8
	// RVA: 0x1C04920 Offset: 0x1C04920 VA: 0x1C04920
	private static void add__onInterstitialAdReadyEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C6D8 Offset: 0xE4C6D8 VA: 0xE4C6D8
	// RVA: 0x1C049D8 Offset: 0x1C049D8 VA: 0x1C049D8
	private static void remove__onInterstitialAdReadyEvent(Action value) { }

	// RVA: 0x1C00BD4 Offset: 0x1C00BD4 VA: 0x1C00BD4
	public static void add_onInterstitialAdReadyEvent(Action value) { }

	// RVA: 0x1C04A90 Offset: 0x1C04A90 VA: 0x1C04A90
	public static void remove_onInterstitialAdReadyEvent(Action value) { }

	// RVA: 0x1C04B20 Offset: 0x1C04B20 VA: 0x1C04B20
	public void onInterstitialAdReady() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C6E8 Offset: 0xE4C6E8 VA: 0xE4C6E8
	// RVA: 0x1C04B84 Offset: 0x1C04B84 VA: 0x1C04B84
	private static void add__onInterstitialAdLoadFailedEvent(Action<IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C6F8 Offset: 0xE4C6F8 VA: 0xE4C6F8
	// RVA: 0x1C04C3C Offset: 0x1C04C3C VA: 0x1C04C3C
	private static void remove__onInterstitialAdLoadFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C00C60 Offset: 0x1C00C60 VA: 0x1C00C60
	public static void add_onInterstitialAdLoadFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C04CF4 Offset: 0x1C04CF4 VA: 0x1C04CF4
	public static void remove_onInterstitialAdLoadFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C04D84 Offset: 0x1C04D84 VA: 0x1C04D84
	public void onInterstitialAdLoadFailed(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C708 Offset: 0xE4C708 VA: 0xE4C708
	// RVA: 0x1C04E18 Offset: 0x1C04E18 VA: 0x1C04E18
	private static void add__onInterstitialAdOpenedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C718 Offset: 0xE4C718 VA: 0xE4C718
	// RVA: 0x1C04ED0 Offset: 0x1C04ED0 VA: 0x1C04ED0
	private static void remove__onInterstitialAdOpenedEvent(Action value) { }

	// RVA: 0x1C00E90 Offset: 0x1C00E90 VA: 0x1C00E90
	public static void add_onInterstitialAdOpenedEvent(Action value) { }

	// RVA: 0x1C04F88 Offset: 0x1C04F88 VA: 0x1C04F88
	public static void remove_onInterstitialAdOpenedEvent(Action value) { }

	// RVA: 0x1C05018 Offset: 0x1C05018 VA: 0x1C05018
	public void onInterstitialAdOpened(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C728 Offset: 0xE4C728 VA: 0xE4C728
	// RVA: 0x1C0507C Offset: 0x1C0507C VA: 0x1C0507C
	private static void add__onInterstitialAdClosedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C738 Offset: 0xE4C738 VA: 0xE4C738
	// RVA: 0x1C05134 Offset: 0x1C05134 VA: 0x1C05134
	private static void remove__onInterstitialAdClosedEvent(Action value) { }

	// RVA: 0x1C00F1C Offset: 0x1C00F1C VA: 0x1C00F1C
	public static void add_onInterstitialAdClosedEvent(Action value) { }

	// RVA: 0x1C051EC Offset: 0x1C051EC VA: 0x1C051EC
	public static void remove_onInterstitialAdClosedEvent(Action value) { }

	// RVA: 0x1C0527C Offset: 0x1C0527C VA: 0x1C0527C
	public void onInterstitialAdClosed(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C748 Offset: 0xE4C748 VA: 0xE4C748
	// RVA: 0x1C052E0 Offset: 0x1C052E0 VA: 0x1C052E0
	private static void add__onInterstitialAdShowSucceededEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C758 Offset: 0xE4C758 VA: 0xE4C758
	// RVA: 0x1C05398 Offset: 0x1C05398 VA: 0x1C05398
	private static void remove__onInterstitialAdShowSucceededEvent(Action value) { }

	// RVA: 0x1C00CEC Offset: 0x1C00CEC VA: 0x1C00CEC
	public static void add_onInterstitialAdShowSucceededEvent(Action value) { }

	// RVA: 0x1C05450 Offset: 0x1C05450 VA: 0x1C05450
	public static void remove_onInterstitialAdShowSucceededEvent(Action value) { }

	// RVA: 0x1C054E0 Offset: 0x1C054E0 VA: 0x1C054E0
	public void onInterstitialAdShowSucceeded(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C768 Offset: 0xE4C768 VA: 0xE4C768
	// RVA: 0x1C05544 Offset: 0x1C05544 VA: 0x1C05544
	private static void add__onInterstitialAdShowFailedEvent(Action<IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C778 Offset: 0xE4C778 VA: 0xE4C778
	// RVA: 0x1C055FC Offset: 0x1C055FC VA: 0x1C055FC
	private static void remove__onInterstitialAdShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C00D78 Offset: 0x1C00D78 VA: 0x1C00D78
	public static void add_onInterstitialAdShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C056B4 Offset: 0x1C056B4 VA: 0x1C056B4
	public static void remove_onInterstitialAdShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C05744 Offset: 0x1C05744 VA: 0x1C05744
	public void onInterstitialAdShowFailed(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C788 Offset: 0xE4C788 VA: 0xE4C788
	// RVA: 0x1C057D8 Offset: 0x1C057D8 VA: 0x1C057D8
	private static void add__onInterstitialAdClickedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C798 Offset: 0xE4C798 VA: 0xE4C798
	// RVA: 0x1C05890 Offset: 0x1C05890 VA: 0x1C05890
	private static void remove__onInterstitialAdClickedEvent(Action value) { }

	// RVA: 0x1C00E04 Offset: 0x1C00E04 VA: 0x1C00E04
	public static void add_onInterstitialAdClickedEvent(Action value) { }

	// RVA: 0x1C05948 Offset: 0x1C05948 VA: 0x1C05948
	public static void remove_onInterstitialAdClickedEvent(Action value) { }

	// RVA: 0x1C059D8 Offset: 0x1C059D8 VA: 0x1C059D8
	public void onInterstitialAdClicked(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C7A8 Offset: 0xE4C7A8 VA: 0xE4C7A8
	// RVA: 0x1C05A3C Offset: 0x1C05A3C VA: 0x1C05A3C
	private static void add__onInterstitialAdReadyDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C7B8 Offset: 0xE4C7B8 VA: 0xE4C7B8
	// RVA: 0x1C05AF4 Offset: 0x1C05AF4 VA: 0x1C05AF4
	private static void remove__onInterstitialAdReadyDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C00FA8 Offset: 0x1C00FA8 VA: 0x1C00FA8
	public static void add_onInterstitialAdReadyDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C05BAC Offset: 0x1C05BAC VA: 0x1C05BAC
	public static void remove_onInterstitialAdReadyDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C05C3C Offset: 0x1C05C3C VA: 0x1C05C3C
	public void onInterstitialAdReadyDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C7C8 Offset: 0xE4C7C8 VA: 0xE4C7C8
	// RVA: 0x1C05CB0 Offset: 0x1C05CB0 VA: 0x1C05CB0
	private static void add__onInterstitialAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C7D8 Offset: 0xE4C7D8 VA: 0xE4C7D8
	// RVA: 0x1C05D68 Offset: 0x1C05D68 VA: 0x1C05D68
	private static void remove__onInterstitialAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C01034 Offset: 0x1C01034 VA: 0x1C01034
	public static void add_onInterstitialAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C05E20 Offset: 0x1C05E20 VA: 0x1C05E20
	public static void remove_onInterstitialAdLoadFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C05EB0 Offset: 0x1C05EB0 VA: 0x1C05EB0
	public void onInterstitialAdLoadFailedDemandOnly(string args) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C7E8 Offset: 0xE4C7E8 VA: 0xE4C7E8
	// RVA: 0x1C05FF0 Offset: 0x1C05FF0 VA: 0x1C05FF0
	private static void add__onInterstitialAdOpenedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C7F8 Offset: 0xE4C7F8 VA: 0xE4C7F8
	// RVA: 0x1C060A8 Offset: 0x1C060A8 VA: 0x1C060A8
	private static void remove__onInterstitialAdOpenedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C011D8 Offset: 0x1C011D8 VA: 0x1C011D8
	public static void add_onInterstitialAdOpenedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C06160 Offset: 0x1C06160 VA: 0x1C06160
	public static void remove_onInterstitialAdOpenedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C061F0 Offset: 0x1C061F0 VA: 0x1C061F0
	public void onInterstitialAdOpenedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C808 Offset: 0xE4C808 VA: 0xE4C808
	// RVA: 0x1C06264 Offset: 0x1C06264 VA: 0x1C06264
	private static void add__onInterstitialAdClosedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C818 Offset: 0xE4C818 VA: 0xE4C818
	// RVA: 0x1C0631C Offset: 0x1C0631C VA: 0x1C0631C
	private static void remove__onInterstitialAdClosedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C01264 Offset: 0x1C01264 VA: 0x1C01264
	public static void add_onInterstitialAdClosedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C063D4 Offset: 0x1C063D4 VA: 0x1C063D4
	public static void remove_onInterstitialAdClosedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C06464 Offset: 0x1C06464 VA: 0x1C06464
	public void onInterstitialAdClosedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C828 Offset: 0xE4C828 VA: 0xE4C828
	// RVA: 0x1C064D8 Offset: 0x1C064D8 VA: 0x1C064D8
	private static void add__onInterstitialAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C838 Offset: 0xE4C838 VA: 0xE4C838
	// RVA: 0x1C06590 Offset: 0x1C06590 VA: 0x1C06590
	private static void remove__onInterstitialAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C010C0 Offset: 0x1C010C0 VA: 0x1C010C0
	public static void add_onInterstitialAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C06648 Offset: 0x1C06648 VA: 0x1C06648
	public static void remove_onInterstitialAdShowFailedDemandOnlyEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C066D8 Offset: 0x1C066D8 VA: 0x1C066D8
	public void onInterstitialAdShowFailedDemandOnly(string args) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C848 Offset: 0xE4C848 VA: 0xE4C848
	// RVA: 0x1C06818 Offset: 0x1C06818 VA: 0x1C06818
	private static void add__onInterstitialAdClickedDemandOnlyEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C858 Offset: 0xE4C858 VA: 0xE4C858
	// RVA: 0x1C068D0 Offset: 0x1C068D0 VA: 0x1C068D0
	private static void remove__onInterstitialAdClickedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C0114C Offset: 0x1C0114C VA: 0x1C0114C
	public static void add_onInterstitialAdClickedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C06988 Offset: 0x1C06988 VA: 0x1C06988
	public static void remove_onInterstitialAdClickedDemandOnlyEvent(Action<string> value) { }

	// RVA: 0x1C06A18 Offset: 0x1C06A18 VA: 0x1C06A18
	public void onInterstitialAdClickedDemandOnly(string instanceId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C868 Offset: 0xE4C868 VA: 0xE4C868
	// RVA: 0x1C06A8C Offset: 0x1C06A8C VA: 0x1C06A8C
	private static void add__onOfferwallOpenedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C878 Offset: 0xE4C878 VA: 0xE4C878
	// RVA: 0x1C06B44 Offset: 0x1C06B44 VA: 0x1C06B44
	private static void remove__onOfferwallOpenedEvent(Action value) { }

	// RVA: 0x1C00918 Offset: 0x1C00918 VA: 0x1C00918
	public static void add_onOfferwallOpenedEvent(Action value) { }

	// RVA: 0x1C06BFC Offset: 0x1C06BFC VA: 0x1C06BFC
	public static void remove_onOfferwallOpenedEvent(Action value) { }

	// RVA: 0x1C06C8C Offset: 0x1C06C8C VA: 0x1C06C8C
	public void onOfferwallOpened(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C888 Offset: 0xE4C888 VA: 0xE4C888
	// RVA: 0x1C06CF0 Offset: 0x1C06CF0 VA: 0x1C06CF0
	private static void add__onOfferwallShowFailedEvent(Action<IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C898 Offset: 0xE4C898 VA: 0xE4C898
	// RVA: 0x1C06DA8 Offset: 0x1C06DA8 VA: 0x1C06DA8
	private static void remove__onOfferwallShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C009A4 Offset: 0x1C009A4 VA: 0x1C009A4
	public static void add_onOfferwallShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C06E60 Offset: 0x1C06E60 VA: 0x1C06E60
	public static void remove_onOfferwallShowFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C06EF0 Offset: 0x1C06EF0 VA: 0x1C06EF0
	public void onOfferwallShowFailed(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C8A8 Offset: 0xE4C8A8 VA: 0xE4C8A8
	// RVA: 0x1C06F84 Offset: 0x1C06F84 VA: 0x1C06F84
	private static void add__onOfferwallClosedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C8B8 Offset: 0xE4C8B8 VA: 0xE4C8B8
	// RVA: 0x1C0703C Offset: 0x1C0703C VA: 0x1C0703C
	private static void remove__onOfferwallClosedEvent(Action value) { }

	// RVA: 0x1C0088C Offset: 0x1C0088C VA: 0x1C0088C
	public static void add_onOfferwallClosedEvent(Action value) { }

	// RVA: 0x1C070F4 Offset: 0x1C070F4 VA: 0x1C070F4
	public static void remove_onOfferwallClosedEvent(Action value) { }

	// RVA: 0x1C07184 Offset: 0x1C07184 VA: 0x1C07184
	public void onOfferwallClosed(string empty) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C8C8 Offset: 0xE4C8C8 VA: 0xE4C8C8
	// RVA: 0x1C071E8 Offset: 0x1C071E8 VA: 0x1C071E8
	private static void add__onGetOfferwallCreditsFailedEvent(Action<IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C8D8 Offset: 0xE4C8D8 VA: 0xE4C8D8
	// RVA: 0x1C072A0 Offset: 0x1C072A0 VA: 0x1C072A0
	private static void remove__onGetOfferwallCreditsFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C00ABC Offset: 0x1C00ABC VA: 0x1C00ABC
	public static void add_onGetOfferwallCreditsFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C07358 Offset: 0x1C07358 VA: 0x1C07358
	public static void remove_onGetOfferwallCreditsFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C073E8 Offset: 0x1C073E8 VA: 0x1C073E8
	public void onGetOfferwallCreditsFailed(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C8E8 Offset: 0xE4C8E8 VA: 0xE4C8E8
	// RVA: 0x1C0747C Offset: 0x1C0747C VA: 0x1C0747C
	private static void add__onOfferwallAdCreditedEvent(Action<Dictionary<string, object>> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C8F8 Offset: 0xE4C8F8 VA: 0xE4C8F8
	// RVA: 0x1C07534 Offset: 0x1C07534 VA: 0x1C07534
	private static void remove__onOfferwallAdCreditedEvent(Action<Dictionary<string, object>> value) { }

	// RVA: 0x1C00A30 Offset: 0x1C00A30 VA: 0x1C00A30
	public static void add_onOfferwallAdCreditedEvent(Action<Dictionary<string, object>> value) { }

	// RVA: 0x1C075EC Offset: 0x1C075EC VA: 0x1C075EC
	public static void remove_onOfferwallAdCreditedEvent(Action<Dictionary<string, object>> value) { }

	// RVA: 0x1C0767C Offset: 0x1C0767C VA: 0x1C0767C
	public void onOfferwallAdCredited(string json) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C908 Offset: 0xE4C908 VA: 0xE4C908
	// RVA: 0x1C0773C Offset: 0x1C0773C VA: 0x1C0773C
	private static void add__onOfferwallAvailableEvent(Action<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C918 Offset: 0xE4C918 VA: 0xE4C918
	// RVA: 0x1C077F4 Offset: 0x1C077F4 VA: 0x1C077F4
	private static void remove__onOfferwallAvailableEvent(Action<bool> value) { }

	// RVA: 0x1C00B48 Offset: 0x1C00B48 VA: 0x1C00B48
	public static void add_onOfferwallAvailableEvent(Action<bool> value) { }

	// RVA: 0x1C078AC Offset: 0x1C078AC VA: 0x1C078AC
	public static void remove_onOfferwallAvailableEvent(Action<bool> value) { }

	// RVA: 0x1C0793C Offset: 0x1C0793C VA: 0x1C0793C
	public void onOfferwallAvailable(string stringAvailable) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C928 Offset: 0xE4C928 VA: 0xE4C928
	// RVA: 0x1C079CC Offset: 0x1C079CC VA: 0x1C079CC
	private static void add__onBannerAdLoadedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C938 Offset: 0xE4C938 VA: 0xE4C938
	// RVA: 0x1C07A84 Offset: 0x1C07A84 VA: 0x1C07A84
	private static void remove__onBannerAdLoadedEvent(Action value) { }

	// RVA: 0x1C012F0 Offset: 0x1C012F0 VA: 0x1C012F0
	public static void add_onBannerAdLoadedEvent(Action value) { }

	// RVA: 0x1C07B3C Offset: 0x1C07B3C VA: 0x1C07B3C
	public static void remove_onBannerAdLoadedEvent(Action value) { }

	// RVA: 0x1C07BCC Offset: 0x1C07BCC VA: 0x1C07BCC
	public void onBannerAdLoaded() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C948 Offset: 0xE4C948 VA: 0xE4C948
	// RVA: 0x1C07C30 Offset: 0x1C07C30 VA: 0x1C07C30
	private static void add__onBannerAdLoadFailedEvent(Action<IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C958 Offset: 0xE4C958 VA: 0xE4C958
	// RVA: 0x1C07CE8 Offset: 0x1C07CE8 VA: 0x1C07CE8
	private static void remove__onBannerAdLoadFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C0137C Offset: 0x1C0137C VA: 0x1C0137C
	public static void add_onBannerAdLoadFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C07DA0 Offset: 0x1C07DA0 VA: 0x1C07DA0
	public static void remove_onBannerAdLoadFailedEvent(Action<IronSourceError> value) { }

	// RVA: 0x1C07E30 Offset: 0x1C07E30 VA: 0x1C07E30
	public void onBannerAdLoadFailed(string description) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C968 Offset: 0xE4C968 VA: 0xE4C968
	// RVA: 0x1C07EC4 Offset: 0x1C07EC4 VA: 0x1C07EC4
	private static void add__onBannerAdClickedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C978 Offset: 0xE4C978 VA: 0xE4C978
	// RVA: 0x1C07F7C Offset: 0x1C07F7C VA: 0x1C07F7C
	private static void remove__onBannerAdClickedEvent(Action value) { }

	// RVA: 0x1C01408 Offset: 0x1C01408 VA: 0x1C01408
	public static void add_onBannerAdClickedEvent(Action value) { }

	// RVA: 0x1C08034 Offset: 0x1C08034 VA: 0x1C08034
	public static void remove_onBannerAdClickedEvent(Action value) { }

	// RVA: 0x1C080C4 Offset: 0x1C080C4 VA: 0x1C080C4
	public void onBannerAdClicked() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C988 Offset: 0xE4C988 VA: 0xE4C988
	// RVA: 0x1C08128 Offset: 0x1C08128 VA: 0x1C08128
	private static void add__onBannerAdScreenPresentedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C998 Offset: 0xE4C998 VA: 0xE4C998
	// RVA: 0x1C081E0 Offset: 0x1C081E0 VA: 0x1C081E0
	private static void remove__onBannerAdScreenPresentedEvent(Action value) { }

	// RVA: 0x1C01494 Offset: 0x1C01494 VA: 0x1C01494
	public static void add_onBannerAdScreenPresentedEvent(Action value) { }

	// RVA: 0x1C08298 Offset: 0x1C08298 VA: 0x1C08298
	public static void remove_onBannerAdScreenPresentedEvent(Action value) { }

	// RVA: 0x1C08328 Offset: 0x1C08328 VA: 0x1C08328
	public void onBannerAdScreenPresented() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C9A8 Offset: 0xE4C9A8 VA: 0xE4C9A8
	// RVA: 0x1C0838C Offset: 0x1C0838C VA: 0x1C0838C
	private static void add__onBannerAdScreenDismissedEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C9B8 Offset: 0xE4C9B8 VA: 0xE4C9B8
	// RVA: 0x1C08444 Offset: 0x1C08444 VA: 0x1C08444
	private static void remove__onBannerAdScreenDismissedEvent(Action value) { }

	// RVA: 0x1C01520 Offset: 0x1C01520 VA: 0x1C01520
	public static void add_onBannerAdScreenDismissedEvent(Action value) { }

	// RVA: 0x1C084FC Offset: 0x1C084FC VA: 0x1C084FC
	public static void remove_onBannerAdScreenDismissedEvent(Action value) { }

	// RVA: 0x1C0858C Offset: 0x1C0858C VA: 0x1C0858C
	public void onBannerAdScreenDismissed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C9C8 Offset: 0xE4C9C8 VA: 0xE4C9C8
	// RVA: 0x1C085F0 Offset: 0x1C085F0 VA: 0x1C085F0
	private static void add__onBannerAdLeftApplicationEvent(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C9D8 Offset: 0xE4C9D8 VA: 0xE4C9D8
	// RVA: 0x1C086A8 Offset: 0x1C086A8 VA: 0x1C086A8
	private static void remove__onBannerAdLeftApplicationEvent(Action value) { }

	// RVA: 0x1C015AC Offset: 0x1C015AC VA: 0x1C015AC
	public static void add_onBannerAdLeftApplicationEvent(Action value) { }

	// RVA: 0x1C08760 Offset: 0x1C08760 VA: 0x1C08760
	public static void remove_onBannerAdLeftApplicationEvent(Action value) { }

	// RVA: 0x1C087F0 Offset: 0x1C087F0 VA: 0x1C087F0
	public void onBannerAdLeftApplication() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C9E8 Offset: 0xE4C9E8 VA: 0xE4C9E8
	// RVA: 0x1C08854 Offset: 0x1C08854 VA: 0x1C08854
	private static void add__onSegmentReceivedEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C9F8 Offset: 0xE4C9F8 VA: 0xE4C9F8
	// RVA: 0x1C0890C Offset: 0x1C0890C VA: 0x1C0890C
	private static void remove__onSegmentReceivedEvent(Action<string> value) { }

	// RVA: 0x1C089C4 Offset: 0x1C089C4 VA: 0x1C089C4
	public static void add_onSegmentReceivedEvent(Action<string> value) { }

	// RVA: 0x1C08A50 Offset: 0x1C08A50 VA: 0x1C08A50
	public static void remove_onSegmentReceivedEvent(Action<string> value) { }

	// RVA: 0x1C08AE0 Offset: 0x1C08AE0 VA: 0x1C08AE0
	public void onSegmentReceived(string segmentName) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA08 Offset: 0xE4CA08 VA: 0xE4CA08
	// RVA: 0x1C08B54 Offset: 0x1C08B54 VA: 0x1C08B54
	private static void add__onImpressionSuccessEvent(Action<IronSourceImpressionData> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA18 Offset: 0xE4CA18 VA: 0xE4CA18
	// RVA: 0x1C08C0C Offset: 0x1C08C0C VA: 0x1C08C0C
	private static void remove__onImpressionSuccessEvent(Action<IronSourceImpressionData> value) { }

	// RVA: 0x1C01638 Offset: 0x1C01638 VA: 0x1C01638
	public static void add_onImpressionSuccessEvent(Action<IronSourceImpressionData> value) { }

	// RVA: 0x1C08CC4 Offset: 0x1C08CC4 VA: 0x1C08CC4
	public static void remove_onImpressionSuccessEvent(Action<IronSourceImpressionData> value) { }

	// RVA: 0x1C08D54 Offset: 0x1C08D54 VA: 0x1C08D54
	public void onImpressionSuccess(string args) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA28 Offset: 0xE4CA28 VA: 0xE4CA28
	// RVA: 0x1C08E08 Offset: 0x1C08E08 VA: 0x1C08E08
	private static void add__onConsentViewDidFailToLoadWithErrorEvent(Action<string, IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA38 Offset: 0xE4CA38 VA: 0xE4CA38
	// RVA: 0x1C08EC0 Offset: 0x1C08EC0 VA: 0x1C08EC0
	private static void remove__onConsentViewDidFailToLoadWithErrorEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C08F78 Offset: 0x1C08F78 VA: 0x1C08F78
	public static void add_onConsentViewDidFailToLoadWithErrorEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C09004 Offset: 0x1C09004 VA: 0x1C09004
	public static void remove_onConsentViewDidFailToLoadWithErrorEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C09094 Offset: 0x1C09094 VA: 0x1C09094
	public void onConsentViewDidFailToLoadWithError(string args) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA48 Offset: 0xE4CA48 VA: 0xE4CA48
	// RVA: 0x1C091D4 Offset: 0x1C091D4 VA: 0x1C091D4
	private static void add__onConsentViewDidFailToShowWithErrorEvent(Action<string, IronSourceError> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA58 Offset: 0xE4CA58 VA: 0xE4CA58
	// RVA: 0x1C0928C Offset: 0x1C0928C VA: 0x1C0928C
	private static void remove__onConsentViewDidFailToShowWithErrorEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C09344 Offset: 0x1C09344 VA: 0x1C09344
	public static void add_onConsentViewDidFailToShowWithErrorEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C093D0 Offset: 0x1C093D0 VA: 0x1C093D0
	public static void remove_onConsentViewDidFailToShowWithErrorEvent(Action<string, IronSourceError> value) { }

	// RVA: 0x1C09460 Offset: 0x1C09460 VA: 0x1C09460
	public void onConsentViewDidFailToShowWithError(string args) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA68 Offset: 0xE4CA68 VA: 0xE4CA68
	// RVA: 0x1C095A0 Offset: 0x1C095A0 VA: 0x1C095A0
	private static void add__onConsentViewDidAcceptEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA78 Offset: 0xE4CA78 VA: 0xE4CA78
	// RVA: 0x1C09658 Offset: 0x1C09658 VA: 0x1C09658
	private static void remove__onConsentViewDidAcceptEvent(Action<string> value) { }

	// RVA: 0x1C09710 Offset: 0x1C09710 VA: 0x1C09710
	public static void add_onConsentViewDidAcceptEvent(Action<string> value) { }

	// RVA: 0x1C0979C Offset: 0x1C0979C VA: 0x1C0979C
	public static void remove_onConsentViewDidAcceptEvent(Action<string> value) { }

	// RVA: 0x1C0982C Offset: 0x1C0982C VA: 0x1C0982C
	public void onConsentViewDidAccept(string consentViewType) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA88 Offset: 0xE4CA88 VA: 0xE4CA88
	// RVA: 0x1C098A0 Offset: 0x1C098A0 VA: 0x1C098A0
	private static void add__onConsentViewDidDismissEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CA98 Offset: 0xE4CA98 VA: 0xE4CA98
	// RVA: 0x1C09958 Offset: 0x1C09958 VA: 0x1C09958
	private static void remove__onConsentViewDidDismissEvent(Action<string> value) { }

	// RVA: 0x1C09A10 Offset: 0x1C09A10 VA: 0x1C09A10
	public static void add_onConsentViewDidDismissEvent(Action<string> value) { }

	// RVA: 0x1C09A9C Offset: 0x1C09A9C VA: 0x1C09A9C
	public static void remove_onConsentViewDidDismissEvent(Action<string> value) { }

	// RVA: 0x1C09B2C Offset: 0x1C09B2C VA: 0x1C09B2C
	public void onConsentViewDidDismiss(string consentViewType) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CAA8 Offset: 0xE4CAA8 VA: 0xE4CAA8
	// RVA: 0x1C09BA0 Offset: 0x1C09BA0 VA: 0x1C09BA0
	private static void add__onConsentViewDidLoadSuccessEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CAB8 Offset: 0xE4CAB8 VA: 0xE4CAB8
	// RVA: 0x1C09C58 Offset: 0x1C09C58 VA: 0x1C09C58
	private static void remove__onConsentViewDidLoadSuccessEvent(Action<string> value) { }

	// RVA: 0x1C09D10 Offset: 0x1C09D10 VA: 0x1C09D10
	public static void add_onConsentViewDidLoadSuccessEvent(Action<string> value) { }

	// RVA: 0x1C09D9C Offset: 0x1C09D9C VA: 0x1C09D9C
	public static void remove_onConsentViewDidLoadSuccessEvent(Action<string> value) { }

	// RVA: 0x1C09E2C Offset: 0x1C09E2C VA: 0x1C09E2C
	public void onConsentViewDidLoadSuccess(string consentViewType) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CAC8 Offset: 0xE4CAC8 VA: 0xE4CAC8
	// RVA: 0x1C09EA0 Offset: 0x1C09EA0 VA: 0x1C09EA0
	private static void add__onConsentViewDidShowSuccessEvent(Action<string> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CAD8 Offset: 0xE4CAD8 VA: 0xE4CAD8
	// RVA: 0x1C09F58 Offset: 0x1C09F58 VA: 0x1C09F58
	private static void remove__onConsentViewDidShowSuccessEvent(Action<string> value) { }

	// RVA: 0x1C0A010 Offset: 0x1C0A010 VA: 0x1C0A010
	public static void add_onConsentViewDidShowSuccessEvent(Action<string> value) { }

	// RVA: 0x1C0A09C Offset: 0x1C0A09C VA: 0x1C0A09C
	public static void remove_onConsentViewDidShowSuccessEvent(Action<string> value) { }

	// RVA: 0x1C0A12C Offset: 0x1C0A12C VA: 0x1C0A12C
	public void onConsentViewDidShowSuccess(string consentViewType) { }

	// RVA: 0x1C020E8 Offset: 0x1C020E8 VA: 0x1C020E8
	private IronSourceError getErrorFromErrorObject(object descriptionObject) { }

	// RVA: 0x1C02F48 Offset: 0x1C02F48 VA: 0x1C02F48
	private IronSourcePlacement getPlacementFromObject(object placementObject) { }

	// RVA: 0x1C0A1A0 Offset: 0x1C0A1A0 VA: 0x1C0A1A0
	public void .ctor() { }
}

// Namespace: 

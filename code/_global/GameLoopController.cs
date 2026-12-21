// namespace: (global)
// kind: class
// source: dump.cs lines 482641-482745

public class GameLoopController // TypeDefIndex: 9394
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE40FF0 Offset: 0xE40FF0 VA: 0xE40FF0
	private static GameLoopController <Instance>k__BackingField; // 0x0
	private bool stopLooping; // 0x10
	private bool delayLooping; // 0x11
	private ChangeScreenCommand changeScreenCommand; // 0x18
	private ChangeScreenCommand delayScreenCommand; // 0x20
	private DateTime lastMessageDate; // 0x28
	public float DelayInSecs; // 0x30

	// Properties
	public static GameLoopController Instance { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5267C Offset: 0xE5267C VA: 0xE5267C
	// RVA: 0x12CEED8 Offset: 0x12CEED8 VA: 0x12CEED8
	public static GameLoopController get_Instance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5268C Offset: 0xE5268C VA: 0xE5268C
	// RVA: 0x12CEF40 Offset: 0x12CEF40 VA: 0x12CEF40
	private static void set_Instance(GameLoopController value) { }

	// RVA: 0x12CEFAC Offset: 0x12CEFAC VA: 0x12CEFAC
	private static void .cctor() { }

	// RVA: 0x12CF06C Offset: 0x12CF06C VA: 0x12CF06C
	public bool IsPaused() { }

	// RVA: 0x12CF074 Offset: 0x12CF074 VA: 0x12CF074
	public bool IsDelayed() { }

	// RVA: 0x12CF07C Offset: 0x12CF07C VA: 0x12CF07C
	public void SetIsDelayed(bool set) { }

	// RVA: 0x12CF088 Offset: 0x12CF088 VA: 0x12CF088
	private void DelayeGameLoop(ChangeScreenCommand changeScreenCommand) { }

	// RVA: 0x12CF098 Offset: 0x12CF098 VA: 0x12CF098
	private void PauseGameLoop(ChangeScreenCommand changeScreenCommand) { }

	// RVA: 0x12CF124 Offset: 0x12CF124 VA: 0x12CF124
	public void PauseGameLoop(int screenID = -1) { }

	// RVA: 0x12CF1AC Offset: 0x12CF1AC VA: 0x12CF1AC
	public void PauseGameLoopForContinentalDraw(ContinentalComp continentalComp) { }

	// RVA: 0x12CF228 Offset: 0x12CF228 VA: 0x12CF228
	public void PauseGameLoopForSacking() { }

	// RVA: 0x12CF294 Offset: 0x12CF294 VA: 0x12CF294
	public void PauseGameLoopForCupDraw(Cup cup) { }

	// RVA: 0x12CF310 Offset: 0x12CF310 VA: 0x12CF310
	public void PauseGameLoopForMatchdayFixturesScreen() { }

	// RVA: 0x12CF37C Offset: 0x12CF37C VA: 0x12CF37C
	public void DelayGameLoopForMatchdayFixturesScreen() { }

	// RVA: 0x12CF3EC Offset: 0x12CF3EC VA: 0x12CF3EC
	public void PauseGameLoopForMatchdayPreviewScreen() { }

	// RVA: 0x12CF458 Offset: 0x12CF458 VA: 0x12CF458
	public void PauseGameLoopForMatchdayResultsScreen() { }

	// RVA: 0x12CF4C4 Offset: 0x12CF4C4 VA: 0x12CF4C4
	public void DelayGameLoopForMatchdayResultsScreen() { }

	// RVA: 0x12CF534 Offset: 0x12CF534 VA: 0x12CF534
	public void PauseGameLoopForMatchdaySquadNumberModal() { }

	// RVA: 0x12CF5A0 Offset: 0x12CF5A0 VA: 0x12CF5A0
	public void PauseGameLoopForPreMatchBoostModal(MatchdayBoost matchdayBoost) { }

	// RVA: 0x12CF61C Offset: 0x12CF61C VA: 0x12CF61C
	public void PauseGameLoopEndOfSeason() { }

	// RVA: 0x12CF0A4 Offset: 0x12CF0A4 VA: 0x12CF0A4
	private void OverrideNextScreenIfHigherPriority(ChangeScreenCommand nextScreenCommand) { }

	// RVA: 0x12CF688 Offset: 0x12CF688 VA: 0x12CF688
	private int GetScreenPriority(int screenID) { }

	// RVA: 0x12CF704 Offset: 0x12CF704 VA: 0x12CF704
	public void ShowInboxIfApplicable() { }

	// RVA: 0x12CF850 Offset: 0x12CF850 VA: 0x12CF850
	public void ShowNextScreen() { }

	// RVA: 0x12CF8F0 Offset: 0x12CF8F0 VA: 0x12CF8F0
	public void ShowDelayScreen() { }

	// RVA: 0x12CF798 Offset: 0x12CF798 VA: 0x12CF798
	private bool NewUnreadMessageAvailable() { }

	// RVA: 0x12CF990 Offset: 0x12CF990 VA: 0x12CF990
	public void Reset() { }

	// RVA: 0x12CF05C Offset: 0x12CF05C VA: 0x12CF05C
	public void .ctor() { }
}

// Namespace: 

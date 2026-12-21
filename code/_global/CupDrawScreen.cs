// namespace: (global)
// kind: class
// source: dump.cs lines 527075-527127

public class CupDrawScreen : MonoBehaviour // TypeDefIndex: 10330
{
	// Fields
	private GameObject gameCanvas; // 0x18
	private GameObject cupDrawScreen; // 0x20
	private GameObject cupDrawContents; // 0x28
	private int currFixtureToShow; // 0x30
	private int currGroup; // 0x34
	private int currTeam; // 0x38
	private List<CupGroup> groups; // 0x40
	private bool useNextGroup; // 0x48
	public int compid; // 0x4C
	private bool isContiCup; // 0x50
	private bool newRow; // 0x51

	// Methods

	// RVA: 0x167E8AC Offset: 0x167E8AC VA: 0x167E8AC
	public void drawGroupDrawScreen(ContinentalComp comp) { }

	// RVA: 0x167EF80 Offset: 0x167EF80 VA: 0x167EF80
	public void drawCupDrawScreen(Cup cup, bool showFixtures) { }

	// RVA: 0x1680338 Offset: 0x1680338 VA: 0x1680338
	public void showNextFixture() { }

	// RVA: 0x1680814 Offset: 0x1680814 VA: 0x1680814
	public void setupAutoComplete() { }

	// RVA: 0x16808DC Offset: 0x16808DC VA: 0x16808DC
	public void showAllFixtures() { }

	// RVA: 0x1680638 Offset: 0x1680638 VA: 0x1680638
	public void showFinishDraw() { }

	// RVA: 0x1680AD4 Offset: 0x1680AD4 VA: 0x1680AD4
	public void showNextTeam() { }

	// RVA: 0x1681258 Offset: 0x1681258 VA: 0x1681258
	private void removeOldGroupRows() { }

	// RVA: 0x1681374 Offset: 0x1681374 VA: 0x1681374
	public void FinishContinentalDraw(int competitionID) { }

	// RVA: 0x168142C Offset: 0x168142C VA: 0x168142C
	public void FinishCupDraw(Cup cup) { }

	// RVA: 0x16814F4 Offset: 0x16814F4 VA: 0x16814F4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B7A8 Offset: 0xE3B7A8 VA: 0xE3B7A8

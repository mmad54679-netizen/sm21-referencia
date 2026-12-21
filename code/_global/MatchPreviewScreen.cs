// namespace: (global)
// kind: class
// source: dump.cs lines 531058-531102

public class MatchPreviewScreen : MonoBehaviour // TypeDefIndex: 10422
{
	// Fields
	public Image compImage; // 0x18
	private int[] homeLineup; // 0x20
	private int[] awayLineup; // 0x28
	private short homeClubId; // 0x30
	private short awayClubId; // 0x32
	private byte homeFormationID; // 0x34
	private byte awayFormationID; // 0x35
	private FixtureKitHelper fixtureKitHelper; // 0x38
	private bool ShowAd; // 0x40
	public Sprite StarOn; // 0x48
	public Sprite StarOff; // 0x50
	public Sprite StarHalf; // 0x58

	// Methods

	// RVA: 0x1441F1C Offset: 0x1441F1C VA: 0x1441F1C
	private void Start() { }

	// RVA: 0x1441F20 Offset: 0x1441F20 VA: 0x1441F20
	private void Update() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5F500 Offset: 0xE5F500 VA: 0xE5F500
	// RVA: 0x1441F24 Offset: 0x1441F24 VA: 0x1441F24
	private IEnumerator DelayActivateButtons(float time = 3) { }

	// RVA: 0x1441FC8 Offset: 0x1441FC8 VA: 0x1441FC8
	public void DrawMatchPreview() { }

	// RVA: 0x1443970 Offset: 0x1443970 VA: 0x1443970
	private int SwitchPosXFormationData(int posX) { }

	// RVA: 0x1442ABC Offset: 0x1442ABC VA: 0x1442ABC
	private void DrawTeam(int[] lineup, MatchPreviewScreen.MatchPreviewTeam homeAway) { }

	// RVA: 0x144398C Offset: 0x144398C VA: 0x144398C
	private void ShowMatchOrAd(Button playMatchBtn, Button skipMatchBtn) { }

	// RVA: 0x1443C2C Offset: 0x1443C2C VA: 0x1443C2C
	public void .ctor() { }
}

// Namespace: 

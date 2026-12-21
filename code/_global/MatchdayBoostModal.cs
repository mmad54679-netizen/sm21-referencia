// namespace: (global)
// kind: class
// source: dump.cs lines 509959-510047

public class MatchdayBoostModal : MonoBehaviour // TypeDefIndex: 9907
{
	// Fields
	private MatchdayBoost matchdayBoost; // 0x18
	private bool startAnimating; // 0x20
	private float[] startRating; // 0x28
	private float[] endRating; // 0x30
	private float[][] startAttributes; // 0x38
	private float[][] endAttributes; // 0x40
	private int numPlayers; // 0x48
	private Transform cardContainer; // 0x50
	private Transform[] cardHolders; // 0x58
	private GameObject[] playerRatingStar; // 0x60
	private GameObject[] playerAttributesPanel; // 0x68
	private bool[] selectedPlayers; // 0x70
	private float t; // 0x78
	private float duration; // 0x7C
	private double lerpedRating; // 0x80
	private double lerpedAttribute; // 0x88
	private Color lerpedColour; // 0x90
	private Color finalColour; // 0xA0

	// Methods

	// RVA: 0x1362460 Offset: 0x1362460 VA: 0x1362460
	private void Start() { }

	// RVA: 0x1362568 Offset: 0x1362568 VA: 0x1362568
	private void Awake() { }

	// RVA: 0x13628F0 Offset: 0x13628F0 VA: 0x13628F0
	private void Update() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5B560 Offset: 0xE5B560 VA: 0xE5B560
	// RVA: 0x1362B50 Offset: 0x1362B50 VA: 0x1362B50
	private IEnumerator PauseAnimating(float time) { }

	// RVA: 0x1362BFC Offset: 0x1362BFC VA: 0x1362BFC
	private void RestartAnimations() { }

	// RVA: 0x1362C0C Offset: 0x1362C0C VA: 0x1362C0C
	public void DrawPlayers(MatchdayBoost matchdayBoost) { }

	// RVA: 0x1361F64 Offset: 0x1361F64 VA: 0x1361F64
	public void HandleRewardVideoCompleted() { }

	// RVA: 0x136387C Offset: 0x136387C VA: 0x136387C
	public void HandleBoostCompleted() { }

	// RVA: 0x136372C Offset: 0x136372C VA: 0x136372C
	private void MarkClickedBoostAsCompletedVideo() { }

	// RVA: 0x136395C Offset: 0x136395C VA: 0x136395C
	private void MarkClickedBoostAsCompletedBoost() { }

	// RVA: 0x1363278 Offset: 0x1363278 VA: 0x1363278
	private void SetButtonComplete(int index) { }

	// RVA: 0x13633C4 Offset: 0x13633C4 VA: 0x13633C4
	private void InitAnimationPlayerRatings() { }

	// RVA: 0x1362E34 Offset: 0x1362E34 VA: 0x1362E34
	private void FillPlayerCard(PlayerCard playerCard, int playerId) { }

	// RVA: 0x1362E8C Offset: 0x1362E8C VA: 0x1362E8C
	private void FillBoostAmount(Text text, float boostAmount) { }

	// RVA: 0x13630D4 Offset: 0x13630D4 VA: 0x13630D4
	private void SetRewardBoostButton(GameObject rewardBoostButton, int idx) { }

	// RVA: 0x1362F6C Offset: 0x1362F6C VA: 0x1362F6C
	private void SetRewardVideoButton(GameObject rewardVideoButton, int idx) { }

	// RVA: 0x1362464 Offset: 0x1362464 VA: 0x1362464
	private void SetCloseModalButton() { }

	// RVA: 0x1363624 Offset: 0x1363624 VA: 0x1363624
	private void ContinueFromModal() { }

	// RVA: 0x1363ABC Offset: 0x1363ABC VA: 0x1363ABC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5B5C4 Offset: 0xE5B5C4 VA: 0xE5B5C4
	// RVA: 0x1363ACC Offset: 0x1363ACC VA: 0x1363ACC
	private void <SetCloseModalButton>b__34_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A5B8 Offset: 0xE3A5B8 VA: 0xE3A5B8

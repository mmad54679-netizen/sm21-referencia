// namespace: (global)
// kind: class
// source: dump.cs lines 542437-542500

public class Toast : MonoBehaviour // TypeDefIndex: 10708
{
	// Fields
	private float autoHideTimer; // 0x18

	// Methods

	// RVA: 0x13A1CF8 Offset: 0x13A1CF8 VA: 0x13A1CF8
	public void ShowToast(string toastText) { }

	[IteratorStateMachineAttribute] // RVA: 0xE611BC Offset: 0xE611BC VA: 0xE611BC
	// RVA: 0x13A1F7C Offset: 0x13A1F7C VA: 0x13A1F7C
	private IEnumerator ToastEffects(float speed, float holdDuration, Text text) { }

	// RVA: 0x13A202C Offset: 0x13A202C VA: 0x13A202C
	public void ShowMusicToast(string songName) { }

	// RVA: 0x13A217C Offset: 0x13A217C VA: 0x13A217C
	public void ShowSaveToast() { }

	// RVA: 0x13A238C Offset: 0x13A238C VA: 0x13A238C
	public void ShowSaveToastDone() { }

	// RVA: 0x13A23D4 Offset: 0x13A23D4 VA: 0x13A23D4
	public void ShowSaveToastFailed() { }

	// RVA: 0x13A2394 Offset: 0x13A2394 VA: 0x13A2394
	public void ShowDoneSaving(bool success) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61220 Offset: 0xE61220 VA: 0xE61220
	// RVA: 0x13A2460 Offset: 0x13A2460 VA: 0x13A2460
	public IEnumerator SaveToastFadeIn() { }

	[IteratorStateMachineAttribute] // RVA: 0xE61284 Offset: 0xE61284 VA: 0xE61284
	// RVA: 0x13A23DC Offset: 0x13A23DC VA: 0x13A23DC
	public IEnumerator TransitionSaveIcons(bool tick = True) { }

	[IteratorStateMachineAttribute] // RVA: 0xE612E8 Offset: 0xE612E8 VA: 0xE612E8
	// RVA: 0x13A210C Offset: 0x13A210C VA: 0x13A210C
	public IEnumerator HideMusicToast() { }

	[IteratorStateMachineAttribute] // RVA: 0xE6134C Offset: 0xE6134C VA: 0xE6134C
	// RVA: 0x13A2544 Offset: 0x13A2544 VA: 0x13A2544
	public IEnumerator HideSaveToast() { }

	// RVA: 0x13A25E0 Offset: 0x13A25E0 VA: 0x13A25E0
	public void ShowChallengeToast(string TitleText, string BodyText) { }

	[IteratorStateMachineAttribute] // RVA: 0xE613B0 Offset: 0xE613B0 VA: 0xE613B0
	// RVA: 0x13A2744 Offset: 0x13A2744 VA: 0x13A2744
	public IEnumerator HideChallengeToast() { }

	// RVA: 0x13A27E0 Offset: 0x13A27E0 VA: 0x13A27E0
	public void FireManagerPointsParticleEffect() { }

	// RVA: 0x13A2864 Offset: 0x13A2864 VA: 0x13A2864
	private void Update() { }

	// RVA: 0x13A28CC Offset: 0x13A28CC VA: 0x13A28CC
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C4E8 Offset: 0xE3C4E8 VA: 0xE3C4E8

// namespace: (global)
// kind: class
// source: dump.cs lines 444584-444691

public class CutScenesController : MonoBehaviour // TypeDefIndex: 8471
{
	// Fields
	public GameObject[] CutSceneObjects; // 0x18
	public Camera Camera; // 0x20
	public MatchAudio MatchAudio; // 0x28
	public static CutScenesController instance; // 0x0
	private CutScenePlayerModelUpdater _ModelUpdater; // 0x30
	private bool _PlayersVisible; // 0x38
	private bool playingCutscene; // 0x39
	private eCutScene Current; // 0x3C
	private Action DoneCallback; // 0x40
	private bool PlayingSequence; // 0x48
	private bool RenablePlayers; // 0x49

	// Properties
	public CutScenePlayerModelUpdater ModelUpdater { get; }
	public bool PlayersVisible { get; set; }
	public bool IsPlaying { get; }

	// Methods

	// RVA: 0x12BCC44 Offset: 0x12BCC44 VA: 0x12BCC44
	public CutScenePlayerModelUpdater get_ModelUpdater() { }

	// RVA: 0x12BCC4C Offset: 0x12BCC4C VA: 0x12BCC4C
	public bool get_PlayersVisible() { }

	// RVA: 0x12BCC54 Offset: 0x12BCC54 VA: 0x12BCC54
	public void set_PlayersVisible(bool value) { }

	// RVA: 0x12BCCE0 Offset: 0x12BCCE0 VA: 0x12BCCE0
	public bool get_IsPlaying() { }

	// RVA: 0x12BCCE8 Offset: 0x12BCCE8 VA: 0x12BCCE8
	private void Awake() { }

	// RVA: 0x12BCDFC Offset: 0x12BCDFC VA: 0x12BCDFC
	private void Update() { }

	// RVA: 0x12BCE00 Offset: 0x12BCE00 VA: 0x12BCE00
	public GameObject GetCutScene(eCutScene which) { }

	// RVA: 0x12BCE3C Offset: 0x12BCE3C VA: 0x12BCE3C
	public void Play(eCutScene cut_scene, Action done) { }

	// RVA: 0x12BCF84 Offset: 0x12BCF84 VA: 0x12BCF84
	public void Stop() { }

	// RVA: 0x12BD0A8 Offset: 0x12BD0A8 VA: 0x12BD0A8
	public void CutSceneFinished() { }

	// RVA: 0x12BD208 Offset: 0x12BD208 VA: 0x12BD208
	public void ShowTransition() { }

	// RVA: 0x12BD294 Offset: 0x12BD294 VA: 0x12BD294
	private void PlaySequence(eCutScene[] scenes, int current, Action done) { }

	// RVA: 0x12BD3C4 Offset: 0x12BD3C4 VA: 0x12BD3C4
	public void StartGameIntro(Action done) { }

	// RVA: 0x12BD514 Offset: 0x12BD514 VA: 0x12BD514
	public void StartPostMatchWin(bool home_win, float delay, Action done) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CAF8 Offset: 0xE4CAF8 VA: 0xE4CAF8
	// RVA: 0x12BD61C Offset: 0x12BD61C VA: 0x12BD61C
	private IEnumerator CO_StartPostMatchWin(bool home_win, float delay, Action done) { }

	// RVA: 0x12BD6E0 Offset: 0x12BD6E0 VA: 0x12BD6E0
	public void StartPostMatchDraw(float delay, Action done) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CB5C Offset: 0xE4CB5C VA: 0xE4CB5C
	// RVA: 0x12BD70C Offset: 0x12BD70C VA: 0x12BD70C
	private IEnumerator CO_StartPostMatchDraw(float delay, Action done) { }

	// RVA: 0x12BD7C4 Offset: 0x12BD7C4 VA: 0x12BD7C4
	public void StartHalfTime(float delay, Action done) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CBC0 Offset: 0xE4CBC0 VA: 0xE4CBC0
	// RVA: 0x12BD7F0 Offset: 0x12BD7F0 VA: 0x12BD7F0
	private IEnumerator CO_StartHalfTime(float delay, Action done) { }

	// RVA: 0x12BD5EC Offset: 0x12BD5EC VA: 0x12BD5EC
	public void StartTrophyCelebration(bool home_win, float delay, Action done) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CC24 Offset: 0xE4CC24 VA: 0xE4CC24
	// RVA: 0x12BD8A8 Offset: 0x12BD8A8 VA: 0x12BD8A8
	private IEnumerator CO_StartTrophyCelebration(bool home_win, float delay, Action done) { }

	// RVA: 0x12BD970 Offset: 0x12BD970 VA: 0x12BD970
	public void StartPenaltyShootout(bool home_win, float delay, int kicker_id, Action done) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CC88 Offset: 0xE4CC88 VA: 0xE4CC88
	// RVA: 0x12BDA58 Offset: 0x12BDA58 VA: 0x12BDA58
	private IEnumerator CO_PenaltyShootout(bool home_win, float delay, int kicker_id, Action done) { }

	// RVA: 0x12BDB30 Offset: 0x12BDB30 VA: 0x12BDB30
	public void StartGoalCelebration(cMatch match, Vector3 localPos, Vector3 localScale, Action done) { }

	// RVA: 0x12BDC78 Offset: 0x12BDC78 VA: 0x12BDC78
	public void TestCutScene(int which) { }

	// RVA: 0x12BDC7C Offset: 0x12BDC7C VA: 0x12BDC7C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE391F8 Offset: 0xE391F8 VA: 0xE391F8

// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351601-351647

public class DirectorControlPlayable : PlayableBehaviour // TypeDefIndex: 6003
{
	// Fields
	public PlayableDirector director; // 0x10
	private bool m_SyncTime; // 0x18
	private double m_AssetDuration; // 0x20

	// Methods

	// RVA: 0x1E4A32C Offset: 0x1E4A32C VA: 0x1E4A32C
	public static ScriptPlayable<DirectorControlPlayable> Create(PlayableGraph graph, PlayableDirector director) { }

	// RVA: 0x1E4BA14 Offset: 0x1E4BA14 VA: 0x1E4BA14 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x1E4BAF8 Offset: 0x1E4BAF8 VA: 0x1E4BAF8 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x1E4BF6C Offset: 0x1E4BF6C VA: 0x1E4BF6C Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1E4C060 Offset: 0x1E4C060 VA: 0x1E4C060 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1E4C178 Offset: 0x1E4C178 VA: 0x1E4C178 Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x1E4BDAC Offset: 0x1E4BDAC VA: 0x1E4BDAC
	private void SyncSpeed(double speed) { }

	// RVA: 0x1E4BEDC Offset: 0x1E4BEDC VA: 0x1E4BEDC
	private void SyncPlayState(PlayableGraph graph, double playableTime) { }

	// RVA: 0x1E4BCAC Offset: 0x1E4BCAC VA: 0x1E4BCAC
	private bool DetectDiscontinuity(Playable playable, FrameData info) { }

	// RVA: 0x1E4C2A4 Offset: 0x1E4C2A4 VA: 0x1E4C2A4
	private bool DetectOutOfSync(Playable playable) { }

	// RVA: 0x1E4C3E4 Offset: 0x1E4C3E4 VA: 0x1E4C3E4
	private void UpdateTime(Playable playable) { }

	// RVA: 0x1E4C5C0 Offset: 0x1E4C5C0 VA: 0x1E4C5C0
	public void .ctor() { }
}

// Namespace: UnityEngine.Timeline

// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351501-351532

public class ActivationControlPlayable : PlayableBehaviour // TypeDefIndex: 5999
{
	// Fields
	public GameObject gameObject; // 0x10
	public ActivationControlPlayable.PostPlaybackState postPlayback; // 0x18
	private ActivationControlPlayable.InitialState m_InitialState; // 0x1C

	// Methods

	// RVA: 0x1E40F74 Offset: 0x1E40F74 VA: 0x1E40F74
	public static ScriptPlayable<ActivationControlPlayable> Create(PlayableGraph graph, GameObject gameObject, ActivationControlPlayable.PostPlaybackState postPlaybackState) { }

	// RVA: 0x1E410A8 Offset: 0x1E410A8 VA: 0x1E410A8 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1E41140 Offset: 0x1E41140 VA: 0x1E41140 Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1E411F8 Offset: 0x1E411F8 VA: 0x1E411F8 Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object userData) { }

	// RVA: 0x1E41290 Offset: 0x1E41290 VA: 0x1E41290 Slot: 13
	public override void OnGraphStart(Playable playable) { }

	// RVA: 0x1E41334 Offset: 0x1E41334 VA: 0x1E41334 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x1E41410 Offset: 0x1E41410 VA: 0x1E41410
	public void .ctor() { }
}

// Namespace: 

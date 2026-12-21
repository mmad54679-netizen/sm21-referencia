// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 347996-348027

internal class ActivationMixerPlayable : PlayableBehaviour // TypeDefIndex: 5925
{
	// Fields
	private ActivationTrack.PostPlaybackState m_PostPlaybackState; // 0x10
	private bool m_BoundGameObjectInitialStateIsActive; // 0x14
	private GameObject m_BoundGameObject; // 0x18

	// Properties
	public ActivationTrack.PostPlaybackState postPlaybackState { get; set; }

	// Methods

	// RVA: 0x1E41420 Offset: 0x1E41420 VA: 0x1E41420
	public static ScriptPlayable<ActivationMixerPlayable> Create(PlayableGraph graph, int inputCount) { }

	// RVA: 0x1E414A8 Offset: 0x1E414A8 VA: 0x1E414A8
	public ActivationTrack.PostPlaybackState get_postPlaybackState() { }

	// RVA: 0x1E414B0 Offset: 0x1E414B0 VA: 0x1E414B0
	public void set_postPlaybackState(ActivationTrack.PostPlaybackState value) { }

	// RVA: 0x1E414B8 Offset: 0x1E414B8 VA: 0x1E414B8 Slot: 16
	public override void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x1E41588 Offset: 0x1E41588 VA: 0x1E41588 Slot: 20
	public override void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x1E41740 Offset: 0x1E41740 VA: 0x1E41740
	public void .ctor() { }
}

// Namespace: UnityEngine.Timeline

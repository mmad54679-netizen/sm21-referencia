// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 348050-348087

public class ActivationTrack : TrackAsset // TypeDefIndex: 5927
{
	// Fields
	[SerializeField] // RVA: 0xE02A1C Offset: 0xE02A1C VA: 0xE02A1C
	private ActivationTrack.PostPlaybackState m_PostPlaybackState; // 0xA0
	private ActivationMixerPlayable m_ActivationMixer; // 0xA8

	// Properties
	public ActivationTrack.PostPlaybackState postPlaybackState { get; set; }

	// Methods

	// RVA: 0x1E417D4 Offset: 0x1E417D4 VA: 0x1E417D4 Slot: 33
	internal override bool CanCompileClips() { }

	// RVA: 0x1E41814 Offset: 0x1E41814 VA: 0x1E41814
	public ActivationTrack.PostPlaybackState get_postPlaybackState() { }

	// RVA: 0x1E4181C Offset: 0x1E4181C VA: 0x1E4181C
	public void set_postPlaybackState(ActivationTrack.PostPlaybackState value) { }

	// RVA: 0x1E41844 Offset: 0x1E41844 VA: 0x1E41844 Slot: 24
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	// RVA: 0x1E41830 Offset: 0x1E41830 VA: 0x1E41830
	internal void UpdateTrackMode() { }

	// RVA: 0x1E41920 Offset: 0x1E41920 VA: 0x1E41920 Slot: 29
	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	// RVA: 0x1E41A50 Offset: 0x1E41A50 VA: 0x1E41A50 Slot: 30
	protected override void OnCreateClip(TimelineClip clip) { }

	// RVA: 0x1E41AC0 Offset: 0x1E41AC0 VA: 0x1E41AC0
	public void .ctor() { }
}

// Namespace: 

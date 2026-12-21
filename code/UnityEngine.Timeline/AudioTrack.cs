// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 350286-350315

public class AudioTrack : TrackAsset // TypeDefIndex: 5968
{
	// Fields
	[SerializeField] // RVA: 0xE035AC Offset: 0xE035AC VA: 0xE035AC
	private AudioMixerProperties m_TrackProperties; // 0xA0

	// Properties
	public override IEnumerable<PlayableBinding> outputs { get; }

	// Methods

	// RVA: 0x1E47248 Offset: 0x1E47248 VA: 0x1E47248
	public TimelineClip CreateClip(AudioClip clip) { }

	// RVA: 0x1E4738C Offset: 0x1E4738C VA: 0x1E4738C Slot: 25
	internal override Playable CompileClips(PlayableGraph graph, GameObject go, IList<TimelineClip> timelineClips, IntervalTree<RuntimeElement> tree) { }

	[IteratorStateMachineAttribute] // RVA: 0xE03BC4 Offset: 0xE03BC4 VA: 0xE03BC4
	// RVA: 0x1E47BDC Offset: 0x1E47BDC VA: 0x1E47BDC Slot: 8
	public override IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x1E47C94 Offset: 0x1E47C94 VA: 0x1E47C94
	private void OnValidate() { }

	// RVA: 0x1E47D54 Offset: 0x1E47D54 VA: 0x1E47D54
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE029AC Offset: 0xE029AC VA: 0xE029AC

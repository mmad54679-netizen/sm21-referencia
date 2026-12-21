// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 351555-351600

public class BasicPlayableBehaviour : ScriptableObject, IPlayableAsset, IPlayableBehaviour // TypeDefIndex: 6002
{
	// Properties
	public virtual double duration { get; }
	public virtual IEnumerable<PlayableBinding> outputs { get; }

	// Methods

	// RVA: 0x1E48000 Offset: 0x1E48000 VA: 0x1E48000
	public void .ctor() { }

	// RVA: 0x1E48008 Offset: 0x1E48008 VA: 0x1E48008 Slot: 14
	public virtual double get_duration() { }

	// RVA: 0x1E48070 Offset: 0x1E48070 VA: 0x1E48070 Slot: 15
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	// RVA: 0x1E480D8 Offset: 0x1E480D8 VA: 0x1E480D8 Slot: 16
	public virtual void OnGraphStart(Playable playable) { }

	// RVA: 0x1E480DC Offset: 0x1E480DC VA: 0x1E480DC Slot: 17
	public virtual void OnGraphStop(Playable playable) { }

	// RVA: 0x1E480E0 Offset: 0x1E480E0 VA: 0x1E480E0 Slot: 18
	public virtual void OnPlayableCreate(Playable playable) { }

	// RVA: 0x1E480E4 Offset: 0x1E480E4 VA: 0x1E480E4 Slot: 19
	public virtual void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x1E480E8 Offset: 0x1E480E8 VA: 0x1E480E8 Slot: 20
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x1E480EC Offset: 0x1E480EC VA: 0x1E480EC Slot: 21
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x1E480F0 Offset: 0x1E480F0 VA: 0x1E480F0 Slot: 22
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x1E480F4 Offset: 0x1E480F4 VA: 0x1E480F4 Slot: 23
	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x1E480F8 Offset: 0x1E480F8 VA: 0x1E480F8 Slot: 24
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }
}

// Namespace: UnityEngine.Timeline

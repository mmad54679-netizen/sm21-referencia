// namespace: UnityEngine.Playables
// kind: class
// source: dump.cs lines 281631-281666

public abstract class PlayableBehaviour : IPlayableBehaviour, ICloneable // TypeDefIndex: 4324
{
	// Methods

	// RVA: 0x24DCD50 Offset: 0x24DCD50 VA: 0x24DCD50
	public void .ctor() { }

	// RVA: 0x24DCD58 Offset: 0x24DCD58 VA: 0x24DCD58 Slot: 13
	public virtual void OnGraphStart(Playable playable) { }

	// RVA: 0x24DCD5C Offset: 0x24DCD5C VA: 0x24DCD5C Slot: 14
	public virtual void OnGraphStop(Playable playable) { }

	// RVA: 0x24DCD60 Offset: 0x24DCD60 VA: 0x24DCD60 Slot: 15
	public virtual void OnPlayableCreate(Playable playable) { }

	// RVA: 0x24DCD64 Offset: 0x24DCD64 VA: 0x24DCD64 Slot: 16
	public virtual void OnPlayableDestroy(Playable playable) { }

	// RVA: 0x24DCD68 Offset: 0x24DCD68 VA: 0x24DCD68 Slot: 17
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x24DCD6C Offset: 0x24DCD6C VA: 0x24DCD6C Slot: 18
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x24DCD70 Offset: 0x24DCD70 VA: 0x24DCD70 Slot: 19
	public virtual void PrepareFrame(Playable playable, FrameData info) { }

	// RVA: 0x24DCD74 Offset: 0x24DCD74 VA: 0x24DCD74 Slot: 20
	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	// RVA: 0x24DCD78 Offset: 0x24DCD78 VA: 0x24DCD78 Slot: 21
	public virtual object Clone() { }
}

// Namespace: UnityEngine.Playables

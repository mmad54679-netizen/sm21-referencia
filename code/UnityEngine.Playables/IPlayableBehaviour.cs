// namespace: UnityEngine.Playables
// kind: interface
// source: dump.cs lines 281477-281514

public interface IPlayableBehaviour // TypeDefIndex: 4318
{
	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB660 Offset: 0xDBB660 VA: 0xDBB660
	// RVA: -1 Offset: -1 Slot: 0
	public abstract void OnGraphStart(Playable playable);

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB670 Offset: 0xDBB670 VA: 0xDBB670
	// RVA: -1 Offset: -1 Slot: 1
	public abstract void OnGraphStop(Playable playable);

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB680 Offset: 0xDBB680 VA: 0xDBB680
	// RVA: -1 Offset: -1 Slot: 2
	public abstract void OnPlayableCreate(Playable playable);

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB690 Offset: 0xDBB690 VA: 0xDBB690
	// RVA: -1 Offset: -1 Slot: 3
	public abstract void OnPlayableDestroy(Playable playable);

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB6A0 Offset: 0xDBB6A0 VA: 0xDBB6A0
	// RVA: -1 Offset: -1 Slot: 4
	public abstract void OnBehaviourPlay(Playable playable, FrameData info);

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB6B0 Offset: 0xDBB6B0 VA: 0xDBB6B0
	// RVA: -1 Offset: -1 Slot: 5
	public abstract void OnBehaviourPause(Playable playable, FrameData info);

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB6C0 Offset: 0xDBB6C0 VA: 0xDBB6C0
	// RVA: -1 Offset: -1 Slot: 6
	public abstract void PrepareFrame(Playable playable, FrameData info);

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB6D0 Offset: 0xDBB6D0 VA: 0xDBB6D0
	// RVA: -1 Offset: -1 Slot: 7
	public abstract void ProcessFrame(Playable playable, FrameData info, object playerData);
}

// Namespace: UnityEngine.Playables

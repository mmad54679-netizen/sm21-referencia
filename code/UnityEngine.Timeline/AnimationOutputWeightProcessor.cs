// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 348099-348121

internal class AnimationOutputWeightProcessor : ITimelineEvaluateCallback // TypeDefIndex: 5929
{
	// Fields
	private AnimationPlayableOutput m_Output; // 0x10
	private AnimationMotionXToDeltaPlayable m_MotionXPlayable; // 0x20
	private readonly List<AnimationOutputWeightProcessor.WeightInfo> m_Mixers; // 0x30

	// Methods

	// RVA: 0x1E41B30 Offset: 0x1E41B30 VA: 0x1E41B30
	public void .ctor(AnimationPlayableOutput output) { }

	// RVA: 0x1E41BD8 Offset: 0x1E41BD8 VA: 0x1E41BD8
	private void FindMixers() { }

	// RVA: 0x1E41CAC Offset: 0x1E41CAC VA: 0x1E41CAC
	private void FindMixers(Playable parent, int port, Playable node) { }

	// RVA: 0x1E41EF0 Offset: 0x1E41EF0 VA: 0x1E41EF0 Slot: 4
	public void Evaluate() { }
}

// Namespace: 

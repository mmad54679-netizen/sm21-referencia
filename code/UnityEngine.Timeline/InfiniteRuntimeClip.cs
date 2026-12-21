// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 350739-350771

internal class InfiniteRuntimeClip : RuntimeElement // TypeDefIndex: 5976
{
	// Fields
	private Playable m_Playable; // 0x18
	private static readonly long kIntervalEnd; // 0x0

	// Properties
	public override long intervalStart { get; }
	public override long intervalEnd { get; }
	public override bool enable { set; }

	// Methods

	// RVA: 0x1E45EC4 Offset: 0x1E45EC4 VA: 0x1E45EC4
	public void .ctor(Playable playable) { }

	// RVA: 0x1E4D93C Offset: 0x1E4D93C VA: 0x1E4D93C Slot: 6
	public override long get_intervalStart() { }

	// RVA: 0x1E4D944 Offset: 0x1E4D944 VA: 0x1E4D944 Slot: 7
	public override long get_intervalEnd() { }

	// RVA: 0x1E4D9AC Offset: 0x1E4D9AC VA: 0x1E4D9AC Slot: 8
	public override void set_enable(bool value) { }

	// RVA: 0x1E4DA28 Offset: 0x1E4DA28 VA: 0x1E4DA28 Slot: 9
	public override void EvaluateAt(double localTime, FrameData frameData) { }

	// RVA: 0x1E4DA88 Offset: 0x1E4DA88 VA: 0x1E4DA88
	private static void .cctor() { }
}

// Namespace: UnityEngine.Timeline

// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 350982-351008

internal abstract class RuntimeClipBase : RuntimeElement // TypeDefIndex: 5982
{
	// Properties
	public abstract double start { get; }
	public abstract double duration { get; }
	public override long intervalStart { get; }
	public override long intervalEnd { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 11
	public abstract double get_start();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract double get_duration();

	// RVA: 0x1E50C44 Offset: 0x1E50C44 VA: 0x1E50C44 Slot: 6
	public override long get_intervalStart() { }

	// RVA: 0x1E50CC4 Offset: 0x1E50CC4 VA: 0x1E50CC4 Slot: 7
	public override long get_intervalEnd() { }

	// RVA: 0x1E50354 Offset: 0x1E50354 VA: 0x1E50354
	protected void .ctor() { }
}

// Namespace: UnityEngine.Timeline

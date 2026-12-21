// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316126-316149

public class ClampedIntParameter : IntParameter // TypeDefIndex: 5179
{
	// Fields
	public int min; // 0x18
	public int max; // 0x1C

	// Properties
	public override int value { get; set; }

	// Methods

	// RVA: 0x1BE70DC Offset: 0x1BE70DC VA: 0x1BE70DC Slot: 12
	public override int get_value() { }

	// RVA: 0x1BE70E4 Offset: 0x1BE70E4 VA: 0x1BE70E4 Slot: 13
	public override void set_value(int value) { }

	// RVA: 0x1BE716C Offset: 0x1BE716C VA: 0x1BE716C
	public void .ctor(int value, int min, int max, bool overrideState = False) { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4A64 Offset: 0xDF4A64 VA: 0xDF4A64
[Serializable]

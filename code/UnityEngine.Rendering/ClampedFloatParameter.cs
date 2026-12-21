// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316291-316314

public class ClampedFloatParameter : FloatParameter // TypeDefIndex: 5187
{
	// Fields
	public float min; // 0x18
	public float max; // 0x1C

	// Properties
	public override float value { get; set; }

	// Methods

	// RVA: 0x1BE7008 Offset: 0x1BE7008 VA: 0x1BE7008 Slot: 12
	public override float get_value() { }

	// RVA: 0x1BE7010 Offset: 0x1BE7010 VA: 0x1BE7010 Slot: 13
	public override void set_value(float value) { }

	// RVA: 0x1BE70A0 Offset: 0x1BE70A0 VA: 0x1BE70A0
	public void .ctor(float value, float min, float max, bool overrideState = False) { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4C24 Offset: 0xDF4C24 VA: 0xDF4C24
[Serializable]

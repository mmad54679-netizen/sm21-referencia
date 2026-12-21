// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 316315-316338

public class NoInterpClampedFloatParameter : VolumeParameter<float> // TypeDefIndex: 5188
{
	// Fields
	public float min; // 0x18
	public float max; // 0x1C

	// Properties
	public override float value { get; set; }

	// Methods

	// RVA: 0x1DB9294 Offset: 0x1DB9294 VA: 0x1DB9294 Slot: 12
	public override float get_value() { }

	// RVA: 0x1DB929C Offset: 0x1DB929C VA: 0x1DB929C Slot: 13
	public override void set_value(float value) { }

	// RVA: 0x1DB932C Offset: 0x1DB932C VA: 0x1DB932C
	public void .ctor(float value, float min, float max, bool overrideState = False) { }
}

// Namespace: UnityEngine.Rendering
[DebuggerDisplayAttribute] // RVA: 0xDF4C5C Offset: 0xDF4C5C VA: 0xDF4C5C
[Serializable]

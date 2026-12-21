// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 264633-264674

public struct Keyframe // TypeDefIndex: 3819
{
	// Fields
	private float m_Time; // 0x0
	private float m_Value; // 0x4
	private float m_InTangent; // 0x8
	private float m_OutTangent; // 0xC
	private int m_WeightedMode; // 0x10
	private float m_InWeight; // 0x14
	private float m_OutWeight; // 0x18

	// Properties
	public float time { get; set; }
	public float value { set; }
	public float inTangent { set; }
	public float outTangent { set; }

	// Methods

	// RVA: 0xF565C4 Offset: 0xF565C4 VA: 0xF565C4
	public void .ctor(float time, float value) { }

	// RVA: 0xF565D4 Offset: 0xF565D4 VA: 0xF565D4
	public void .ctor(float time, float value, float inTangent, float outTangent) { }

	// RVA: 0xF565E8 Offset: 0xF565E8 VA: 0xF565E8
	public float get_time() { }

	// RVA: 0xF565F0 Offset: 0xF565F0 VA: 0xF565F0
	public void set_time(float value) { }

	// RVA: 0xF565F8 Offset: 0xF565F8 VA: 0xF565F8
	public void set_value(float value) { }

	// RVA: 0xF56600 Offset: 0xF56600 VA: 0xF56600
	public void set_inTangent(float value) { }

	// RVA: 0xF56608 Offset: 0xF56608 VA: 0xF56608
	public void set_outTangent(float value) { }
}

// Namespace: UnityEngine

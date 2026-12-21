// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 285355-285397

public struct AnimatorStateInfo // TypeDefIndex: 4427
{
	// Fields
	private int m_Name; // 0x0
	private int m_Path; // 0x4
	private int m_FullPath; // 0x8
	private float m_NormalizedTime; // 0xC
	private float m_Length; // 0x10
	private float m_Speed; // 0x14
	private float m_SpeedMultiplier; // 0x18
	private int m_Tag; // 0x1C
	private int m_Loop; // 0x20

	// Properties
	public int fullPathHash { get; }
	public int shortNameHash { get; }
	public float normalizedTime { get; }
	public float length { get; }

	// Methods

	// RVA: 0xF6841C Offset: 0xF6841C VA: 0xF6841C
	public bool IsName(string name) { }

	// RVA: 0xF68424 Offset: 0xF68424 VA: 0xF68424
	public int get_fullPathHash() { }

	// RVA: 0xF6842C Offset: 0xF6842C VA: 0xF6842C
	public int get_shortNameHash() { }

	// RVA: 0xF68434 Offset: 0xF68434 VA: 0xF68434
	public float get_normalizedTime() { }

	// RVA: 0xF6843C Offset: 0xF6843C VA: 0xF6843C
	public float get_length() { }

	// RVA: 0xF68444 Offset: 0xF68444 VA: 0xF68444
	public bool IsTag(string tag) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDC531C Offset: 0xDC531C VA: 0xDC531C
[RequiredByNativeCodeAttribute] // RVA: 0xDC531C Offset: 0xDC531C VA: 0xDC531C

// namespace: (global)
// kind: struct
// source: dump.cs lines 295727-295805

public struct ParticleSystem.Particle // TypeDefIndex: 4675
{
	// Fields
	private Vector3 m_Position; // 0x0
	private Vector3 m_Velocity; // 0xC
	private Vector3 m_AnimatedVelocity; // 0x18
	private Vector3 m_InitialVelocity; // 0x24
	private Vector3 m_AxisOfRotation; // 0x30
	private Vector3 m_Rotation; // 0x3C
	private Vector3 m_AngularVelocity; // 0x48
	private Vector3 m_StartSize; // 0x54
	private Color32 m_StartColor; // 0x60
	private uint m_RandomSeed; // 0x64
	private uint m_ParentRandomSeed; // 0x68
	private float m_Lifetime; // 0x6C
	private float m_StartLifetime; // 0x70
	private int m_MeshIndex; // 0x74
	private float m_EmitAccumulator0; // 0x78
	private float m_EmitAccumulator1; // 0x7C
	private uint m_Flags; // 0x80

	// Properties
	[ObsoleteAttribute] // RVA: 0xDE4328 Offset: 0xDE4328 VA: 0xDE4328
	public float lifetime { set; }
	public Vector3 position { get; set; }
	public Vector3 velocity { set; }
	public float remainingLifetime { get; set; }
	public float startLifetime { get; set; }
	public Color32 startColor { set; }
	public uint randomSeed { set; }
	public float startSize { set; }
	public Vector3 rotation3D { set; }
	public Vector3 angularVelocity3D { set; }

	// Methods

	// RVA: 0xF6C6BC Offset: 0xF6C6BC VA: 0xF6C6BC
	public void set_lifetime(float value) { }

	// RVA: 0xF6C6C4 Offset: 0xF6C6C4 VA: 0xF6C6C4
	public Vector3 get_position() { }

	// RVA: 0xF6C6D0 Offset: 0xF6C6D0 VA: 0xF6C6D0
	public void set_position(Vector3 value) { }

	// RVA: 0xF6C6DC Offset: 0xF6C6DC VA: 0xF6C6DC
	public void set_velocity(Vector3 value) { }

	// RVA: 0xF6C6E8 Offset: 0xF6C6E8 VA: 0xF6C6E8
	public float get_remainingLifetime() { }

	// RVA: 0xF6C6F0 Offset: 0xF6C6F0 VA: 0xF6C6F0
	public void set_remainingLifetime(float value) { }

	// RVA: 0xF6C6F8 Offset: 0xF6C6F8 VA: 0xF6C6F8
	public float get_startLifetime() { }

	// RVA: 0xF6C700 Offset: 0xF6C700 VA: 0xF6C700
	public void set_startLifetime(float value) { }

	// RVA: 0xF6C708 Offset: 0xF6C708 VA: 0xF6C708
	public void set_startColor(Color32 value) { }

	// RVA: 0xF6C710 Offset: 0xF6C710 VA: 0xF6C710
	public void set_randomSeed(uint value) { }

	// RVA: 0xF6C718 Offset: 0xF6C718 VA: 0xF6C718
	public void set_startSize(float value) { }

	// RVA: 0xF6C768 Offset: 0xF6C768 VA: 0xF6C768
	public void set_rotation3D(Vector3 value) { }

	// RVA: 0xF6C770 Offset: 0xF6C770 VA: 0xF6C770
	public void set_angularVelocity3D(Vector3 value) { }
}

// Namespace: 
[NativeTypeAttribute] // RVA: 0xDE37DC Offset: 0xDE37DC VA: 0xDE37DC
[Serializable]

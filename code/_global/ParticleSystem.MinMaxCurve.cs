// namespace: (global)
// kind: struct
// source: dump.cs lines 295806-295842

public struct ParticleSystem.MinMaxCurve // TypeDefIndex: 4676
{
	// Fields
	[SerializeField] // RVA: 0xDE394C Offset: 0xDE394C VA: 0xDE394C
	private ParticleSystemCurveMode m_Mode; // 0x0
	[SerializeField] // RVA: 0xDE395C Offset: 0xDE395C VA: 0xDE395C
	private float m_CurveMultiplier; // 0x4
	[SerializeField] // RVA: 0xDE396C Offset: 0xDE396C VA: 0xDE396C
	private AnimationCurve m_CurveMin; // 0x8
	[SerializeField] // RVA: 0xDE397C Offset: 0xDE397C VA: 0xDE397C
	private AnimationCurve m_CurveMax; // 0x10
	[SerializeField] // RVA: 0xDE398C Offset: 0xDE398C VA: 0xDE398C
	private float m_ConstantMin; // 0x18
	[SerializeField] // RVA: 0xDE399C Offset: 0xDE399C VA: 0xDE399C
	private float m_ConstantMax; // 0x1C

	// Properties
	public ParticleSystemCurveMode mode { get; }

	// Methods

	// RVA: 0xF6C670 Offset: 0xF6C670 VA: 0xF6C670
	public void .ctor(float constant) { }

	// RVA: 0xF6C684 Offset: 0xF6C684 VA: 0xF6C684
	public ParticleSystemCurveMode get_mode() { }

	// RVA: 0xF6C68C Offset: 0xF6C68C VA: 0xF6C68C
	public float Evaluate(float time) { }

	// RVA: 0xF6C698 Offset: 0xF6C698 VA: 0xF6C698
	public float Evaluate(float time, float lerpFactor) { }
}

// Namespace: 
[NativeTypeAttribute] // RVA: 0xDE382C Offset: 0xDE382C VA: 0xDE382C
[Serializable]

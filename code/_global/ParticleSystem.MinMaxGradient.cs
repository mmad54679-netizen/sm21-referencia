// namespace: (global)
// kind: struct
// source: dump.cs lines 295843-295878

public struct ParticleSystem.MinMaxGradient // TypeDefIndex: 4677
{
	// Fields
	[SerializeField] // RVA: 0xDE39AC Offset: 0xDE39AC VA: 0xDE39AC
	private ParticleSystemGradientMode m_Mode; // 0x0
	[SerializeField] // RVA: 0xDE39BC Offset: 0xDE39BC VA: 0xDE39BC
	private Gradient m_GradientMin; // 0x8
	[SerializeField] // RVA: 0xDE39CC Offset: 0xDE39CC VA: 0xDE39CC
	private Gradient m_GradientMax; // 0x10
	[SerializeField] // RVA: 0xDE39DC Offset: 0xDE39DC VA: 0xDE39DC
	private Color m_ColorMin; // 0x18
	[SerializeField] // RVA: 0xDE39EC Offset: 0xDE39EC VA: 0xDE39EC
	private Color m_ColorMax; // 0x28

	// Properties
	public Color color { get; }

	// Methods

	// RVA: 0xF6C6A0 Offset: 0xF6C6A0 VA: 0xF6C6A0
	public void .ctor(Color color) { }

	// RVA: 0xF6C6A8 Offset: 0xF6C6A8 VA: 0xF6C6A8
	public void .ctor(Gradient gradient) { }

	// RVA: 0xF6C6B0 Offset: 0xF6C6B0 VA: 0xF6C6B0
	public Color get_color() { }

	// RVA: 0x2BC8DB4 Offset: 0x2BC8DB4 VA: 0x2BC8DB4
	public static ParticleSystem.MinMaxGradient op_Implicit(Color color) { }

	// RVA: 0x2BC8E10 Offset: 0x2BC8E10 VA: 0x2BC8E10
	public static ParticleSystem.MinMaxGradient op_Implicit(Gradient gradient) { }
}

// Namespace: 

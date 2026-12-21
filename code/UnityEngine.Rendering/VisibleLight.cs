// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 281167-281218

public struct VisibleLight : IEquatable<VisibleLight> // TypeDefIndex: 4302
{
	// Fields
	private LightType m_LightType; // 0x0
	private Color m_FinalColor; // 0x4
	private Rect m_ScreenRect; // 0x14
	private Matrix4x4 m_LocalToWorldMatrix; // 0x24
	private float m_Range; // 0x64
	private float m_SpotAngle; // 0x68
	private int m_InstanceId; // 0x6C
	private VisibleLightFlags m_Flags; // 0x70

	// Properties
	public Light light { get; }
	public LightType lightType { get; }
	public Color finalColor { get; }
	public Matrix4x4 localToWorldMatrix { get; }
	public float range { get; }
	public float spotAngle { get; }

	// Methods

	// RVA: 0xF555A8 Offset: 0xF555A8 VA: 0xF555A8
	public Light get_light() { }

	// RVA: 0xF555B0 Offset: 0xF555B0 VA: 0xF555B0
	public LightType get_lightType() { }

	// RVA: 0xF555B8 Offset: 0xF555B8 VA: 0xF555B8
	public Color get_finalColor() { }

	// RVA: 0xF555C4 Offset: 0xF555C4 VA: 0xF555C4
	public Matrix4x4 get_localToWorldMatrix() { }

	// RVA: 0xF555E0 Offset: 0xF555E0 VA: 0xF555E0
	public float get_range() { }

	// RVA: 0xF555E8 Offset: 0xF555E8 VA: 0xF555E8
	public float get_spotAngle() { }

	// RVA: 0xF555F0 Offset: 0xF555F0 VA: 0xF555F0 Slot: 4
	public bool Equals(VisibleLight other) { }

	// RVA: 0xF55630 Offset: 0xF55630 VA: 0xF55630 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF55638 Offset: 0xF55638 VA: 0xF55638 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Rendering
[FlagsAttribute] // RVA: 0xDB1650 Offset: 0xDB1650 VA: 0xDB1650

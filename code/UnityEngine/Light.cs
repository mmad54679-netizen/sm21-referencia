// namespace: UnityEngine
// kind: class
// source: dump.cs lines 267301-267393

public sealed class Light : Behaviour // TypeDefIndex: 3873
{
	// Fields
	private int m_BakedIndex; // 0x18

	// Properties
	[NativePropertyAttribute] // RVA: 0xDBE3D8 Offset: 0xDBE3D8 VA: 0xDBE3D8
	public LightType type { get; }
	public float spotAngle { get; }
	public float innerSpotAngle { get; }
	public Color color { get; }
	public float intensity { get; set; }
	public float bounceIntensity { get; }
	public float shadowBias { get; }
	public float shadowNormalBias { get; }
	public float shadowNearPlane { get; }
	public float range { get; }
	public LightBakingOutput bakingOutput { get; }
	public LightShadows shadows { get; set; }
	public float shadowStrength { get; }

	// Methods

	// RVA: 0x2315B90 Offset: 0x2315B90 VA: 0x2315B90
	public LightType get_type() { }

	// RVA: 0x23148AC Offset: 0x23148AC VA: 0x23148AC
	public float get_spotAngle() { }

	// RVA: 0x23197E8 Offset: 0x23197E8 VA: 0x23197E8
	public float get_innerSpotAngle() { }

	// RVA: 0x2314608 Offset: 0x2314608 VA: 0x2314608
	public Color get_color() { }

	// RVA: 0x2314664 Offset: 0x2314664 VA: 0x2314664
	public float get_intensity() { }

	// RVA: 0x2319878 Offset: 0x2319878 VA: 0x2319878
	public void set_intensity(float value) { }

	// RVA: 0x23146A4 Offset: 0x23146A4 VA: 0x23146A4
	public float get_bounceIntensity() { }

	// RVA: 0x23198C8 Offset: 0x23198C8 VA: 0x23198C8
	public float get_shadowBias() { }

	// RVA: 0x2319908 Offset: 0x2319908 VA: 0x2319908
	public float get_shadowNormalBias() { }

	// RVA: 0x2319948 Offset: 0x2319948 VA: 0x2319948
	public float get_shadowNearPlane() { }

	// RVA: 0x2314BC8 Offset: 0x2314BC8 VA: 0x2314BC8
	public float get_range() { }

	// RVA: 0x2319988 Offset: 0x2319988 VA: 0x2319988
	public LightBakingOutput get_bakingOutput() { }

	[NativeMethodAttribute] // RVA: 0xDB67D8 Offset: 0xDB67D8 VA: 0xDB67D8
	// RVA: 0x2314A20 Offset: 0x2314A20 VA: 0x2314A20
	public LightShadows get_shadows() { }

	[FreeFunctionAttribute] // RVA: 0xDB6810 Offset: 0xDB6810 VA: 0xDB6810
	// RVA: 0x2319A4C Offset: 0x2319A4C VA: 0x2319A4C
	public void set_shadows(LightShadows value) { }

	// RVA: 0x2319A9C Offset: 0x2319A9C VA: 0x2319A9C
	public float get_shadowStrength() { }

	// RVA: 0x2319ADC Offset: 0x2319ADC VA: 0x2319ADC
	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer) { }

	[FreeFunctionAttribute] // RVA: 0xDB6854 Offset: 0xDB6854 VA: 0xDB6854
	// RVA: 0x2319B38 Offset: 0x2319B38 VA: 0x2319B38
	public void AddCommandBuffer(LightEvent evt, CommandBuffer buffer, ShadowMapPass shadowPassMask) { }

	// RVA: 0x2319BA0 Offset: 0x2319BA0 VA: 0x2319BA0
	public void RemoveCommandBuffer(LightEvent evt, CommandBuffer buffer) { }

	// RVA: 0x2319BF8 Offset: 0x2319BF8 VA: 0x2319BF8
	public void .ctor() { }

	// RVA: 0x2319828 Offset: 0x2319828 VA: 0x2319828
	private void get_color_Injected(out Color ret) { }

	// RVA: 0x23199FC Offset: 0x23199FC VA: 0x23199FC
	private void get_bakingOutput_Injected(out LightBakingOutput ret) { }
}

// Namespace: UnityEngine
[RequireComponent] // RVA: 0xDAE268 Offset: 0xDAE268 VA: 0xDAE268
[NativeHeaderAttribute] // RVA: 0xDAE268 Offset: 0xDAE268 VA: 0xDAE268

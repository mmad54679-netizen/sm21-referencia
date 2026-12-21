// namespace: Cinemachine
// kind: struct
// source: dump.cs lines 358813-358839

public struct CinemachineBlendDefinition // TypeDefIndex: 6217
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0A954 Offset: 0xE0A954 VA: 0xE0A954
	public CinemachineBlendDefinition.Style m_Style; // 0x0
	[TooltipAttribute] // RVA: 0xE0A98C Offset: 0xE0A98C VA: 0xE0A98C
	public float m_Time; // 0x4
	public AnimationCurve m_CustomCurve; // 0x8
	private static AnimationCurve[] sStandardCurves; // 0x0

	// Properties
	public AnimationCurve BlendCurve { get; }

	// Methods

	// RVA: 0xF53614 Offset: 0xF53614 VA: 0xF53614
	public void .ctor(CinemachineBlendDefinition.Style style, float time) { }

	// RVA: 0xF53624 Offset: 0xF53624 VA: 0xF53624
	private void CreateStandardCurves() { }

	// RVA: 0xF53628 Offset: 0xF53628 VA: 0xF53628
	public AnimationCurve get_BlendCurve() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE06800 Offset: 0xE06800 VA: 0xE06800

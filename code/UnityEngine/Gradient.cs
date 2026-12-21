// namespace: UnityEngine
// kind: class
// source: dump.cs lines 270286-270354

public class Gradient : IEquatable<Gradient> // TypeDefIndex: 3934
{
	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public GradientColorKey[] colorKeys { get; }
	public GradientAlphaKey[] alphaKeys { get; }
	public GradientMode mode { set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB7A70 Offset: 0xDB7A70 VA: 0xDB7A70
	// RVA: 0x2317748 Offset: 0x2317748 VA: 0x2317748
	private static IntPtr Init() { }

	[FreeFunctionAttribute] // RVA: 0xDB7AB4 Offset: 0xDB7AB4 VA: 0xDB7AB4
	// RVA: 0x231777C Offset: 0x231777C VA: 0x231777C
	private void Cleanup() { }

	[FreeFunctionAttribute] // RVA: 0xDB7AFC Offset: 0xDB7AFC VA: 0xDB7AFC
	// RVA: 0x23177BC Offset: 0x23177BC VA: 0x23177BC
	private bool Internal_Equals(IntPtr other) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB7B44 Offset: 0xDB7B44 VA: 0xDB7B44
	// RVA: 0x231780C Offset: 0x231780C VA: 0x231780C
	public void .ctor() { }

	// RVA: 0x2317858 Offset: 0x2317858 VA: 0x2317858 Slot: 1
	protected override void Finalize() { }

	[FreeFunctionAttribute] // RVA: 0xDB7B54 Offset: 0xDB7B54 VA: 0xDB7B54
	// RVA: 0x23178E4 Offset: 0x23178E4 VA: 0x23178E4
	public Color Evaluate(float time) { }

	[FreeFunctionAttribute] // RVA: 0xDB7B9C Offset: 0xDB7B9C VA: 0xDB7B9C
	// RVA: 0x23179B0 Offset: 0x23179B0 VA: 0x23179B0
	public GradientColorKey[] get_colorKeys() { }

	[FreeFunctionAttribute] // RVA: 0xDB7BE4 Offset: 0xDB7BE4 VA: 0xDB7BE4
	// RVA: 0x23179F0 Offset: 0x23179F0 VA: 0x23179F0
	public GradientAlphaKey[] get_alphaKeys() { }

	// RVA: 0x2317A30 Offset: 0x2317A30 VA: 0x2317A30
	public void set_mode(GradientMode value) { }

	[FreeFunctionAttribute] // RVA: 0xDB7C2C Offset: 0xDB7C2C VA: 0xDB7C2C
	// RVA: 0x2317A80 Offset: 0x2317A80 VA: 0x2317A80
	public void SetKeys(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys) { }

	// RVA: 0x2317AD8 Offset: 0x2317AD8 VA: 0x2317AD8 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x2317BB4 Offset: 0x2317BB4 VA: 0x2317BB4 Slot: 4
	public bool Equals(Gradient other) { }

	// RVA: 0x2317C84 Offset: 0x2317C84 VA: 0x2317C84 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2317950 Offset: 0x2317950 VA: 0x2317950
	private void Evaluate_Injected(float time, out Color ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAEA28 Offset: 0xDAEA28 VA: 0xDAEA28
[RequiredByNativeCodeAttribute] // RVA: 0xDAEA28 Offset: 0xDAEA28 VA: 0xDAEA28
[DefaultMemberAttribute] // RVA: 0xDAEA28 Offset: 0xDAEA28 VA: 0xDAEA28
[NativeClassAttribute] // RVA: 0xDAEA28 Offset: 0xDAEA28 VA: 0xDAEA28
[NativeTypeAttribute] // RVA: 0xDAEA28 Offset: 0xDAEA28 VA: 0xDAEA28

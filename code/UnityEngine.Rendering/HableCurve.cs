// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 314638-314714

public class HableCurve // TypeDefIndex: 5149
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDF5458 Offset: 0xDF5458 VA: 0xDF5458
	private float <whitePoint>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDF5468 Offset: 0xDF5468 VA: 0xDF5468
	private float <inverseWhitePoint>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xDF5478 Offset: 0xDF5478 VA: 0xDF5478
	private float <x0>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDF5488 Offset: 0xDF5488 VA: 0xDF5488
	private float <x1>k__BackingField; // 0x1C
	public readonly HableCurve.Segment[] segments; // 0x20
	public readonly HableCurve.Uniforms uniforms; // 0x28

	// Properties
	public float whitePoint { get; set; }
	public float inverseWhitePoint { get; set; }
	public float x0 { get; set; }
	public float x1 { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5D00 Offset: 0xDF5D00 VA: 0xDF5D00
	// RVA: 0x1DB7F04 Offset: 0x1DB7F04 VA: 0x1DB7F04
	public float get_whitePoint() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D10 Offset: 0xDF5D10 VA: 0xDF5D10
	// RVA: 0x1DB7F0C Offset: 0x1DB7F0C VA: 0x1DB7F0C
	private void set_whitePoint(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D20 Offset: 0xDF5D20 VA: 0xDF5D20
	// RVA: 0x1DB7F14 Offset: 0x1DB7F14 VA: 0x1DB7F14
	public float get_inverseWhitePoint() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D30 Offset: 0xDF5D30 VA: 0xDF5D30
	// RVA: 0x1DB7F1C Offset: 0x1DB7F1C VA: 0x1DB7F1C
	private void set_inverseWhitePoint(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D40 Offset: 0xDF5D40 VA: 0xDF5D40
	// RVA: 0x1DB7F24 Offset: 0x1DB7F24 VA: 0x1DB7F24
	public float get_x0() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D50 Offset: 0xDF5D50 VA: 0xDF5D50
	// RVA: 0x1DB7F2C Offset: 0x1DB7F2C VA: 0x1DB7F2C
	private void set_x0(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D60 Offset: 0xDF5D60 VA: 0xDF5D60
	// RVA: 0x1DB7F34 Offset: 0x1DB7F34 VA: 0x1DB7F34
	public float get_x1() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5D70 Offset: 0xDF5D70 VA: 0xDF5D70
	// RVA: 0x1DB7F3C Offset: 0x1DB7F3C VA: 0x1DB7F3C
	private void set_x1(float value) { }

	// RVA: 0x1DB7F44 Offset: 0x1DB7F44 VA: 0x1DB7F44
	public void .ctor() { }

	// RVA: 0x1DB808C Offset: 0x1DB808C VA: 0x1DB808C
	public float Eval(float x) { }

	// RVA: 0x1DB81B4 Offset: 0x1DB81B4 VA: 0x1DB81B4
	public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma) { }

	// RVA: 0x1DB8354 Offset: 0x1DB8354 VA: 0x1DB8354
	private void InitSegments(HableCurve.DirectParams srcParams) { }

	// RVA: 0x1DB87C4 Offset: 0x1DB87C4 VA: 0x1DB87C4
	private void SolveAB(out float lnA, out float B, float x0, float y0, float m) { }

	// RVA: 0x1DB8700 Offset: 0x1DB8700 VA: 0x1DB8700
	private void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1) { }

	// RVA: 0x1DB872C Offset: 0x1DB872C VA: 0x1DB872C
	private float EvalDerivativeLinearGamma(float m, float b, float g, float x) { }
}

// Namespace: 

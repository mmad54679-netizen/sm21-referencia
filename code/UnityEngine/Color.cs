// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 270086-270206

public struct Color : IEquatable<Color> // TypeDefIndex: 3928
{
	// Fields
	public float r; // 0x0
	public float g; // 0x4
	public float b; // 0x8
	public float a; // 0xC

	// Properties
	public static Color red { get; }
	public static Color green { get; }
	public static Color blue { get; }
	public static Color white { get; }
	public static Color black { get; }
	public static Color yellow { get; }
	public static Color cyan { get; }
	public static Color magenta { get; }
	public static Color gray { get; }
	public static Color grey { get; }
	public static Color clear { get; }
	public float grayscale { get; }
	public Color linear { get; }
	public Color gamma { get; }
	public float maxColorComponent { get; }

	// Methods

	// RVA: 0xF55E64 Offset: 0xF55E64 VA: 0xF55E64
	public void .ctor(float r, float g, float b, float a) { }

	// RVA: 0xF55E70 Offset: 0xF55E70 VA: 0xF55E70
	public void .ctor(float r, float g, float b) { }

	// RVA: 0xF55E84 Offset: 0xF55E84 VA: 0xF55E84 Slot: 3
	public override string ToString() { }

	// RVA: 0xF55E8C Offset: 0xF55E8C VA: 0xF55E8C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF55E94 Offset: 0xF55E94 VA: 0xF55E94 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF55E9C Offset: 0xF55E9C VA: 0xF55E9C Slot: 4
	public bool Equals(Color other) { }

	// RVA: 0x230CA34 Offset: 0x230CA34 VA: 0x230CA34
	public static Color op_Multiply(Color a, Color b) { }

	// RVA: 0x230CA48 Offset: 0x230CA48 VA: 0x230CA48
	public static Color op_Multiply(Color a, float b) { }

	// RVA: 0x230CA5C Offset: 0x230CA5C VA: 0x230CA5C
	public static Color op_Multiply(float b, Color a) { }

	// RVA: 0x230CA74 Offset: 0x230CA74 VA: 0x230CA74
	public static bool op_Equality(Color lhs, Color rhs) { }

	// RVA: 0x230CB7C Offset: 0x230CB7C VA: 0x230CB7C
	public static bool op_Inequality(Color lhs, Color rhs) { }

	// RVA: 0x230CB98 Offset: 0x230CB98 VA: 0x230CB98
	public static Color Lerp(Color a, Color b, float t) { }

	// RVA: 0xF55EA4 Offset: 0xF55EA4 VA: 0xF55EA4
	internal Color RGBMultiplied(float multiplier) { }

	// RVA: 0x230CC94 Offset: 0x230CC94 VA: 0x230CC94
	public static Color get_red() { }

	// RVA: 0x230CCA8 Offset: 0x230CCA8 VA: 0x230CCA8
	public static Color get_green() { }

	// RVA: 0x230CCBC Offset: 0x230CCBC VA: 0x230CCBC
	public static Color get_blue() { }

	// RVA: 0x230CCD0 Offset: 0x230CCD0 VA: 0x230CCD0
	public static Color get_white() { }

	// RVA: 0x230CCE4 Offset: 0x230CCE4 VA: 0x230CCE4
	public static Color get_black() { }

	// RVA: 0x230CCF8 Offset: 0x230CCF8 VA: 0x230CCF8
	public static Color get_yellow() { }

	// RVA: 0x230CD14 Offset: 0x230CD14 VA: 0x230CD14
	public static Color get_cyan() { }

	// RVA: 0x230CD28 Offset: 0x230CD28 VA: 0x230CD28
	public static Color get_magenta() { }

	// RVA: 0x230CD3C Offset: 0x230CD3C VA: 0x230CD3C
	public static Color get_gray() { }

	// RVA: 0x230CD50 Offset: 0x230CD50 VA: 0x230CD50
	public static Color get_grey() { }

	// RVA: 0x230CD64 Offset: 0x230CD64 VA: 0x230CD64
	public static Color get_clear() { }

	// RVA: 0xF55EC0 Offset: 0xF55EC0 VA: 0xF55EC0
	public float get_grayscale() { }

	// RVA: 0xF55EF8 Offset: 0xF55EF8 VA: 0xF55EF8
	public Color get_linear() { }

	// RVA: 0xF55F00 Offset: 0xF55F00 VA: 0xF55F00
	public Color get_gamma() { }

	// RVA: 0xF55F08 Offset: 0xF55F08 VA: 0xF55F08
	public float get_maxColorComponent() { }

	// RVA: 0x230C8E4 Offset: 0x230C8E4 VA: 0x230C8E4
	public static Vector4 op_Implicit(Color c) { }

	// RVA: 0x230CF94 Offset: 0x230CF94 VA: 0x230CF94
	public static Color op_Implicit(Vector4 v) { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAE938 Offset: 0xDAE938 VA: 0xDAE938
[DefaultMemberAttribute] // RVA: 0xDAE938 Offset: 0xDAE938 VA: 0xDAE938

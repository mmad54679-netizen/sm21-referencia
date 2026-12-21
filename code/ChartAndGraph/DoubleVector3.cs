// namespace: ChartAndGraph
// kind: struct
// source: dump.cs lines 577146-577322

public struct DoubleVector3 // TypeDefIndex: 11661
{
	// Fields
	public double x; // 0x0
	public double y; // 0x8
	public double z; // 0x10

	// Properties
	public double Item { get; set; }
	public DoubleVector3 normalized { get; }
	public double magnitude { get; }
	public double sqrMagnitude { get; }
	public static DoubleVector3 zero { get; }
	public static DoubleVector3 one { get; }
	public static DoubleVector3 forward { get; }
	public static DoubleVector3 back { get; }
	public static DoubleVector3 up { get; }
	public static DoubleVector3 down { get; }
	public static DoubleVector3 left { get; }
	public static DoubleVector3 right { get; }
	[ObsoleteAttribute] // RVA: 0xE6EDF8 Offset: 0xE6EDF8 VA: 0xE6EDF8
	public static DoubleVector3 fwd { get; }

	// Methods

	// RVA: 0xF4575C Offset: 0xF4575C VA: 0xF4575C
	public double get_Item(int index) { }

	// RVA: 0xF45764 Offset: 0xF45764 VA: 0xF45764
	public void set_Item(int index, double value) { }

	// RVA: 0xF4576C Offset: 0xF4576C VA: 0xF4576C
	public Vector2 ToVector2() { }

	// RVA: 0xF457A4 Offset: 0xF457A4 VA: 0xF457A4
	public Vector3 ToVector3() { }

	// RVA: 0xF457AC Offset: 0xF457AC VA: 0xF457AC
	public Vector3 ToVector4() { }

	// RVA: 0xF457B4 Offset: 0xF457B4 VA: 0xF457B4
	public DoubleVector4 ToDoubleVector4() { }

	// RVA: 0xF457BC Offset: 0xF457BC VA: 0xF457BC
	public DoubleVector2 ToDoubleVector2() { }

	// RVA: 0xF457C4 Offset: 0xF457C4 VA: 0xF457C4
	public DoubleVector3 get_normalized() { }

	// RVA: 0xF457D0 Offset: 0xF457D0 VA: 0xF457D0
	public double get_magnitude() { }

	// RVA: 0xF457D8 Offset: 0xF457D8 VA: 0xF457D8
	public double get_sqrMagnitude() { }

	// RVA: 0x1D69A0C Offset: 0x1D69A0C VA: 0x1D69A0C
	public static DoubleVector3 get_zero() { }

	// RVA: 0x1D69A28 Offset: 0x1D69A28 VA: 0x1D69A28
	public static DoubleVector3 get_one() { }

	// RVA: 0x1D69A38 Offset: 0x1D69A38 VA: 0x1D69A38
	public static DoubleVector3 get_forward() { }

	// RVA: 0x1D69A48 Offset: 0x1D69A48 VA: 0x1D69A48
	public static DoubleVector3 get_back() { }

	// RVA: 0x1D69A58 Offset: 0x1D69A58 VA: 0x1D69A58
	public static DoubleVector3 get_up() { }

	// RVA: 0x1D69A68 Offset: 0x1D69A68 VA: 0x1D69A68
	public static DoubleVector3 get_down() { }

	// RVA: 0x1D69A78 Offset: 0x1D69A78 VA: 0x1D69A78
	public static DoubleVector3 get_left() { }

	// RVA: 0x1D69A88 Offset: 0x1D69A88 VA: 0x1D69A88
	public static DoubleVector3 get_right() { }

	// RVA: 0x1D69A98 Offset: 0x1D69A98 VA: 0x1D69A98
	public static DoubleVector3 get_fwd() { }

	// RVA: 0xF457F8 Offset: 0xF457F8 VA: 0xF457F8
	public void .ctor(double x, double y, double z) { }

	// RVA: 0xF45804 Offset: 0xF45804 VA: 0xF45804
	public void .ctor(double x, double y) { }

	// RVA: 0x1D69AA8 Offset: 0x1D69AA8 VA: 0x1D69AA8
	public static DoubleVector3 Lerp(DoubleVector3 a, DoubleVector3 b, double t) { }

	// RVA: 0x1D69B84 Offset: 0x1D69B84 VA: 0x1D69B84
	public static DoubleVector3 LerpUnclamped(DoubleVector3 a, DoubleVector3 b, double t) { }

	// RVA: 0x1D69BAC Offset: 0x1D69BAC VA: 0x1D69BAC
	public static DoubleVector3 MoveTowards(DoubleVector3 current, DoubleVector3 target, double maxDistanceDelta) { }

	// RVA: 0xF45810 Offset: 0xF45810 VA: 0xF45810
	public void Set(double new_x, double new_y, double new_z) { }

	// RVA: 0x1D69CAC Offset: 0x1D69CAC VA: 0x1D69CAC
	public static DoubleVector3 Scale(DoubleVector3 a, DoubleVector3 b) { }

	// RVA: 0xF4581C Offset: 0xF4581C VA: 0xF4581C
	public void Scale(DoubleVector3 scale) { }

	// RVA: 0x1D69CDC Offset: 0x1D69CDC VA: 0x1D69CDC
	public static DoubleVector3 Cross(DoubleVector3 lhs, DoubleVector3 rhs) { }

	// RVA: 0xF4583C Offset: 0xF4583C VA: 0xF4583C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF45844 Offset: 0xF45844 VA: 0xF45844 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x1D69DCC Offset: 0x1D69DCC VA: 0x1D69DCC
	public static DoubleVector3 Reflect(DoubleVector3 inDirection, DoubleVector3 inNormal) { }

	// RVA: 0x1D698E0 Offset: 0x1D698E0 VA: 0x1D698E0
	public static DoubleVector3 Normalize(DoubleVector3 value) { }

	// RVA: 0xF4584C Offset: 0xF4584C VA: 0xF4584C
	public void Normalize() { }

	// RVA: 0x1D69E04 Offset: 0x1D69E04 VA: 0x1D69E04
	public static double Dot(DoubleVector3 lhs, DoubleVector3 rhs) { }

	// RVA: 0x1D69F40 Offset: 0x1D69F40 VA: 0x1D69F40
	public static double Distance(DoubleVector3 a, DoubleVector3 b) { }

	// RVA: 0x1D6A014 Offset: 0x1D6A014 VA: 0x1D6A014
	public static DoubleVector3 ClampMagnitude(DoubleVector3 vector, double maxLength) { }

	// RVA: 0x1D69E30 Offset: 0x1D69E30 VA: 0x1D69E30
	public static double Magnitude(DoubleVector3 a) { }

	// RVA: 0x1D6A060 Offset: 0x1D6A060 VA: 0x1D6A060
	public static double SqrMagnitude(DoubleVector3 a) { }

	// RVA: 0x1D6A078 Offset: 0x1D6A078 VA: 0x1D6A078
	public static DoubleVector3 Min(DoubleVector3 lhs, DoubleVector3 rhs) { }

	// RVA: 0x1D6A148 Offset: 0x1D6A148 VA: 0x1D6A148
	public static DoubleVector3 Max(DoubleVector3 lhs, DoubleVector3 rhs) { }

	// RVA: 0x1D69C90 Offset: 0x1D69C90 VA: 0x1D69C90
	public static DoubleVector3 op_Addition(DoubleVector3 a, DoubleVector3 b) { }

	// RVA: 0x1D69C60 Offset: 0x1D69C60 VA: 0x1D69C60
	public static DoubleVector3 op_Subtraction(DoubleVector3 a, DoubleVector3 b) { }

	// RVA: 0x1D6A218 Offset: 0x1D6A218 VA: 0x1D6A218
	public static DoubleVector3 op_UnaryNegation(DoubleVector3 a) { }

	// RVA: 0x1D69C80 Offset: 0x1D69C80 VA: 0x1D69C80
	public static DoubleVector3 op_Multiply(DoubleVector3 a, double d) { }

	// RVA: 0x1D69E1C Offset: 0x1D69E1C VA: 0x1D69E1C
	public static DoubleVector3 op_Multiply(double d, DoubleVector3 a) { }

	// RVA: 0x1D69C70 Offset: 0x1D69C70 VA: 0x1D69C70
	public static DoubleVector3 op_Division(DoubleVector3 a, double d) { }

	// RVA: 0x1D5F5EC Offset: 0x1D5F5EC VA: 0x1D5F5EC
	public static bool op_Equality(DoubleVector3 lhs, DoubleVector3 rhs) { }

	// RVA: 0x1D6A228 Offset: 0x1D6A228 VA: 0x1D6A228
	public static bool op_Inequality(DoubleVector3 lhs, DoubleVector3 rhs) { }

	// RVA: 0xF45854 Offset: 0xF45854 VA: 0xF45854 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4585C Offset: 0xF4585C VA: 0xF4585C
	public string ToString(string format) { }
}

// Namespace: ChartAndGraph

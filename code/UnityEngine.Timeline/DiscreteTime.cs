// namespace: UnityEngine.Timeline
// kind: struct
// source: dump.cs lines 350599-350738

internal struct DiscreteTime : IComparable // TypeDefIndex: 5975
{
	// Fields
	private const double k_Tick = 1E-12;
	public static readonly DiscreteTime kMaxTime; // 0x0
	private readonly long m_DiscreteTime; // 0x0

	// Properties
	public static double tickValue { get; }

	// Methods

	// RVA: 0x1E4C5B4 Offset: 0x1E4C5B4 VA: 0x1E4C5B4
	public static double get_tickValue() { }

	// RVA: 0xF47298 Offset: 0xF47298 VA: 0xF47298
	public void .ctor(DiscreteTime time) { }

	// RVA: 0xF472A0 Offset: 0xF472A0 VA: 0xF472A0
	private void .ctor(long time) { }

	// RVA: 0xF472A8 Offset: 0xF472A8 VA: 0xF472A8
	public void .ctor(double time) { }

	// RVA: 0xF472B0 Offset: 0xF472B0 VA: 0xF472B0
	public void .ctor(float time) { }

	// RVA: 0xF472B8 Offset: 0xF472B8 VA: 0xF472B8
	public void .ctor(int time) { }

	// RVA: 0xF472C0 Offset: 0xF472C0 VA: 0xF472C0
	public void .ctor(int frame, double fps) { }

	// RVA: 0xF472C8 Offset: 0xF472C8 VA: 0xF472C8
	public DiscreteTime OneTickBefore() { }

	// RVA: 0xF472D4 Offset: 0xF472D4 VA: 0xF472D4
	public DiscreteTime OneTickAfter() { }

	// RVA: 0xF472E0 Offset: 0xF472E0 VA: 0xF472E0
	public long GetTick() { }

	// RVA: 0x1E4C9C0 Offset: 0x1E4C9C0 VA: 0x1E4C9C0
	public static DiscreteTime FromTicks(long ticks) { }

	// RVA: 0xF472E8 Offset: 0xF472E8 VA: 0xF472E8 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0xF472F0 Offset: 0xF472F0 VA: 0xF472F0
	public bool Equals(DiscreteTime other) { }

	// RVA: 0xF47300 Offset: 0xF47300 VA: 0xF47300 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1E4C658 Offset: 0x1E4C658 VA: 0x1E4C658
	private static long DoubleToDiscreteTime(double time) { }

	// RVA: 0x1E4C78C Offset: 0x1E4C78C VA: 0x1E4C78C
	private static long FloatToDiscreteTime(float time) { }

	// RVA: 0x1E4C8C0 Offset: 0x1E4C8C0 VA: 0x1E4C8C0
	private static long IntToDiscreteTime(int time) { }

	// RVA: 0x1E4CAF0 Offset: 0x1E4CAF0 VA: 0x1E4CAF0
	private static double ToDouble(long time) { }

	// RVA: 0x1E4CB04 Offset: 0x1E4CB04 VA: 0x1E4CB04
	private static float ToFloat(long time) { }

	// RVA: 0x1E4A5A8 Offset: 0x1E4A5A8 VA: 0x1E4A5A8
	public static double op_Explicit(DiscreteTime b) { }

	// RVA: 0x1E4CB78 Offset: 0x1E4CB78 VA: 0x1E4CB78
	public static float op_Explicit(DiscreteTime b) { }

	// RVA: 0x1E4CBDC Offset: 0x1E4CBDC VA: 0x1E4CBDC
	public static long op_Explicit(DiscreteTime b) { }

	// RVA: 0x1E4A574 Offset: 0x1E4A574 VA: 0x1E4A574
	public static DiscreteTime op_Explicit(double time) { }

	// RVA: 0x1E4CBE0 Offset: 0x1E4CBE0 VA: 0x1E4CBE0
	public static DiscreteTime op_Explicit(float time) { }

	// RVA: 0x1E4CC08 Offset: 0x1E4CC08 VA: 0x1E4CC08
	public static DiscreteTime op_Implicit(int time) { }

	// RVA: 0x1E4CC34 Offset: 0x1E4CC34 VA: 0x1E4CC34
	public static DiscreteTime op_Explicit(long time) { }

	// RVA: 0x1E4CC38 Offset: 0x1E4CC38 VA: 0x1E4CC38
	public static bool op_Equality(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CC44 Offset: 0x1E4CC44 VA: 0x1E4CC44
	public static bool op_Inequality(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CCB8 Offset: 0x1E4CCB8 VA: 0x1E4CCB8
	public static bool op_GreaterThan(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CCC4 Offset: 0x1E4CCC4 VA: 0x1E4CCC4
	public static bool op_LessThan(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CCD0 Offset: 0x1E4CCD0 VA: 0x1E4CCD0
	public static bool op_LessThanOrEqual(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CCDC Offset: 0x1E4CCDC VA: 0x1E4CCDC
	public static bool op_GreaterThanOrEqual(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CCE8 Offset: 0x1E4CCE8 VA: 0x1E4CCE8
	public static DiscreteTime op_Addition(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CCF0 Offset: 0x1E4CCF0 VA: 0x1E4CCF0
	public static DiscreteTime op_Subtraction(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0xF47308 Offset: 0xF47308 VA: 0xF47308 Slot: 3
	public override string ToString() { }

	// RVA: 0xF47334 Offset: 0xF47334 VA: 0xF47334 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1E4CD50 Offset: 0x1E4CD50 VA: 0x1E4CD50
	public static DiscreteTime Min(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CDC8 Offset: 0x1E4CDC8 VA: 0x1E4CDC8
	public static DiscreteTime Max(DiscreteTime lhs, DiscreteTime rhs) { }

	// RVA: 0x1E4CE40 Offset: 0x1E4CE40 VA: 0x1E4CE40
	public static double SnapToNearestTick(double time) { }

	// RVA: 0x1E4CEC0 Offset: 0x1E4CEC0 VA: 0x1E4CEC0
	public static float SnapToNearestTick(float time) { }

	// RVA: 0x1E4CF30 Offset: 0x1E4CF30 VA: 0x1E4CF30
	public static long GetNearestTick(double time) { }

	// RVA: 0x1E4CF9C Offset: 0x1E4CF9C VA: 0x1E4CF9C
	private static void .cctor() { }
}

// Namespace: UnityEngine.Timeline

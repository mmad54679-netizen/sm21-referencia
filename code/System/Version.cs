// namespace: System
// kind: class
// source: dump.cs lines 54085-54182

public sealed class Version : ICloneable, IComparable, IComparable<Version>, IEquatable<Version> // TypeDefIndex: 334
{
	// Fields
	private int _Major; // 0x10
	private int _Minor; // 0x14
	private int _Build; // 0x18
	private int _Revision; // 0x1C
	private static readonly char[] SeparatorsArray; // 0x0
	private const int ZERO_CHAR_VALUE = 48;

	// Properties
	public int Major { get; }
	public int Minor { get; }
	public int Build { get; }
	public int Revision { get; }

	// Methods

	// RVA: 0x2856B14 Offset: 0x2856B14 VA: 0x2856B14
	public void .ctor(int major, int minor, int build, int revision) { }

	// RVA: 0x2856CA4 Offset: 0x2856CA4 VA: 0x2856CA4
	public void .ctor(int major, int minor, int build) { }

	// RVA: 0x2856DF4 Offset: 0x2856DF4 VA: 0x2856DF4
	public void .ctor(int major, int minor) { }

	// RVA: 0x2856EF8 Offset: 0x2856EF8 VA: 0x2856EF8
	public void .ctor(string version) { }

	// RVA: 0x28570B0 Offset: 0x28570B0 VA: 0x28570B0
	public void .ctor() { }

	// RVA: 0x28570E0 Offset: 0x28570E0 VA: 0x28570E0
	public int get_Major() { }

	// RVA: 0x28570E8 Offset: 0x28570E8 VA: 0x28570E8
	public int get_Minor() { }

	// RVA: 0x28570F0 Offset: 0x28570F0 VA: 0x28570F0
	public int get_Build() { }

	// RVA: 0x28570F8 Offset: 0x28570F8 VA: 0x28570F8
	public int get_Revision() { }

	// RVA: 0x2857100 Offset: 0x2857100 VA: 0x2857100 Slot: 4
	public object Clone() { }

	// RVA: 0x2857194 Offset: 0x2857194 VA: 0x2857194 Slot: 5
	public int CompareTo(object version) { }

	// RVA: 0x28572E0 Offset: 0x28572E0 VA: 0x28572E0 Slot: 6
	public int CompareTo(Version value) { }

	// RVA: 0x28573C0 Offset: 0x28573C0 VA: 0x28573C0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x285749C Offset: 0x285749C VA: 0x285749C Slot: 7
	public bool Equals(Version obj) { }

	// RVA: 0x2857568 Offset: 0x2857568 VA: 0x2857568 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2857584 Offset: 0x2857584 VA: 0x2857584 Slot: 3
	public override string ToString() { }

	// RVA: 0x28575AC Offset: 0x28575AC VA: 0x28575AC
	public string ToString(int fieldCount) { }

	// RVA: 0x2857968 Offset: 0x2857968 VA: 0x2857968
	private static void AppendPositiveNumber(int num, StringBuilder sb) { }

	// RVA: 0x2856FA8 Offset: 0x2856FA8 VA: 0x2856FA8
	public static Version Parse(string input) { }

	// RVA: 0x2857EB4 Offset: 0x2857EB4 VA: 0x2857EB4
	public static bool TryParse(string input, out Version result) { }

	// RVA: 0x2857A00 Offset: 0x2857A00 VA: 0x2857A00
	private static bool TryParseVersion(string version, ref Version.VersionResult result) { }

	// RVA: 0x2857FC8 Offset: 0x2857FC8 VA: 0x2857FC8
	private static bool TryParseComponent(string component, string componentName, ref Version.VersionResult result, out int parsedComponent) { }

	// RVA: 0x28572CC Offset: 0x28572CC VA: 0x28572CC
	public static bool op_Equality(Version v1, Version v2) { }

	// RVA: 0x2858114 Offset: 0x2858114 VA: 0x2858114
	public static bool op_Inequality(Version v1, Version v2) { }

	// RVA: 0x28581A8 Offset: 0x28581A8 VA: 0x28581A8
	public static bool op_LessThan(Version v1, Version v2) { }

	// RVA: 0x2858244 Offset: 0x2858244 VA: 0x2858244
	private static void .cctor() { }
}

// Namespace: 

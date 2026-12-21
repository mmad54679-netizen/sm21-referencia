// namespace: System
// kind: struct
// source: dump.cs lines 48861-48986

public struct Guid : IFormattable, IComparable, IComparable<Guid>, IEquatable<Guid> // TypeDefIndex: 241
{
	// Fields
	public static readonly Guid Empty; // 0x0
	private int _a; // 0x0
	private short _b; // 0x4
	private short _c; // 0x6
	private byte _d; // 0x8
	private byte _e; // 0x9
	private byte _f; // 0xA
	private byte _g; // 0xB
	private byte _h; // 0xC
	private byte _i; // 0xD
	private byte _j; // 0xE
	private byte _k; // 0xF
	private static object _rngAccess; // 0x10
	private static RandomNumberGenerator _rng; // 0x18
	private static RandomNumberGenerator _fastRng; // 0x20

	// Methods

	// RVA: 0xF47148 Offset: 0xF47148 VA: 0xF47148
	public void .ctor(byte[] b) { }

	// RVA: 0xF47150 Offset: 0xF47150 VA: 0xF47150
	public void .ctor(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k) { }

	// RVA: 0xF47190 Offset: 0xF47190 VA: 0xF47190
	public void .ctor(string g) { }

	// RVA: 0x1E19D40 Offset: 0x1E19D40 VA: 0x1E19D40
	public static Guid Parse(string input) { }

	// RVA: 0x1E19E48 Offset: 0x1E19E48 VA: 0x1E19E48
	public static bool TryParseExact(string input, string format, out Guid result) { }

	// RVA: 0x1E19924 Offset: 0x1E19924 VA: 0x1E19924
	private static bool TryParseGuid(string g, Guid.GuidStyles flags, ref Guid.GuidResult result) { }

	// RVA: 0x1E1A3BC Offset: 0x1E1A3BC VA: 0x1E1A3BC
	private static bool TryParseGuidWithHexPrefix(string guidString, ref Guid.GuidResult result) { }

	// RVA: 0x1E1A940 Offset: 0x1E1A940 VA: 0x1E1A940
	private static bool TryParseGuidWithNoStyle(string guidString, ref Guid.GuidResult result) { }

	// RVA: 0x1E1A048 Offset: 0x1E1A048 VA: 0x1E1A048
	private static bool TryParseGuidWithDashes(string guidString, ref Guid.GuidResult result) { }

	// RVA: 0x1E1AFDC Offset: 0x1E1AFDC VA: 0x1E1AFDC
	private static bool StringToShort(string str, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x1E1B1AC Offset: 0x1E1B1AC VA: 0x1E1B1AC
	private static bool StringToShort(string str, int* parsePos, int requiredLength, int flags, out short result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x1E1AF44 Offset: 0x1E1AF44 VA: 0x1E1AF44
	private static bool StringToInt(string str, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x1E1B108 Offset: 0x1E1B108 VA: 0x1E1B108
	private static bool StringToInt(string str, ref int parsePos, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x1E1B268 Offset: 0x1E1B268 VA: 0x1E1B268
	private static bool StringToInt(string str, int* parsePos, int requiredLength, int flags, out int result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x1E1B074 Offset: 0x1E1B074 VA: 0x1E1B074
	private static bool StringToLong(string str, ref int parsePos, int flags, out long result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x1E1B488 Offset: 0x1E1B488 VA: 0x1E1B488
	private static bool StringToLong(string str, int* parsePos, int flags, out long result, ref Guid.GuidResult parseResult) { }

	// RVA: 0x1E1AD10 Offset: 0x1E1AD10 VA: 0x1E1AD10
	private static string EatAllWhitespace(string str) { }

	// RVA: 0x1E1AE28 Offset: 0x1E1AE28 VA: 0x1E1AE28
	private static bool IsHexPrefix(string str, int i) { }

	// RVA: 0xF47198 Offset: 0xF47198 VA: 0xF47198
	public byte[] ToByteArray() { }

	// RVA: 0xF471A0 Offset: 0xF471A0 VA: 0xF471A0 Slot: 3
	public override string ToString() { }

	// RVA: 0xF471A8 Offset: 0xF471A8 VA: 0xF471A8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF471D0 Offset: 0xF471D0 VA: 0xF471D0 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0xF471D8 Offset: 0xF471D8 VA: 0xF471D8 Slot: 7
	public bool Equals(Guid g) { }

	// RVA: 0xF471E0 Offset: 0xF471E0 VA: 0xF471E0
	private int GetResult(uint me, uint them) { }

	// RVA: 0xF471F0 Offset: 0xF471F0 VA: 0xF471F0 Slot: 5
	public int CompareTo(object value) { }

	// RVA: 0xF471F8 Offset: 0xF471F8 VA: 0xF471F8 Slot: 6
	public int CompareTo(Guid value) { }

	// RVA: 0x1E1C1F4 Offset: 0x1E1C1F4 VA: 0x1E1C1F4
	public static bool op_Equality(Guid a, Guid b) { }

	// RVA: 0xF47200 Offset: 0xF47200 VA: 0xF47200
	public string ToString(string format) { }

	// RVA: 0x1E1C2A4 Offset: 0x1E1C2A4 VA: 0x1E1C2A4
	private static char HexToChar(int a) { }

	// RVA: 0x1E1C2C0 Offset: 0x1E1C2C0 VA: 0x1E1C2C0
	private static int HexsToChars(char* guidChars, int offset, int a, int b) { }

	// RVA: 0x1E1C350 Offset: 0x1E1C350 VA: 0x1E1C350
	private static int HexsToChars(char* guidChars, int offset, int a, int b, bool hex) { }

	// RVA: 0xF47208 Offset: 0xF47208 VA: 0xF47208 Slot: 4
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x1E1C4B4 Offset: 0x1E1C4B4 VA: 0x1E1C4B4
	public static Guid NewGuid() { }

	// RVA: 0x1E1C674 Offset: 0x1E1C674 VA: 0x1E1C674
	private static void .cctor() { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xD8DD04 Offset: 0xD8DD04 VA: 0xD8DD04

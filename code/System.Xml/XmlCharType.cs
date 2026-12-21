// namespace: System.Xml
// kind: struct
// source: dump.cs lines 188476-188574

internal struct XmlCharType // TypeDefIndex: 1985
{
	// Fields
	private static object s_Lock; // 0x0
	private static byte[] s_CharProperties; // 0x8
	internal byte[] charProperties; // 0x0

	// Properties
	private static object StaticLock { get; }
	public static XmlCharType Instance { get; }

	// Methods

	// RVA: 0x1ABB7F8 Offset: 0x1ABB7F8 VA: 0x1ABB7F8
	private static object get_StaticLock() { }

	// RVA: 0x1ABB888 Offset: 0x1ABB888 VA: 0x1ABB888
	private static void InitInstance() { }

	// RVA: 0x1ABBA0C Offset: 0x1ABBA0C VA: 0x1ABBA0C
	private static void SetProperties(string ranges, byte value) { }

	// RVA: 0xF3CBA0 Offset: 0xF3CBA0 VA: 0xF3CBA0
	private void .ctor(byte[] charProperties) { }

	// RVA: 0x1AB0C04 Offset: 0x1AB0C04 VA: 0x1AB0C04
	public static XmlCharType get_Instance() { }

	// RVA: 0xF3CBA8 Offset: 0xF3CBA8 VA: 0xF3CBA8
	public bool IsWhiteSpace(char ch) { }

	// RVA: 0xF3CBB0 Offset: 0xF3CBB0 VA: 0xF3CBB0
	public bool IsNCNameSingleChar(char ch) { }

	// RVA: 0xF3CBB8 Offset: 0xF3CBB8 VA: 0xF3CBB8
	public bool IsStartNCNameSingleChar(char ch) { }

	// RVA: 0xF3CBC0 Offset: 0xF3CBC0 VA: 0xF3CBC0
	public bool IsNameSingleChar(char ch) { }

	// RVA: 0xF3CBF4 Offset: 0xF3CBF4 VA: 0xF3CBF4
	public bool IsCharData(char ch) { }

	// RVA: 0xF3CBFC Offset: 0xF3CBFC VA: 0xF3CBFC
	public bool IsPubidChar(char ch) { }

	// RVA: 0xF3CC00 Offset: 0xF3CC00 VA: 0xF3CC00
	internal bool IsTextChar(char ch) { }

	// RVA: 0xF3CC08 Offset: 0xF3CC08 VA: 0xF3CC08
	public bool IsLetter(char ch) { }

	// RVA: 0xF3CC10 Offset: 0xF3CC10 VA: 0xF3CC10
	public bool IsNCNameCharXml4e(char ch) { }

	// RVA: 0xF3CC18 Offset: 0xF3CC18 VA: 0xF3CC18
	public bool IsStartNCNameCharXml4e(char ch) { }

	// RVA: 0xF3CC4C Offset: 0xF3CC4C VA: 0xF3CC4C
	public bool IsNameCharXml4e(char ch) { }

	// RVA: 0x1ABBD90 Offset: 0x1ABBD90 VA: 0x1ABBD90
	public static bool IsDigit(char ch) { }

	// RVA: 0x1ABBDB8 Offset: 0x1ABBDB8 VA: 0x1ABBDB8
	internal static bool IsHighSurrogate(int ch) { }

	// RVA: 0x1ABBDC8 Offset: 0x1ABBDC8 VA: 0x1ABBDC8
	internal static bool IsLowSurrogate(int ch) { }

	// RVA: 0x1AAF424 Offset: 0x1AAF424 VA: 0x1AAF424
	internal static bool IsSurrogate(int ch) { }

	// RVA: 0x1ABBDD8 Offset: 0x1ABBDD8 VA: 0x1ABBDD8
	internal static int CombineSurrogateChar(int lowChar, int highChar) { }

	// RVA: 0x1ABBDF0 Offset: 0x1ABBDF0 VA: 0x1ABBDF0
	internal static void SplitSurrogateChar(int combinedChar, out char lowChar, out char highChar) { }

	// RVA: 0xF3CC80 Offset: 0xF3CC80 VA: 0xF3CC80
	internal bool IsOnlyWhitespace(string str) { }

	// RVA: 0xF3CCA0 Offset: 0xF3CCA0 VA: 0xF3CCA0
	internal int IsOnlyWhitespaceWithPos(string str) { }

	// RVA: 0xF3CCA8 Offset: 0xF3CCA8 VA: 0xF3CCA8
	internal int IsOnlyCharData(string str) { }

	// RVA: 0x1ABBFA8 Offset: 0x1ABBFA8 VA: 0x1ABBFA8
	internal static bool IsOnlyDigits(string str, int startPos, int len) { }

	// RVA: 0xF3CCB0 Offset: 0xF3CCB0 VA: 0xF3CCB0
	internal int IsPublicId(string str) { }

	// RVA: 0x1ABBDA4 Offset: 0x1ABBDA4 VA: 0x1ABBDA4
	private static bool InRange(int value, int start, int end) { }
}

// Namespace: System.Xml

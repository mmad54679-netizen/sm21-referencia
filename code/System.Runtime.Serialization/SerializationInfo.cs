// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 88028-88175

public sealed class SerializationInfo // TypeDefIndex: 1099
{
	// Fields
	private const int defaultSize = 4;
	private const string s_mscorlibAssemblySimpleName = "mscorlib";
	private const string s_mscorlibFileName = "mscorlib.dll";
	internal string[] m_members; // 0x10
	internal object[] m_data; // 0x18
	internal Type[] m_types; // 0x20
	private Dictionary<string, int> m_nameToIndex; // 0x28
	internal int m_currMember; // 0x30
	internal IFormatterConverter m_converter; // 0x38
	private string m_fullTypeName; // 0x40
	private string m_assemName; // 0x48
	private Type objectType; // 0x50
	private bool isFullTypeNameSetExplicit; // 0x58
	private bool isAssemblyNameSetExplicit; // 0x59
	private bool requireSameTokenInPartialTrust; // 0x5A

	// Properties
	public string FullTypeName { get; }
	public string AssemblyName { get; }
	public int MemberCount { get; }
	public Type ObjectType { get; }
	public bool IsFullTypeNameSetExplicit { get; }
	public bool IsAssemblyNameSetExplicit { get; }

	// Methods

	[CLSCompliantAttribute] // RVA: 0xD9A9F4 Offset: 0xD9A9F4 VA: 0xD9A9F4
	// RVA: 0x1EBF8D4 Offset: 0x1EBF8D4 VA: 0x1EBF8D4
	public void .ctor(Type type, IFormatterConverter converter) { }

	[CLSCompliantAttribute] // RVA: 0xD9AA08 Offset: 0xD9AA08 VA: 0xD9AA08
	// RVA: 0x1EBF8DC Offset: 0x1EBF8DC VA: 0x1EBF8DC
	public void .ctor(Type type, IFormatterConverter converter, bool requireSameTokenInPartialTrust) { }

	// RVA: 0x1EBFA78 Offset: 0x1EBFA78 VA: 0x1EBFA78
	public string get_FullTypeName() { }

	// RVA: 0x1EBFA80 Offset: 0x1EBFA80 VA: 0x1EBFA80
	public string get_AssemblyName() { }

	// RVA: 0x1EBE274 Offset: 0x1EBE274 VA: 0x1EBE274
	public void SetType(Type type) { }

	// RVA: 0x1EBFA8C Offset: 0x1EBFA8C VA: 0x1EBFA8C
	private static bool Compare(byte[] a, byte[] b) { }

	// RVA: 0x1EBFA88 Offset: 0x1EBFA88 VA: 0x1EBFA88
	internal static void DemandForUnsafeAssemblyNameAssignments(string originalAssemblyName, string newAssemblyName) { }

	// RVA: 0x1EBFB18 Offset: 0x1EBFB18 VA: 0x1EBFB18
	internal static bool IsAssemblyNameAssignmentSafe(string originalAssemblyName, string newAssemblyName) { }

	// RVA: 0x1EBFC3C Offset: 0x1EBFC3C VA: 0x1EBFC3C
	public int get_MemberCount() { }

	// RVA: 0x1EBFC44 Offset: 0x1EBFC44 VA: 0x1EBFC44
	public Type get_ObjectType() { }

	// RVA: 0x1EBFC4C Offset: 0x1EBFC4C VA: 0x1EBFC4C
	public bool get_IsFullTypeNameSetExplicit() { }

	// RVA: 0x1EBFC54 Offset: 0x1EBFC54 VA: 0x1EBFC54
	public bool get_IsAssemblyNameSetExplicit() { }

	// RVA: 0x1EBFC5C Offset: 0x1EBFC5C VA: 0x1EBFC5C
	public SerializationInfoEnumerator GetEnumerator() { }

	// RVA: 0x1EBFD54 Offset: 0x1EBFD54 VA: 0x1EBFD54
	private void ExpandArrays() { }

	// RVA: 0x1EBE1A8 Offset: 0x1EBE1A8 VA: 0x1EBE1A8
	public void AddValue(string name, object value, Type type) { }

	// RVA: 0x1EC0028 Offset: 0x1EC0028 VA: 0x1EC0028
	public void AddValue(string name, object value) { }

	// RVA: 0x1EC00E4 Offset: 0x1EC00E4 VA: 0x1EC00E4
	public void AddValue(string name, bool value) { }

	// RVA: 0x1EC01A8 Offset: 0x1EC01A8 VA: 0x1EC01A8
	public void AddValue(string name, char value) { }

	// RVA: 0x1EC026C Offset: 0x1EC026C VA: 0x1EC026C
	public void AddValue(string name, byte value) { }

	// RVA: 0x1EC0330 Offset: 0x1EC0330 VA: 0x1EC0330
	public void AddValue(string name, short value) { }

	// RVA: 0x1EC03F4 Offset: 0x1EC03F4 VA: 0x1EC03F4
	public void AddValue(string name, int value) { }

	// RVA: 0x1EC04B8 Offset: 0x1EC04B8 VA: 0x1EC04B8
	public void AddValue(string name, long value) { }

	[CLSCompliantAttribute] // RVA: 0xD9AA1C Offset: 0xD9AA1C VA: 0xD9AA1C
	// RVA: 0x1EC057C Offset: 0x1EC057C VA: 0x1EC057C
	public void AddValue(string name, ulong value) { }

	// RVA: 0x1EC0640 Offset: 0x1EC0640 VA: 0x1EC0640
	public void AddValue(string name, float value) { }

	// RVA: 0x1EC0704 Offset: 0x1EC0704 VA: 0x1EC0704
	public void AddValue(string name, DateTime value) { }

	// RVA: 0x1EBFE50 Offset: 0x1EBFE50 VA: 0x1EBFE50
	internal void AddValueInternal(string name, object value, Type type) { }

	// RVA: 0x1EBB73C Offset: 0x1EBB73C VA: 0x1EBB73C
	internal void UpdateValue(string name, object value, Type type) { }

	// RVA: 0x1EC07C8 Offset: 0x1EC07C8 VA: 0x1EC07C8
	private int FindElement(string name) { }

	// RVA: 0x1EC0888 Offset: 0x1EC0888 VA: 0x1EC0888
	private object GetElement(string name, out Type foundType) { }

	[ComVisibleAttribute] // RVA: 0xD9AA30 Offset: 0xD9AA30 VA: 0xD9AA30
	// RVA: 0x1EC09C4 Offset: 0x1EC09C4 VA: 0x1EC09C4
	private object GetElementNoThrow(string name, out Type foundType) { }

	// RVA: 0x1EBDE3C Offset: 0x1EBDE3C VA: 0x1EBDE3C
	public object GetValue(string name, Type type) { }

	[ComVisibleAttribute] // RVA: 0xD9AA44 Offset: 0xD9AA44 VA: 0xD9AA44
	// RVA: 0x1EBDD10 Offset: 0x1EBDD10 VA: 0x1EBDD10
	internal object GetValueNoThrow(string name, Type type) { }

	// RVA: 0x1EC0A4C Offset: 0x1EC0A4C VA: 0x1EC0A4C
	public bool GetBoolean(string name) { }

	// RVA: 0x1EC0BC0 Offset: 0x1EC0BC0 VA: 0x1EC0BC0
	public int GetInt32(string name) { }

	// RVA: 0x1EC0D28 Offset: 0x1EC0D28 VA: 0x1EC0D28
	public long GetInt64(string name) { }

	// RVA: 0x1EC0E90 Offset: 0x1EC0E90 VA: 0x1EC0E90
	public float GetSingle(string name) { }

	// RVA: 0x1EC0FF8 Offset: 0x1EC0FF8 VA: 0x1EC0FF8
	public string GetString(string name) { }
}

// Namespace: System.Runtime.Serialization
[ComVisibleAttribute] // RVA: 0xD91AA8 Offset: 0xD91AA8 VA: 0xD91AA8

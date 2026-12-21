// namespace: System.Runtime.InteropServices
// kind: class
// source: dump.cs lines 97102-97138

public sealed class DllImportAttribute : Attribute // TypeDefIndex: 1379
{
	// Fields
	internal string _val; // 0x10
	public string EntryPoint; // 0x18
	public CharSet CharSet; // 0x20
	public bool SetLastError; // 0x24
	public bool ExactSpelling; // 0x25
	public bool PreserveSig; // 0x26
	public CallingConvention CallingConvention; // 0x28
	public bool BestFitMapping; // 0x2C
	public bool ThrowOnUnmappableChar; // 0x2D

	// Properties
	public string Value { get; }

	// Methods

	// RVA: 0x19F4704 Offset: 0x19F4704 VA: 0x19F4704
	internal static Attribute GetCustomAttribute(RuntimeMethodInfo method) { }

	// RVA: 0x19F499C Offset: 0x19F499C VA: 0x19F499C
	internal static bool IsDefined(RuntimeMethodInfo method) { }

	// RVA: 0x19F4900 Offset: 0x19F4900 VA: 0x19F4900
	internal void .ctor(string dllName, string entryPoint, CharSet charSet, bool exactSpelling, bool setLastError, bool preserveSig, CallingConvention callingConvention, bool bestFitMapping, bool throwOnUnmappableChar) { }

	// RVA: 0x19F49C8 Offset: 0x19F49C8 VA: 0x19F49C8
	public void .ctor(string dllName) { }

	// RVA: 0x19F49F4 Offset: 0x19F49F4 VA: 0x19F49F4
	public string get_Value() { }
}

// Namespace: System.Runtime.InteropServices
[AttributeUsageAttribute] // RVA: 0xD92D84 Offset: 0xD92D84 VA: 0xD92D84
[ComVisibleAttribute] // RVA: 0xD92D84 Offset: 0xD92D84 VA: 0xD92D84

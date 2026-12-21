// namespace: System.Runtime.InteropServices
// kind: class
// source: dump.cs lines 97670-97698

public sealed class MarshalAsAttribute : Attribute // TypeDefIndex: 1394
{
	// Fields
	public string MarshalCookie; // 0x10
	[ComVisibleAttribute] // RVA: 0xD97048 Offset: 0xD97048 VA: 0xD97048
	public string MarshalType; // 0x18
	[ComVisibleAttribute] // RVA: 0xD9705C Offset: 0xD9705C VA: 0xD9705C
	public Type MarshalTypeRef; // 0x20
	public Type SafeArrayUserDefinedSubType; // 0x28
	private UnmanagedType utype; // 0x30
	public UnmanagedType ArraySubType; // 0x34
	public VarEnum SafeArraySubType; // 0x38
	public int SizeConst; // 0x3C
	public int IidParameterIndex; // 0x40
	public short SizeParamIndex; // 0x44

	// Properties
	public UnmanagedType Value { get; }

	// Methods

	// RVA: 0x19F5BDC Offset: 0x19F5BDC VA: 0x19F5BDC
	public UnmanagedType get_Value() { }

	// RVA: 0x19F5BE4 Offset: 0x19F5BE4 VA: 0x19F5BE4
	internal MarshalAsAttribute Copy() { }
}

// Namespace: System.Runtime.InteropServices

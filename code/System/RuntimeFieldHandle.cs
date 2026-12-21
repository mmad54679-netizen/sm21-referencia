// namespace: System
// kind: struct
// source: dump.cs lines 57186-57227

public struct RuntimeFieldHandle : ISerializable // TypeDefIndex: 389
{
	// Fields
	private IntPtr value; // 0x0

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0xF49510 Offset: 0xF49510 VA: 0xF49510
	internal void .ctor(IntPtr v) { }

	// RVA: 0xF49518 Offset: 0xF49518 VA: 0xF49518
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF49520 Offset: 0xF49520 VA: 0xF49520
	public IntPtr get_Value() { }

	// RVA: 0xF49528 Offset: 0xF49528 VA: 0xF49528 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContractAttribute] // RVA: 0xD98978 Offset: 0xD98978 VA: 0xD98978
	// RVA: 0xF49530 Offset: 0xF49530 VA: 0xF49530 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF49538 Offset: 0xF49538 VA: 0xF49538 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1EC2074 Offset: 0x1EC2074 VA: 0x1EC2074
	private static void SetValueInternal(FieldInfo fi, object obj, object value) { }

	// RVA: 0x1EC2078 Offset: 0x1EC2078 VA: 0x1EC2078
	internal static void SetValue(RtFieldInfo field, object obj, object value, RuntimeType fieldType, FieldAttributes fieldAttr, RuntimeType declaringType, ref bool domainInitialized) { }

	// RVA: 0x1EC207C Offset: 0x1EC207C VA: 0x1EC207C
	internal static void SetValueDirect(RtFieldInfo field, RuntimeType fieldType, void* pTypedRef, object value, RuntimeType contextType) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E8B4 Offset: 0xD8E8B4 VA: 0xD8E8B4
[Serializable]

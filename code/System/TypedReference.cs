// namespace: System
// kind: struct
// source: dump.cs lines 53537-53572

public struct TypedReference // TypeDefIndex: 323
{
	// Fields
	private RuntimeTypeHandle type; // 0x0
	private IntPtr Value; // 0x8
	private IntPtr Type; // 0x10

	// Properties
	internal bool IsNull { get; }

	// Methods

	[CLSCompliantAttribute] // RVA: 0xD985F8 Offset: 0xD985F8 VA: 0xD985F8
	// RVA: 0x2852248 Offset: 0x2852248 VA: 0x2852248
	public static TypedReference MakeTypedReference(object target, FieldInfo[] flds) { }

	// RVA: 0x2852628 Offset: 0x2852628 VA: 0x2852628
	private static TypedReference MakeTypedReferenceInternal(object target, FieldInfo[] fields) { }

	// RVA: 0xF5F530 Offset: 0xF5F530 VA: 0xF5F530 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5F538 Offset: 0xF5F538 VA: 0xF5F538 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0xF5F544 Offset: 0xF5F544 VA: 0xF5F544
	internal bool get_IsNull() { }

	[CLSCompliantAttribute] // RVA: 0xD9860C Offset: 0xD9860C VA: 0xD9860C
	// RVA: 0x28527A0 Offset: 0x28527A0 VA: 0x28527A0
	public static void SetTypedReference(TypedReference target, object value) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E544 Offset: 0xD8E544 VA: 0xD8E544
[Serializable]

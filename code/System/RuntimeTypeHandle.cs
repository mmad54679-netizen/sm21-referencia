// namespace: System
// kind: struct
// source: dump.cs lines 57267-57389

public struct RuntimeTypeHandle : ISerializable // TypeDefIndex: 391
{
	// Fields
	private IntPtr value; // 0x0

	// Properties
	public IntPtr Value { get; }

	// Methods

	// RVA: 0xF49580 Offset: 0xF49580 VA: 0xF49580
	internal void .ctor(IntPtr val) { }

	// RVA: 0xF49588 Offset: 0xF49588 VA: 0xF49588
	internal void .ctor(RuntimeType type) { }

	// RVA: 0xF495A4 Offset: 0xF495A4 VA: 0xF495A4
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF495AC Offset: 0xF495AC VA: 0xF495AC
	public IntPtr get_Value() { }

	// RVA: 0xF495B4 Offset: 0xF495B4 VA: 0xF495B4 Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContractAttribute] // RVA: 0xD989A8 Offset: 0xD989A8 VA: 0xD989A8
	// RVA: 0xF495BC Offset: 0xF495BC VA: 0xF495BC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF495C4 Offset: 0xF495C4 VA: 0xF495C4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1EC6C20 Offset: 0x1EC6C20 VA: 0x1EC6C20
	internal static TypeAttributes GetAttributes(RuntimeType type) { }

	// RVA: 0x1ECC798 Offset: 0x1ECC798 VA: 0x1ECC798
	private static int GetMetadataToken(RuntimeType type) { }

	// RVA: 0x1EC9A54 Offset: 0x1EC9A54 VA: 0x1EC9A54
	internal static int GetToken(RuntimeType type) { }

	// RVA: 0x1ECC79C Offset: 0x1ECC79C VA: 0x1ECC79C
	private static Type GetGenericTypeDefinition_impl(RuntimeType type) { }

	// RVA: 0x1EC8270 Offset: 0x1EC8270 VA: 0x1EC8270
	internal static Type GetGenericTypeDefinition(RuntimeType type) { }

	// RVA: 0x1EC6E94 Offset: 0x1EC6E94 VA: 0x1EC6E94
	internal static bool HasElementType(RuntimeType type) { }

	// RVA: 0x1EC8278 Offset: 0x1EC8278 VA: 0x1EC8278
	internal static bool HasInstantiation(RuntimeType type) { }

	// RVA: 0x1EC7020 Offset: 0x1EC7020 VA: 0x1EC7020
	internal static bool IsArray(RuntimeType type) { }

	// RVA: 0x1EC6CBC Offset: 0x1EC6CBC VA: 0x1EC6CBC
	internal static bool IsByRef(RuntimeType type) { }

	// RVA: 0x1ECC7A0 Offset: 0x1ECC7A0 VA: 0x1ECC7A0
	internal static bool IsComObject(RuntimeType type) { }

	// RVA: 0x1EC68C8 Offset: 0x1EC68C8 VA: 0x1EC68C8
	internal static bool IsInstanceOfType(RuntimeType type, object o) { }

	// RVA: 0x1EC6CCC Offset: 0x1EC6CCC VA: 0x1EC6CCC
	internal static bool IsPointer(RuntimeType type) { }

	// RVA: 0x1EC6CC4 Offset: 0x1EC6CC4 VA: 0x1EC6CC4
	internal static bool IsPrimitive(RuntimeType type) { }

	// RVA: 0x1ECC7A4 Offset: 0x1ECC7A4 VA: 0x1ECC7A4
	internal static bool HasReferences(RuntimeType type) { }

	// RVA: 0x1EC6CD4 Offset: 0x1EC6CD4 VA: 0x1EC6CD4
	internal static bool IsComObject(RuntimeType type, bool isGenericCOM) { }

	// RVA: 0x1EC6C28 Offset: 0x1EC6C28 VA: 0x1EC6C28
	internal static bool IsContextful(RuntimeType type) { }

	// RVA: 0x1EC6C04 Offset: 0x1EC6C04 VA: 0x1EC6C04
	internal static bool IsEquivalentTo(RuntimeType rtType1, RuntimeType rtType2) { }

	// RVA: 0x1EC6FCC Offset: 0x1EC6FCC VA: 0x1EC6FCC
	internal static bool IsSzArray(RuntimeType type) { }

	// RVA: 0x1ECC7A8 Offset: 0x1ECC7A8 VA: 0x1ECC7A8
	internal static bool IsInterface(RuntimeType type) { }

	// RVA: 0x1EC70D0 Offset: 0x1EC70D0 VA: 0x1EC70D0
	internal static int GetArrayRank(RuntimeType type) { }

	// RVA: 0x1EC688C Offset: 0x1EC688C VA: 0x1EC688C
	internal static RuntimeAssembly GetAssembly(RuntimeType type) { }

	// RVA: 0x1EC70D8 Offset: 0x1EC70D8 VA: 0x1EC70D8
	internal static RuntimeType GetElementType(RuntimeType type) { }

	// RVA: 0x1EC6880 Offset: 0x1EC6880 VA: 0x1EC6880
	internal static RuntimeModule GetModule(RuntimeType type) { }

	// RVA: 0x1EC6C10 Offset: 0x1EC6C10 VA: 0x1EC6C10
	internal static bool IsGenericVariable(RuntimeType type) { }

	// RVA: 0x1EC6C14 Offset: 0x1EC6C14 VA: 0x1EC6C14
	internal static RuntimeType GetBaseType(RuntimeType type) { }

	// RVA: 0x1EC6B48 Offset: 0x1EC6B48 VA: 0x1EC6B48
	internal static bool CanCastTo(RuntimeType type, RuntimeType target) { }

	// RVA: 0x1ECC7CC Offset: 0x1ECC7CC VA: 0x1ECC7CC
	private static bool type_is_assignable_from(Type a, Type b) { }

	// RVA: 0x1EC810C Offset: 0x1EC810C VA: 0x1EC810C
	internal static bool IsGenericTypeDefinition(RuntimeType type) { }

	// RVA: 0x1ECBD30 Offset: 0x1ECBD30 VA: 0x1ECBD30
	internal static IntPtr GetGenericParameterInfo(RuntimeType type) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E8DC Offset: 0xD8E8DC VA: 0xD8E8DC
[Serializable]

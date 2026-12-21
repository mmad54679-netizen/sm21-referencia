// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62815-62870

public abstract class MethodInfo : MethodBase, _MethodInfo // TypeDefIndex: 539
{
	// Properties
	public override MemberTypes MemberType { get; }
	public virtual Type ReturnType { get; }

	// Methods

	// RVA: 0x23DD918 Offset: 0x23DD918 VA: 0x23DD918
	protected void .ctor() { }

	// RVA: 0x23DA2F8 Offset: 0x23DA2F8 VA: 0x23DA2F8
	public static bool op_Equality(MethodInfo left, MethodInfo right) { }

	// RVA: 0x23DD148 Offset: 0x23DD148 VA: 0x23DD148
	public static bool op_Inequality(MethodInfo left, MethodInfo right) { }

	// RVA: 0x23DD920 Offset: 0x23DD920 VA: 0x23DD920 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23DD928 Offset: 0x23DD928 VA: 0x23DD928 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x23DD930 Offset: 0x23DD930 VA: 0x23DD930 Slot: 7
	public override MemberTypes get_MemberType() { }

	// RVA: 0x23DD938 Offset: 0x23DD938 VA: 0x23DD938 Slot: 44
	public virtual Type get_ReturnType() { }

	// RVA: -1 Offset: -1 Slot: 45
	public abstract MethodInfo GetBaseDefinition();

	[ComVisibleAttribute] // RVA: 0xD993CC Offset: 0xD993CC VA: 0xD993CC
	// RVA: 0x23DD998 Offset: 0x23DD998 VA: 0x23DD998 Slot: 24
	public override Type[] GetGenericArguments() { }

	[ComVisibleAttribute] // RVA: 0xD993E0 Offset: 0xD993E0 VA: 0xD993E0
	// RVA: 0x23DDA18 Offset: 0x23DDA18 VA: 0x23DDA18 Slot: 46
	public virtual MethodInfo GetGenericMethodDefinition() { }

	// RVA: 0x23DDA98 Offset: 0x23DDA98 VA: 0x23DDA98 Slot: 47
	public virtual MethodInfo MakeGenericMethod(Type[] typeArguments) { }

	// RVA: 0x23DDB18 Offset: 0x23DDB18 VA: 0x23DDB18 Slot: 48
	public virtual Delegate CreateDelegate(Type delegateType) { }

	// RVA: 0x23DDB98 Offset: 0x23DDB98 VA: 0x23DDB98 Slot: 49
	public virtual Delegate CreateDelegate(Type delegateType, object target) { }

	// RVA: 0x23DDC18 Offset: 0x23DDC18 VA: 0x23DDC18 Slot: 50
	internal virtual MethodInfo GetBaseMethod() { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8F494 Offset: 0xD8F494 VA: 0xD8F494
[Serializable]

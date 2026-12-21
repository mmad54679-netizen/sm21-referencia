// namespace: System
// kind: class
// source: dump.cs lines 44245-44346

public abstract class Attribute // TypeDefIndex: 174
{
	// Properties
	public virtual object TypeId { get; }

	// Methods

	// RVA: 0x1FF8ABC Offset: 0x1FF8ABC VA: 0x1FF8ABC
	private static Attribute[] InternalGetCustomAttributes(PropertyInfo element, Type type, bool inherit) { }

	// RVA: 0x1FF8B6C Offset: 0x1FF8B6C VA: 0x1FF8B6C
	private static Attribute[] InternalGetCustomAttributes(EventInfo element, Type type, bool inherit) { }

	// RVA: 0x1FF8C1C Offset: 0x1FF8C1C VA: 0x1FF8C1C
	private static Attribute[] InternalParamGetCustomAttributes(ParameterInfo parameter, Type attributeType, bool inherit) { }

	// RVA: 0x1FF9000 Offset: 0x1FF9000 VA: 0x1FF9000
	private static bool InternalIsDefined(PropertyInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x1FF9080 Offset: 0x1FF9080 VA: 0x1FF9080
	private static bool InternalIsDefined(EventInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x1FF9100 Offset: 0x1FF9100 VA: 0x1FF9100
	public static Attribute[] GetCustomAttributes(MemberInfo element, Type type, bool inherit) { }

	// RVA: 0x1FF93C8 Offset: 0x1FF93C8 VA: 0x1FF93C8
	public static Attribute[] GetCustomAttributes(MemberInfo element, bool inherit) { }

	// RVA: 0x1FF95F4 Offset: 0x1FF95F4 VA: 0x1FF95F4
	public static bool IsDefined(MemberInfo element, Type attributeType) { }

	// RVA: 0x1FF95FC Offset: 0x1FF95FC VA: 0x1FF95FC
	public static bool IsDefined(MemberInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x1FF98B8 Offset: 0x1FF98B8 VA: 0x1FF98B8
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType) { }

	// RVA: 0x1FF98C0 Offset: 0x1FF98C0 VA: 0x1FF98C0
	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x1FF9990 Offset: 0x1FF9990 VA: 0x1FF9990
	public static Attribute[] GetCustomAttributes(ParameterInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x1FF9C2C Offset: 0x1FF9C2C VA: 0x1FF9C2C
	public static Attribute[] GetCustomAttributes(ParameterInfo element, bool inherit) { }

	// RVA: 0x1FF9DD8 Offset: 0x1FF9DD8 VA: 0x1FF9DD8
	public static Attribute GetCustomAttribute(ParameterInfo element, Type attributeType) { }

	// RVA: 0x1FF9DE0 Offset: 0x1FF9DE0 VA: 0x1FF9DE0
	public static Attribute GetCustomAttribute(ParameterInfo element, Type attributeType, bool inherit) { }

	// RVA: 0x1FF9EB0 Offset: 0x1FF9EB0 VA: 0x1FF9EB0
	public static Attribute[] GetCustomAttributes(Module element, bool inherit) { }

	// RVA: 0x1FF9FF0 Offset: 0x1FF9FF0 VA: 0x1FF9FF0
	public static Attribute[] GetCustomAttributes(Module element, Type attributeType, bool inherit) { }

	// RVA: 0x1FFA22C Offset: 0x1FFA22C VA: 0x1FFA22C
	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType) { }

	// RVA: 0x1FFA234 Offset: 0x1FFA234 VA: 0x1FFA234
	public static Attribute[] GetCustomAttributes(Assembly element, Type attributeType, bool inherit) { }

	// RVA: 0x1FFA450 Offset: 0x1FFA450 VA: 0x1FFA450
	public static Attribute[] GetCustomAttributes(Assembly element) { }

	// RVA: 0x1FFA458 Offset: 0x1FFA458 VA: 0x1FFA458
	public static Attribute[] GetCustomAttributes(Assembly element, bool inherit) { }

	// RVA: 0x1FFA578 Offset: 0x1FFA578 VA: 0x1FFA578
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType) { }

	// RVA: 0x1FFA580 Offset: 0x1FFA580 VA: 0x1FFA580
	public static Attribute GetCustomAttribute(Assembly element, Type attributeType, bool inherit) { }

	// RVA: 0x1FFA650 Offset: 0x1FFA650 VA: 0x1FFA650
	protected void .ctor() { }

	// RVA: 0x1FFA658 Offset: 0x1FFA658 VA: 0x1FFA658 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1FFA8A0 Offset: 0x1FFA8A0 VA: 0x1FFA8A0
	private static bool AreFieldValuesEqual(object thisValue, object thatValue) { }

	// RVA: 0x1FFAA68 Offset: 0x1FFAA68 VA: 0x1FFAA68 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1FFABA8 Offset: 0x1FFABA8 VA: 0x1FFABA8 Slot: 4
	public virtual object get_TypeId() { }

	// RVA: 0x1FFABB0 Offset: 0x1FFABB0 VA: 0x1FFABB0 Slot: 5
	public virtual bool Match(object obj) { }

	// RVA: 0x1FFABBC Offset: 0x1FFABBC VA: 0x1FFABBC Slot: 6
	public virtual bool IsDefaultAttribute() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D88C Offset: 0xD8D88C VA: 0xD8D88C
[FlagsAttribute] // RVA: 0xD8D88C Offset: 0xD8D88C VA: 0xD8D88C
[Serializable]

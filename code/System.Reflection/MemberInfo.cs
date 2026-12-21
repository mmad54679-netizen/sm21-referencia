// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62483-62542

public abstract class MemberInfo : ICustomAttributeProvider, _MemberInfo // TypeDefIndex: 532
{
	// Properties
	public abstract MemberTypes MemberType { get; }
	public abstract string Name { get; }
	public abstract Type DeclaringType { get; }
	public abstract Type ReflectedType { get; }
	public virtual int MetadataToken { get; }
	public virtual Module Module { get; }

	// Methods

	// RVA: 0x23DA148 Offset: 0x23DA148 VA: 0x23DA148
	protected void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract MemberTypes get_MemberType();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract string get_Name();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract Type get_DeclaringType();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract Type get_ReflectedType();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract object[] GetCustomAttributes(bool inherit);

	// RVA: -1 Offset: -1 Slot: 12
	public abstract object[] GetCustomAttributes(Type attributeType, bool inherit);

	// RVA: -1 Offset: -1 Slot: 13
	public abstract bool IsDefined(Type attributeType, bool inherit);

	// RVA: 0x23DBCF8 Offset: 0x23DBCF8 VA: 0x23DBCF8 Slot: 14
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x23DBD58 Offset: 0x23DBD58 VA: 0x23DBD58 Slot: 15
	public virtual int get_MetadataToken() { }

	// RVA: 0x23DBD5C Offset: 0x23DBD5C VA: 0x23DBD5C Slot: 16
	public virtual Module get_Module() { }

	// RVA: 0x23D6C94 Offset: 0x23D6C94 VA: 0x23D6C94
	public static bool op_Equality(MemberInfo left, MemberInfo right) { }

	// RVA: 0x23DC0E4 Offset: 0x23DC0E4 VA: 0x23DC0E4
	public static bool op_Inequality(MemberInfo left, MemberInfo right) { }

	// RVA: 0x23DC100 Offset: 0x23DC100 VA: 0x23DC100 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23DA5C8 Offset: 0x23DA5C8 VA: 0x23DA5C8 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Reflection
[Serializable]

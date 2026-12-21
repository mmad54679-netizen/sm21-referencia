// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63903-63982

public abstract class Module : ISerializable, ICustomAttributeProvider, _Module // TypeDefIndex: 568
{
	// Fields
	public static readonly TypeFilter FilterTypeName; // 0x0
	public static readonly TypeFilter FilterTypeNameIgnoreCase; // 0x8
	internal IntPtr _impl; // 0x10
	internal Assembly assembly; // 0x18
	internal string fqname; // 0x20
	internal string name; // 0x28
	internal string scopename; // 0x30
	internal bool is_resource; // 0x38
	internal int token; // 0x3C
	private const BindingFlags defaultBindingFlags = 28;

	// Properties
	public virtual Assembly Assembly { get; }
	public virtual string ScopeName { get; }
	public virtual Guid ModuleVersionId { get; }

	// Methods

	// RVA: 0x23DDD20 Offset: 0x23DDD20 VA: 0x23DDD20
	protected void .ctor() { }

	// RVA: 0x23DDD28 Offset: 0x23DDD28 VA: 0x23DDD28 Slot: 8
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DDD88 Offset: 0x23DDD88 VA: 0x23DDD88 Slot: 3
	public override string ToString() { }

	// RVA: 0x23DDD90 Offset: 0x23DDD90 VA: 0x23DDD90 Slot: 9
	internal virtual Guid GetModuleVersionId() { }

	// RVA: 0x23DDDC8 Offset: 0x23DDDC8 VA: 0x23DDDC8
	private static bool filter_by_type_name(Type m, object filterCriteria) { }

	// RVA: 0x23DDECC Offset: 0x23DDECC VA: 0x23DDECC
	private static bool filter_by_type_name_ignore_case(Type m, object filterCriteria) { }

	// RVA: 0x23DDDC4 Offset: 0x23DDDC4 VA: 0x23DDDC4
	private string GetGuidInternal() { }

	// RVA: 0x23DDFE4 Offset: 0x23DDFE4 VA: 0x23DDFE4 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x23DDFF0 Offset: 0x23DDFF0 VA: 0x23DDFF0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x23DDFF8 Offset: 0x23DDFF8 VA: 0x23DDFF8
	public static bool op_Equality(Module left, Module right) { }

	// RVA: 0x23DE044 Offset: 0x23DE044 VA: 0x23DE044 Slot: 10
	public virtual Assembly get_Assembly() { }

	// RVA: 0x23DE110 Offset: 0x23DE110 VA: 0x23DE110 Slot: 11
	public virtual string get_ScopeName() { }

	// RVA: 0x23DE174 Offset: 0x23DE174 VA: 0x23DE174 Slot: 12
	public virtual Guid get_ModuleVersionId() { }

	// RVA: 0x23DE0A8 Offset: 0x23DE0A8 VA: 0x23DE0A8
	private static Exception CreateNIE() { }

	// RVA: 0x23DE1D8 Offset: 0x23DE1D8 VA: 0x23DE1D8 Slot: 13
	public virtual bool IsResource() { }

	// RVA: 0x23DE23C Offset: 0x23DE23C VA: 0x23DE23C Slot: 14
	public virtual object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23DE2A0 Offset: 0x23DE2A0 VA: 0x23DE2A0 Slot: 15
	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23DE304 Offset: 0x23DE304 VA: 0x23DE304 Slot: 16
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23DE368 Offset: 0x23DE368 VA: 0x23DE368
	private static void .cctor() { }
}

// Namespace: System.Reflection

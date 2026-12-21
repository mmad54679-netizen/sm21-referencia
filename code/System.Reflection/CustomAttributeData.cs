// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63469-63550

public class CustomAttributeData // TypeDefIndex: 557
{
	// Fields
	private ConstructorInfo ctorInfo; // 0x10
	private IList<CustomAttributeTypedArgument> ctorArgs; // 0x18
	private IList<CustomAttributeNamedArgument> namedArgs; // 0x20
	private CustomAttributeData.LazyCAttrData lazyData; // 0x28

	// Properties
	[ComVisibleAttribute] // RVA: 0xD9C448 Offset: 0xD9C448 VA: 0xD9C448
	public virtual ConstructorInfo Constructor { get; }
	[ComVisibleAttribute] // RVA: 0xD9C45C Offset: 0xD9C45C VA: 0xD9C45C
	public virtual IList<CustomAttributeTypedArgument> ConstructorArguments { get; }
	public virtual IList<CustomAttributeNamedArgument> NamedArguments { get; }
	public Type AttributeType { get; }

	// Methods

	// RVA: 0x23D5378 Offset: 0x23D5378 VA: 0x23D5378
	protected void .ctor() { }

	// RVA: 0x23D5380 Offset: 0x23D5380 VA: 0x23D5380
	internal void .ctor(ConstructorInfo ctorInfo, Assembly assembly, IntPtr data, uint data_length) { }

	// RVA: 0x23D543C Offset: 0x23D543C VA: 0x23D543C
	private static void ResolveArgumentsInternal(ConstructorInfo ctor, Assembly assembly, IntPtr data, uint data_length, out object[] ctorArgs, out object[] namedArgs) { }

	// RVA: 0x23D5440 Offset: 0x23D5440 VA: 0x23D5440
	private void ResolveArguments() { }

	// RVA: 0x23D5564 Offset: 0x23D5564 VA: 0x23D5564 Slot: 4
	public virtual ConstructorInfo get_Constructor() { }

	// RVA: 0x23D556C Offset: 0x23D556C VA: 0x23D556C Slot: 5
	public virtual IList<CustomAttributeTypedArgument> get_ConstructorArguments() { }

	// RVA: 0x23D5590 Offset: 0x23D5590 VA: 0x23D5590 Slot: 6
	public virtual IList<CustomAttributeNamedArgument> get_NamedArguments() { }

	// RVA: 0x23D55B4 Offset: 0x23D55B4 VA: 0x23D55B4
	public static IList<CustomAttributeData> GetCustomAttributes(Assembly target) { }

	// RVA: 0x23D561C Offset: 0x23D561C VA: 0x23D561C
	public static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target) { }

	// RVA: 0x23D5684 Offset: 0x23D5684 VA: 0x23D5684
	internal static IList<CustomAttributeData> GetCustomAttributesInternal(RuntimeType target) { }

	// RVA: 0x23D56EC Offset: 0x23D56EC VA: 0x23D56EC
	public static IList<CustomAttributeData> GetCustomAttributes(Module target) { }

	// RVA: 0x23D5754 Offset: 0x23D5754 VA: 0x23D5754
	public static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target) { }

	// RVA: 0x23D57BC Offset: 0x23D57BC VA: 0x23D57BC
	public Type get_AttributeType() { }

	// RVA: 0x23D57DC Offset: 0x23D57DC VA: 0x23D57DC Slot: 3
	public override string ToString() { }

	// RVA: -1 Offset: -1
	private static T[] UnboxValues<T>(object[] values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F54B68 Offset: 0x1F54B68 VA: 0x1F54B68
	|-CustomAttributeData.UnboxValues<object>
	|
	|-RVA: 0x1F54C6C Offset: 0x1F54C6C VA: 0x1F54C6C
	|-CustomAttributeData.UnboxValues<CustomAttributeNamedArgument>
	|
	|-RVA: 0x1F54D90 Offset: 0x1F54D90 VA: 0x1F54D90
	|-CustomAttributeData.UnboxValues<CustomAttributeTypedArgument>
	*/

	// RVA: 0x23D5FA8 Offset: 0x23D5FA8 VA: 0x23D5FA8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23D67CC Offset: 0x23D67CC VA: 0x23D67CC Slot: 2
	public override int GetHashCode() { }
}

// Namespace: 

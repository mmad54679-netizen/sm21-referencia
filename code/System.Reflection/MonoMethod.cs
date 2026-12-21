// namespace: System.Reflection
// kind: class
// source: dump.cs lines 64362-64492

internal class MonoMethod : RuntimeMethodInfo // TypeDefIndex: 579
{
	// Fields
	internal IntPtr mhandle; // 0x10
	private string name; // 0x18
	private Type reftype; // 0x20

	// Properties
	public override Type ReturnType { get; }
	public override RuntimeMethodHandle MethodHandle { get; }
	public override MethodAttributes Attributes { get; }
	public override CallingConventions CallingConvention { get; }
	public override Type ReflectedType { get; }
	public override Type DeclaringType { get; }
	public override string Name { get; }
	public override bool IsGenericMethodDefinition { get; }
	public override bool IsGenericMethod { get; }
	public override bool ContainsGenericParameters { get; }
	public override bool IsSecurityCritical { get; }

	// Methods

	// RVA: 0x23E0120 Offset: 0x23E0120 VA: 0x23E0120
	internal void .ctor() { }

	// RVA: 0x23DF0F8 Offset: 0x23DF0F8 VA: 0x23DF0F8
	internal static string get_name(MethodBase method) { }

	// RVA: 0x23E0130 Offset: 0x23E0130 VA: 0x23E0130
	internal static MonoMethod get_base_method(MonoMethod method, bool definition) { }

	// RVA: 0x23E0138 Offset: 0x23E0138 VA: 0x23E0138 Slot: 45
	public override MethodInfo GetBaseDefinition() { }

	// RVA: 0x23E0140 Offset: 0x23E0140 VA: 0x23E0140 Slot: 50
	internal override MethodInfo GetBaseMethod() { }

	// RVA: 0x23E0148 Offset: 0x23E0148 VA: 0x23E0148 Slot: 44
	public override Type get_ReturnType() { }

	// RVA: 0x23E01A4 Offset: 0x23E01A4 VA: 0x23E01A4 Slot: 19
	public override MethodImplAttributes GetMethodImplementationFlags() { }

	// RVA: 0x23E01D4 Offset: 0x23E01D4 VA: 0x23E01D4 Slot: 18
	public override ParameterInfo[] GetParameters() { }

	// RVA: 0x23E026C Offset: 0x23E026C VA: 0x23E026C Slot: 42
	internal override ParameterInfo[] GetParametersInternal() { }

	// RVA: 0x23E0278 Offset: 0x23E0278 VA: 0x23E0278 Slot: 43
	internal override int GetParametersCount() { }

	// RVA: 0x23E02A0 Offset: 0x23E02A0 VA: 0x23E02A0
	internal object InternalInvoke(object obj, object[] parameters, out Exception exc) { }

	[DebuggerHiddenAttribute] // RVA: 0xD995EC Offset: 0xD995EC VA: 0xD995EC
	[DebuggerStepThroughAttribute] // RVA: 0xD995EC Offset: 0xD995EC VA: 0xD995EC
	// RVA: 0x23E02A4 Offset: 0x23E02A4 VA: 0x23E02A4 Slot: 22
	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture) { }

	// RVA: 0x23DEB1C Offset: 0x23DEB1C VA: 0x23DEB1C
	internal static void ConvertValues(Binder binder, object[] args, ParameterInfo[] pinfo, CultureInfo culture, BindingFlags invokeAttr) { }

	// RVA: 0x23E0544 Offset: 0x23E0544 VA: 0x23E0544 Slot: 20
	public override RuntimeMethodHandle get_MethodHandle() { }

	// RVA: 0x23E054C Offset: 0x23E054C VA: 0x23E054C Slot: 21
	public override MethodAttributes get_Attributes() { }

	// RVA: 0x23E0554 Offset: 0x23E0554 VA: 0x23E0554 Slot: 23
	public override CallingConventions get_CallingConvention() { }

	// RVA: 0x23E0584 Offset: 0x23E0584 VA: 0x23E0584 Slot: 10
	public override Type get_ReflectedType() { }

	// RVA: 0x23E058C Offset: 0x23E058C VA: 0x23E058C Slot: 9
	public override Type get_DeclaringType() { }

	// RVA: 0x23E05BC Offset: 0x23E05BC VA: 0x23E05BC Slot: 8
	public override string get_Name() { }

	// RVA: 0x23E05E4 Offset: 0x23E05E4 VA: 0x23E05E4 Slot: 13
	public override bool IsDefined(Type attributeType, bool inherit) { }

	// RVA: 0x23E0664 Offset: 0x23E0664 VA: 0x23E0664 Slot: 11
	public override object[] GetCustomAttributes(bool inherit) { }

	// RVA: 0x23E06DC Offset: 0x23E06DC VA: 0x23E06DC Slot: 12
	public override object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	// RVA: 0x23E075C Offset: 0x23E075C VA: 0x23E075C
	internal void GetPInvoke(out PInvokeAttributes flags, out string entryPoint, out string dllName) { }

	// RVA: 0x23E0760 Offset: 0x23E0760 VA: 0x23E0760
	internal object[] GetPseudoCustomAttributes() { }

	// RVA: 0x23E0918 Offset: 0x23E0918 VA: 0x23E0918 Slot: 47
	public override MethodInfo MakeGenericMethod(Type[] methodInstantiation) { }

	// RVA: 0x23E0C58 Offset: 0x23E0C58 VA: 0x23E0C58
	private MethodInfo MakeGenericMethod_impl(Type[] types) { }

	// RVA: 0x23E0C5C Offset: 0x23E0C5C VA: 0x23E0C5C Slot: 24
	public override Type[] GetGenericArguments() { }

	// RVA: 0x23E0C60 Offset: 0x23E0C60 VA: 0x23E0C60
	private MethodInfo GetGenericMethodDefinition_impl() { }

	// RVA: 0x23E0C64 Offset: 0x23E0C64 VA: 0x23E0C64 Slot: 46
	public override MethodInfo GetGenericMethodDefinition() { }

	// RVA: 0x23E0D0C Offset: 0x23E0D0C VA: 0x23E0D0C Slot: 25
	public override bool get_IsGenericMethodDefinition() { }

	// RVA: 0x23E0D10 Offset: 0x23E0D10 VA: 0x23E0D10 Slot: 27
	public override bool get_IsGenericMethod() { }

	// RVA: 0x23E0D14 Offset: 0x23E0D14 VA: 0x23E0D14 Slot: 26
	public override bool get_ContainsGenericParameters() { }

	// RVA: 0x23E0DF4 Offset: 0x23E0DF4 VA: 0x23E0DF4 Slot: 14
	public override IList<CustomAttributeData> GetCustomAttributesData() { }

	// RVA: 0x23E0DF8 Offset: 0x23E0DF8 VA: 0x23E0DF8
	private static int get_core_clr_security_level() { }

	// RVA: 0x23E0E00 Offset: 0x23E0E00 VA: 0x23E0E00 Slot: 28
	public override bool get_IsSecurityCritical() { }
}

// Namespace: System.Reflection

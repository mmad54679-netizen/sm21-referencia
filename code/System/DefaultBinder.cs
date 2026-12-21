// namespace: System
// kind: class
// source: dump.cs lines 47183-47251

internal class DefaultBinder : Binder // TypeDefIndex: 203
{
	// Methods

	// RVA: 0x211668C Offset: 0x211668C VA: 0x211668C Slot: 4
	public override MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref object[] args, ParameterModifier[] modifiers, CultureInfo cultureInfo, string[] names, out object state) { }

	// RVA: 0x2118A98 Offset: 0x2118A98 VA: 0x2118A98 Slot: 5
	public override FieldInfo BindToField(BindingFlags bindingAttr, FieldInfo[] match, object value, CultureInfo cultureInfo) { }

	// RVA: 0x2118F68 Offset: 0x2118F68 VA: 0x2118F68 Slot: 6
	public override MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x2119824 Offset: 0x2119824 VA: 0x2119824 Slot: 7
	public override PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers) { }

	// RVA: 0x211A978 Offset: 0x211A978 VA: 0x211A978 Slot: 8
	public override object ChangeType(object value, Type type, CultureInfo cultureInfo) { }

	// RVA: 0x211A9E8 Offset: 0x211A9E8 VA: 0x211A9E8 Slot: 9
	public override void ReorderArgumentArray(ref object[] args, object state) { }

	// RVA: 0x211ACAC Offset: 0x211ACAC VA: 0x211ACAC
	public static MethodBase ExactBinding(MethodBase[] match, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x211B014 Offset: 0x211B014 VA: 0x211B014
	public static PropertyInfo ExactPropertyBinding(PropertyInfo[] match, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	// RVA: 0x211A4D4 Offset: 0x211A4D4 VA: 0x211A4D4
	private static int FindMostSpecific(ParameterInfo[] p1, int[] paramOrder1, Type paramArrayType1, ParameterInfo[] p2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args) { }

	// RVA: 0x211A13C Offset: 0x211A13C VA: 0x211A13C
	private static int FindMostSpecificType(Type c1, Type c2, Type t) { }

	// RVA: 0x2118984 Offset: 0x2118984 VA: 0x2118984
	private static int FindMostSpecificMethod(MethodBase m1, int[] paramOrder1, Type paramArrayType1, MethodBase m2, int[] paramOrder2, Type paramArrayType2, Type[] types, object[] args) { }

	// RVA: 0x2118EBC Offset: 0x2118EBC VA: 0x2118EBC
	private static int FindMostSpecificField(FieldInfo cur1, FieldInfo cur2) { }

	// RVA: 0x211A8CC Offset: 0x211A8CC VA: 0x211A8CC
	private static int FindMostSpecificProperty(PropertyInfo cur1, PropertyInfo cur2) { }

	// RVA: 0x211B2D8 Offset: 0x211B2D8 VA: 0x211B2D8
	internal static bool CompareMethodSigAndName(MethodBase m1, MethodBase m2) { }

	// RVA: 0x211B450 Offset: 0x211B450 VA: 0x211B450
	internal static int GetHierarchyDepth(Type t) { }

	// RVA: 0x211AEF8 Offset: 0x211AEF8 VA: 0x211AEF8
	internal static MethodBase FindMostDerivedNewSlotMeth(MethodBase[] match, int cMatches) { }

	// RVA: 0x2118818 Offset: 0x2118818 VA: 0x2118818
	private static void ReorderParams(int[] paramOrder, object[] vars) { }

	// RVA: 0x2118490 Offset: 0x2118490 VA: 0x2118490
	private static bool CreateParamOrder(int[] paramOrder, ParameterInfo[] pars, string[] names) { }

	// RVA: 0x21195E0 Offset: 0x21195E0 VA: 0x21195E0
	private static bool CanConvertPrimitive(RuntimeType source, RuntimeType target) { }

	// RVA: 0x21186DC Offset: 0x21186DC VA: 0x21186DC
	private static bool CanConvertPrimitiveObjectToType(object source, RuntimeType type) { }

	// RVA: 0x211B4FC Offset: 0x211B4FC VA: 0x211B4FC
	public void .ctor() { }
}

// Namespace: 

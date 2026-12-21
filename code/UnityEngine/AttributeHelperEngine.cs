// namespace: UnityEngine
// kind: class
// source: dump.cs lines 272035-272078

internal class AttributeHelperEngine // TypeDefIndex: 3963
{
	// Fields
	public static DisallowMultipleComponent[] _disallowMultipleComponentArray; // 0x0
	public static ExecuteInEditMode[] _executeInEditModeArray; // 0x8
	public static RequireComponent[] _requireComponentArray; // 0x10

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDB882C Offset: 0xDB882C VA: 0xDB882C
	// RVA: 0x2308C98 Offset: 0x2308C98 VA: 0x2308C98
	private static Type GetParentTypeDisallowingMultipleInclusion(Type type) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB883C Offset: 0xDB883C VA: 0xDB883C
	// RVA: 0x2308D98 Offset: 0x2308D98 VA: 0x2308D98
	private static Type[] GetRequiredComponents(Type klass) { }

	// RVA: 0x23090AC Offset: 0x23090AC VA: 0x23090AC
	private static int GetExecuteMode(Type klass) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB884C Offset: 0xDB884C VA: 0xDB884C
	// RVA: 0x23091B8 Offset: 0x23091B8 VA: 0x23091B8
	private static int CheckIsEditorScript(Type klass) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB885C Offset: 0xDB885C VA: 0xDB885C
	// RVA: 0x23092A0 Offset: 0x23092A0 VA: 0x23092A0
	private static int GetDefaultExecutionOrderFor(Type klass) { }

	// RVA: -1 Offset: -1
	private static T GetCustomAttributeOfType<T>(Type klass) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723B7C Offset: 0x1723B7C VA: 0x1723B7C
	|-AttributeHelperEngine.GetCustomAttributeOfType<object>
	|-AttributeHelperEngine.GetCustomAttributeOfType<DefaultExecutionOrder>
	*/

	// RVA: 0x2309324 Offset: 0x2309324 VA: 0x2309324
	private static void .cctor() { }
}

// Namespace: UnityEngine
[AttributeUsageAttribute] // RVA: 0xDAF2D4 Offset: 0xDAF2D4 VA: 0xDAF2D4
[RequiredByNativeCodeAttribute] // RVA: 0xDAF2D4 Offset: 0xDAF2D4 VA: 0xDAF2D4

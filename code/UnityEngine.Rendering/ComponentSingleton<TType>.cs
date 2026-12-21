// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310161-310197

public static class ComponentSingleton<TType> // TypeDefIndex: 5044
{
	// Fields
	private static TType s_Instance; // 0x0

	// Properties
	public static TType instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static TType get_instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2529E38 Offset: 0x2529E38 VA: 0x2529E38
	|-ComponentSingleton<object>.get_instance
	*/

	// RVA: -1 Offset: -1
	public static void Release() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A234 Offset: 0x252A234 VA: 0x252A234
	|-ComponentSingleton<object>.Release
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x252A4C0 Offset: 0x252A4C0 VA: 0x252A4C0
	|-ComponentSingleton<object>..cctor
	*/
}

// Namespace: UnityEngine.Rendering
[ExtensionAttribute] // RVA: 0xDF4358 Offset: 0xDF4358 VA: 0xDF4358

// namespace: (global)
// kind: class
// source: dump.cs lines 545191-545238

public class DontDestroySingleton<T> : MonoBehaviour // TypeDefIndex: 10780
{
	// Fields
	private static T instance; // 0x0

	// Properties
	public static T Instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T get_Instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2044C0C Offset: 0x2044C0C VA: 0x2044C0C
	|-DontDestroySingleton<SceneController>.get_Instance
	|-DontDestroySingleton<object>.get_Instance
	*/

	// RVA: -1 Offset: -1
	private void Awake() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2044CF8 Offset: 0x2044CF8 VA: 0x2044CF8
	|-DontDestroySingleton<object>.Awake
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2045004 Offset: 0x2045004 VA: 0x2045004
	|-DontDestroySingleton<ApplicationEventHandler>..ctor
	|-DontDestroySingleton<SceneController>..ctor
	|-DontDestroySingleton<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204501C Offset: 0x204501C VA: 0x204501C
	|-DontDestroySingleton<object>..cctor
	*/
}

// Namespace: 
[ExtensionAttribute] // RVA: 0xE381B8 Offset: 0xE381B8 VA: 0xE381B8

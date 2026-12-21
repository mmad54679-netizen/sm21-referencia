// namespace: (global)
// kind: class
// source: dump.cs lines 547064-547109

public class Singleton<T> : MonoBehaviour // TypeDefIndex: 10815
{
	// Fields
	private static T _instance; // 0x0
	private static object _lock; // 0x0
	private static bool applicationIsQuitting; // 0x0

	// Properties
	public static T Instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T get_Instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D2B18 Offset: 0x25D2B18 VA: 0x25D2B18
	|-Singleton<object>.get_Instance
	*/

	// RVA: -1 Offset: -1
	public void OnDestroy() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D3638 Offset: 0x25D3638 VA: 0x25D3638
	|-Singleton<object>.OnDestroy
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D36E8 Offset: 0x25D36E8 VA: 0x25D36E8
	|-Singleton<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D3700 Offset: 0x25D3700 VA: 0x25D3700
	|-Singleton<object>..cctor
	*/
}

// Namespace: 

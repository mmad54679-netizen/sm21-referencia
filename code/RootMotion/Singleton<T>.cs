// namespace: RootMotion
// kind: class
// source: dump.cs lines 422655-422698

public abstract class Singleton<T> : MonoBehaviour // TypeDefIndex: 7828
{
	// Fields
	private static T sInstance; // 0x0

	// Properties
	public static T instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T get_instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CEFCC Offset: 0x25CEFCC VA: 0x25CEFCC
	|-Singleton<object>.get_instance
	*/

	// RVA: -1 Offset: -1 Slot: 4
	protected virtual void Awake() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CF0B8 Offset: 0x25CF0B8 VA: 0x25CF0B8
	|-Singleton<object>.Awake
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CF2F8 Offset: 0x25CF2F8 VA: 0x25CF2F8
	|-Singleton<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25CF310 Offset: 0x25CF310 VA: 0x25CF310
	|-Singleton<object>..cctor
	*/
}

// Namespace: RootMotion

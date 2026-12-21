// namespace: System.Buffers
// kind: class
// source: dump.cs lines 333387-333458

internal abstract class ArrayPool<T> // TypeDefIndex: 5518
{
	// Fields
	private static ArrayPool<T> s_sharedInstance; // 0x0

	// Properties
	public static ArrayPool<T> Shared { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static ArrayPool<T> get_Shared() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x279581C Offset: 0x279581C VA: 0x279581C
	|-ArrayPool<char>.get_Shared
	|
	|-RVA: 0x2795A74 Offset: 0x2795A74 VA: 0x2795A74
	|-ArrayPool<object>.get_Shared
	*/

	// RVA: -1 Offset: -1
	private static ArrayPool<T> EnsureSharedCreated() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27958D8 Offset: 0x27958D8 VA: 0x27958D8
	|-ArrayPool<char>.EnsureSharedCreated
	|
	|-RVA: 0x2795B30 Offset: 0x2795B30 VA: 0x2795B30
	|-ArrayPool<object>.EnsureSharedCreated
	*/

	// RVA: -1 Offset: -1
	public static ArrayPool<T> Create() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x27959B4 Offset: 0x27959B4 VA: 0x27959B4
	|-ArrayPool<char>.Create
	|
	|-RVA: 0x2795C0C Offset: 0x2795C0C VA: 0x2795C0C
	|-ArrayPool<object>.Create
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public abstract T[] Rent(int minimumLength);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ArrayPool<object>.Rent
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void Return(T[] array, bool clearArray = False);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ArrayPool<object>.Return
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2795A5C Offset: 0x2795A5C VA: 0x2795A5C
	|-ArrayPool<char>..ctor
	|
	|-RVA: 0x2795CB4 Offset: 0x2795CB4 VA: 0x2795CB4
	|-ArrayPool<object>..ctor
	*/
}

// Namespace: System.Buffers

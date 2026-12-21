// namespace: TMPro
// kind: class
// source: dump.cs lines 389875-389940

public class FastAction<A, B> // TypeDefIndex: 7040
{
	// Fields
	private LinkedList<Action<A, B>> delegates; // 0x0
	private Dictionary<Action<A, B>, LinkedListNode<Action<A, B>>> lookup; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void Add(Action<A, B> rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A8B88 Offset: 0x20A8B88 VA: 0x20A8B88
	|-FastAction<bool, object>.Add
	|
	|-RVA: 0x20A8E24 Offset: 0x20A8E24 VA: 0x20A8E24
	|-FastAction<object, object>.Add
	*/

	// RVA: -1 Offset: -1
	public void Remove(Action<A, B> rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A8C2C Offset: 0x20A8C2C VA: 0x20A8C2C
	|-FastAction<bool, object>.Remove
	|
	|-RVA: 0x20A8EC8 Offset: 0x20A8EC8 VA: 0x20A8EC8
	|-FastAction<object, object>.Remove
	*/

	// RVA: -1 Offset: -1
	public void Call(A a, B b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A8CC4 Offset: 0x20A8CC4 VA: 0x20A8CC4
	|-FastAction<bool, object>.Call
	|-FastAction<bool, TMP_FontAsset>.Call
	|-FastAction<bool, TextMeshPro>.Call
	|-FastAction<bool, TextMeshProUGUI>.Call
	|-FastAction<bool, Material>.Call
	|-FastAction<bool, Object>.Call
	|
	|-RVA: 0x20A8F60 Offset: 0x20A8F60 VA: 0x20A8F60
	|-FastAction<object, object>.Call
	|-FastAction<object, Compute_DT_EventArgs>.Call
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A8D74 Offset: 0x20A8D74 VA: 0x20A8D74
	|-FastAction<bool, object>..ctor
	|-FastAction<bool, TMP_FontAsset>..ctor
	|-FastAction<bool, TextMeshPro>..ctor
	|-FastAction<bool, TextMeshProUGUI>..ctor
	|-FastAction<bool, Material>..ctor
	|-FastAction<bool, Object>..ctor
	|
	|-RVA: 0x20A900C Offset: 0x20A900C VA: 0x20A900C
	|-FastAction<object, object>..ctor
	|-FastAction<object, Compute_DT_EventArgs>..ctor
	*/
}

// Namespace: TMPro

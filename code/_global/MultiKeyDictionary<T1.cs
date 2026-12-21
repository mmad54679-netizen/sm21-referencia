// namespace: (global)
// kind: class
// source: dump.cs lines 547132-547168

public class MultiKeyDictionary<T1, T2, T3> : Dictionary<T1, Dictionary<T2, T3>> // TypeDefIndex: 10817
{
	// Properties
	public Dictionary<T2, T3> Item { get; }

	// Methods

	// RVA: -1 Offset: -1
	public Dictionary<T2, T3> get_Item(T1 key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204D518 Offset: 0x204D518 VA: 0x204D518
	|-MultiKeyDictionary<object, object, object>.get_Item
	|-MultiKeyDictionary<string, string, Reporter.Log>.get_Item
	*/

	// RVA: -1 Offset: -1
	public bool ContainsKey(T1 key1, T2 key2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204D5F0 Offset: 0x204D5F0 VA: 0x204D5F0
	|-MultiKeyDictionary<object, object, object>.ContainsKey
	|-MultiKeyDictionary<string, string, Reporter.Log>.ContainsKey
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204D660 Offset: 0x204D660 VA: 0x204D660
	|-MultiKeyDictionary<object, object, object>..ctor
	|-MultiKeyDictionary<string, string, Reporter.Log>..ctor
	*/
}

// Namespace: 
[Serializable]

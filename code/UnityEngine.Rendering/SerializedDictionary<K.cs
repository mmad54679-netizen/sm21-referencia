// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 311344-311380

public class SerializedDictionary<K, V> : Dictionary<K, V>, ISerializationCallbackReceiver // TypeDefIndex: 5070
{
	// Fields
	[SerializeField] // RVA: 0xDF52AC Offset: 0xDF52AC VA: 0xDF52AC
	private List<K> m_Keys; // 0x0
	[SerializeField] // RVA: 0xDF52BC Offset: 0xDF52BC VA: 0xDF52BC
	private List<V> m_Values; // 0x0

	// Methods

	// RVA: -1 Offset: -1 Slot: 44
	public void OnBeforeSerialize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2D944 Offset: 0x2B2D944 VA: 0x2B2D944
	|-SerializedDictionary<object, object>.OnBeforeSerialize
	*/

	// RVA: -1 Offset: -1 Slot: 45
	public void OnAfterDeserialize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2DB68 Offset: 0x2B2DB68 VA: 0x2B2DB68
	|-SerializedDictionary<object, object>.OnAfterDeserialize
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2B2DC64 Offset: 0x2B2DC64 VA: 0x2B2DC64
	|-SerializedDictionary<object, object>..ctor
	*/
}

// Namespace: UnityEngine.Rendering
[Serializable]

// namespace: (global)
// kind: class
// source: dump.cs lines 414768-414860

public class ES2Data // TypeDefIndex: 7680
{
	// Fields
	public Dictionary<string, object> loadedData; // 0x10

	// Methods

	// RVA: 0x2228D1C Offset: 0x2228D1C VA: 0x2228D1C
	public void Add(string tag, object value) { }

	// RVA: 0x2228D8C Offset: 0x2228D8C VA: 0x2228D8C
	public bool TagExists(string tag) { }

	// RVA: 0x2228DF4 Offset: 0x2228DF4 VA: 0x2228DF4
	public string[] GetTags() { }

	// RVA: -1 Offset: -1
	public T Load<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193E984 Offset: 0x193E984 VA: 0x193E984
	|-ES2Data.Load<object>
	*/

	// RVA: -1 Offset: -1
	public T[] LoadArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F50120 Offset: 0x1F50120 VA: 0x1F50120
	|-ES2Data.LoadArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,] Load2DArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4EEA0 Offset: 0x1F4EEA0 VA: 0x1F4EEA0
	|-ES2Data.Load2DArray<object>
	*/

	// RVA: -1 Offset: -1
	public T[,,] Load3DArray<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4E0D0 Offset: 0x1F4E0D0 VA: 0x1F4E0D0
	|-ES2Data.Load3DArray<object>
	*/

	// RVA: -1 Offset: -1
	public Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16B2148 Offset: 0x16B2148 VA: 0x16B2148
	|-ES2Data.LoadDictionary<object, object>
	*/

	// RVA: -1 Offset: -1
	public List<T> LoadList<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1343B58 Offset: 0x1343B58 VA: 0x1343B58
	|-ES2Data.LoadList<object>
	*/

	// RVA: -1 Offset: -1
	public HashSet<T> LoadHashSet<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DE1D4 Offset: 0x18DE1D4 VA: 0x18DE1D4
	|-ES2Data.LoadHashSet<object>
	*/

	// RVA: -1 Offset: -1
	public Queue<T> LoadQueue<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C921D8 Offset: 0x1C921D8 VA: 0x1C921D8
	|-ES2Data.LoadQueue<object>
	*/

	// RVA: -1 Offset: -1
	public Stack<T> LoadStack<T>(string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C92DCC Offset: 0x1C92DCC VA: 0x1C92DCC
	|-ES2Data.LoadStack<object>
	*/

	// RVA: 0x2228F7C Offset: 0x2228F7C VA: 0x2228F7C
	public void .ctor() { }
}

// Namespace: 

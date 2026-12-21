// namespace: System.Linq
// kind: class
// source: dump.cs lines 239984-240011

internal class IdentityFunction<TElement> // TypeDefIndex: 3115
{
	// Properties
	public static Func<TElement, TElement> Instance { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static Func<TElement, TElement> get_Instance() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EE11C Offset: 0x22EE11C VA: 0x22EE11C
	|-IdentityFunction<KeyValuePair<short, object>>.get_Instance
	|
	|-RVA: 0x22EE3CC Offset: 0x22EE3CC VA: 0x22EE3CC
	|-IdentityFunction<KeyValuePair<object, object>>.get_Instance
	|
	|-RVA: 0x22EE67C Offset: 0x22EE67C VA: 0x22EE67C
	|-IdentityFunction<short>.get_Instance
	|
	|-RVA: 0x22EE92C Offset: 0x22EE92C VA: 0x22EE92C
	|-IdentityFunction<object>.get_Instance
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA549C Offset: 0xDA549C VA: 0xDA549C
[Serializable]

// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 256875-257001

public class CallSite<T> : CallSite // TypeDefIndex: 3676
{
	// Fields
	public T Target; // 0x0
	internal T[] Rules; // 0x0
	private static T s_cachedUpdate; // 0x0
	private static T s_cachedNoMatch; // 0x0

	// Properties
	public T Update { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T get_Update() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE4C0 Offset: 0x24BE4C0 VA: 0x24BE4C0
	|-CallSite<object>.get_Update
	*/

	// RVA: -1 Offset: -1
	private void .ctor(CallSiteBinder binder) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE514 Offset: 0x24BE514 VA: 0x24BE514
	|-CallSite<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE560 Offset: 0x24BE560 VA: 0x24BE560
	|-CallSite<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal CallSite<T> CreateMatchMaker() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE57C Offset: 0x24BE57C VA: 0x24BE57C
	|-CallSite<object>.CreateMatchMaker
	*/

	// RVA: -1 Offset: -1
	public static CallSite<T> Create(CallSiteBinder binder) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE5D8 Offset: 0x24BE5D8 VA: 0x24BE5D8
	|-CallSite<Func<CallSite, object, object>>.Create
	|-CallSite<Func<CallSite, object, string>>.Create
	|-CallSite<Func<CallSite, object, object, object>>.Create
	|-CallSite<Func<CallSite, object, string, object>>.Create
	|-CallSite<Func<CallSite, object, int, MessageTemplate, object>>.Create
	|-CallSite<Func<CallSite, Type, object, Formatting, object>>.Create
	|-CallSite<object>.Create
	*/

	// RVA: -1 Offset: -1
	private T GetUpdateDelegate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE76C Offset: 0x24BE76C VA: 0x24BE76C
	|-CallSite<object>.GetUpdateDelegate
	*/

	// RVA: -1 Offset: -1
	private T GetUpdateDelegate(ref T addr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE7E4 Offset: 0x24BE7E4 VA: 0x24BE7E4
	|-CallSite<object>.GetUpdateDelegate
	*/

	// RVA: -1 Offset: -1
	internal void AddRule(T newRule) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE830 Offset: 0x24BE830 VA: 0x24BE830
	|-CallSite<object>.AddRule
	*/

	// RVA: -1 Offset: -1
	internal void MoveRule(int i) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE938 Offset: 0x24BE938 VA: 0x24BE938
	|-CallSite<object>.MoveRule
	*/

	// RVA: -1 Offset: -1
	internal T MakeUpdateDelegate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BE9C4 Offset: 0x24BE9C4 VA: 0x24BE9C4
	|-CallSite<object>.MakeUpdateDelegate
	*/

	// RVA: -1 Offset: -1
	private T CreateCustomUpdateDelegate(MethodInfo invoke) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BEAC4 Offset: 0x24BEAC4 VA: 0x24BEAC4
	|-CallSite<object>.CreateCustomUpdateDelegate
	*/

	// RVA: -1 Offset: -1
	private T CreateCustomNoMatchDelegate(MethodInfo invoke) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24BFEC0 Offset: 0x24BFEC0 VA: 0x24BFEC0
	|-CallSite<object>.CreateCustomNoMatchDelegate
	*/

	// RVA: -1 Offset: -1
	private static Expression Convert(Expression arg, Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C023C Offset: 0x24C023C VA: 0x24C023C
	|-CallSite<object>.Convert
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA6140 Offset: 0xDA6140 VA: 0xDA6140
[Serializable]

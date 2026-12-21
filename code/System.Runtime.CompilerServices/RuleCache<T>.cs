// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 257619-257668

public class RuleCache<T> // TypeDefIndex: 3685
{
	// Fields
	private T[] _rules; // 0x0
	private readonly object _cacheLock; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C35D4 Offset: 0x24C35D4 VA: 0x24C35D4
	|-RuleCache<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal T[] GetRules() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C3668 Offset: 0x24C3668 VA: 0x24C3668
	|-RuleCache<object>.GetRules
	*/

	// RVA: -1 Offset: -1
	internal void MoveRule(T rule, int i) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C3670 Offset: 0x24C3670 VA: 0x24C3670
	|-RuleCache<object>.MoveRule
	*/

	// RVA: -1 Offset: -1
	internal void AddRule(T newRule) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C38A0 Offset: 0x24C38A0 VA: 0x24C38A0
	|-RuleCache<object>.AddRule
	*/

	// RVA: -1 Offset: -1
	private static T[] AddOrInsert(T[] rules, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C3954 Offset: 0x24C3954 VA: 0x24C3954
	|-RuleCache<object>.AddOrInsert
	*/
}

// Namespace: System.Runtime.CompilerServices

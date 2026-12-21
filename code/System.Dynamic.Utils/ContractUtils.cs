// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 259136-259184

internal static class ContractUtils // TypeDefIndex: 3726
{
	// Properties
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA644 Offset: 0xDAA644 VA: 0xDAA644
	public static Exception Unreachable { get; }

	// Methods

	// RVA: 0x22B91D4 Offset: 0x22B91D4 VA: 0x22B91D4
	public static Exception get_Unreachable() { }

	// RVA: 0x22B0710 Offset: 0x22B0710 VA: 0x22B0710
	public static void Requires(bool precondition, string paramName) { }

	// RVA: 0x22B01F0 Offset: 0x22B01F0 VA: 0x22B01F0
	public static void RequiresNotNull(object value, string paramName) { }

	// RVA: 0x22B92BC Offset: 0x22B92BC VA: 0x22B92BC
	public static void RequiresNotNull(object value, string paramName, int index) { }

	// RVA: -1 Offset: -1
	public static void RequiresNotNullItems<T>(IList<T> array, string arrayName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4FD20 Offset: 0x1C4FD20 VA: 0x1C4FD20
	|-ContractUtils.RequiresNotNullItems<DynamicMetaObject>
	|-ContractUtils.RequiresNotNullItems<CatchBlock>
	|-ContractUtils.RequiresNotNullItems<object>
	|-ContractUtils.RequiresNotNullItems<string>
	*/

	// RVA: 0x22B9358 Offset: 0x22B9358 VA: 0x22B9358
	private static string GetParamName(string paramName, int index) { }

	// RVA: -1 Offset: -1
	public static void RequiresArrayRange<T>(IList<T> array, int offset, int count, string offsetName, string countName) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C4FA50 Offset: 0x1C4FA50 VA: 0x1C4FA50
	|-ContractUtils.RequiresArrayRange<KeyValuePair<object, object>>
	|-ContractUtils.RequiresArrayRange<KeyValuePair<string, object>>
	|
	|-RVA: 0x1C4FBB8 Offset: 0x1C4FBB8 VA: 0x1C4FBB8
	|-ContractUtils.RequiresArrayRange<object>
	|-ContractUtils.RequiresArrayRange<string>
	*/
}

// Namespace: System.Dynamic.Utils

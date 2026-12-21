// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 259043-259135

internal static class CollectionExtensions // TypeDefIndex: 3725
{
	// Methods

	[ExtensionAttribute] // RVA: 0xDAA140 Offset: 0xDAA140 VA: 0xDAA140
	// RVA: -1 Offset: -1
	public static TrueReadOnlyCollection<T> AddFirst<T>(ReadOnlyCollection<T> list, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x191FF0C Offset: 0x191FF0C VA: 0x191FF0C
	|-CollectionExtensions.AddFirst<Expression>
	|-CollectionExtensions.AddFirst<ParameterExpression>
	|-CollectionExtensions.AddFirst<object>
	*/

	[ExtensionAttribute] // RVA: 0xDAA150 Offset: 0xDAA150 VA: 0xDAA150
	// RVA: -1 Offset: -1
	public static T[] AddFirst<T>(T[] array, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F54954 Offset: 0x1F54954 VA: 0x1F54954
	|-CollectionExtensions.AddFirst<DynamicMetaObject>
	|-CollectionExtensions.AddFirst<object>
	*/

	[ExtensionAttribute] // RVA: 0xDAA160 Offset: 0xDAA160 VA: 0xDAA160
	// RVA: -1 Offset: -1
	public static T[] AddLast<T>(T[] array, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F549E4 Offset: 0x1F549E4 VA: 0x1F549E4
	|-CollectionExtensions.AddLast<object>
	*/

	[ExtensionAttribute] // RVA: 0xDAA170 Offset: 0xDAA170 VA: 0xDAA170
	// RVA: -1 Offset: -1
	public static T[] RemoveFirst<T>(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F54A80 Offset: 0x1F54A80 VA: 0x1F54A80
	|-CollectionExtensions.RemoveFirst<ParameterExpression>
	|-CollectionExtensions.RemoveFirst<object>
	|-CollectionExtensions.RemoveFirst<ParameterInfo>
	*/

	[ExtensionAttribute] // RVA: 0xDAA180 Offset: 0xDAA180 VA: 0xDAA180
	// RVA: -1 Offset: -1
	public static T[] RemoveLast<T>(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F54AF4 Offset: 0x1F54AF4 VA: 0x1F54AF4
	|-CollectionExtensions.RemoveLast<DynamicMetaObject>
	|-CollectionExtensions.RemoveLast<object>
	|-CollectionExtensions.RemoveLast<ParameterInfo>
	|-CollectionExtensions.RemoveLast<Type>
	*/

	[ExtensionAttribute] // RVA: 0xDAA190 Offset: 0xDAA190 VA: 0xDAA190
	// RVA: -1 Offset: -1
	public static ReadOnlyCollection<T> ToReadOnly<T>(IEnumerable<T> enumerable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C93E50 Offset: 0x1C93E50 VA: 0x1C93E50
	|-CollectionExtensions.ToReadOnly<CatchBlock>
	|-CollectionExtensions.ToReadOnly<Expression>
	|-CollectionExtensions.ToReadOnly<ParameterExpression>
	|-CollectionExtensions.ToReadOnly<object>
	|-CollectionExtensions.ToReadOnly<MemberInfo>
	|-CollectionExtensions.ToReadOnly<string>
	*/

	[ExtensionAttribute] // RVA: 0xDAA1A0 Offset: 0xDAA1A0 VA: 0xDAA1A0
	// RVA: -1 Offset: -1
	public static int ListHashCode<T>(ReadOnlyCollection<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB3324 Offset: 0x1FB3324 VA: 0x1FB3324
	|-CollectionExtensions.ListHashCode<object>
	|-CollectionExtensions.ListHashCode<string>
	*/

	[ExtensionAttribute] // RVA: 0xDAA1B0 Offset: 0xDAA1B0 VA: 0xDAA1B0
	// RVA: -1 Offset: -1
	public static bool ListEquals<T>(ReadOnlyCollection<T> first, ReadOnlyCollection<T> second) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A53FC Offset: 0x16A53FC VA: 0x16A53FC
	|-CollectionExtensions.ListEquals<object>
	|-CollectionExtensions.ListEquals<string>
	*/
}

// Namespace: System.Dynamic.Utils

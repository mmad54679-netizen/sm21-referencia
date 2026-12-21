// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 258955-259022

internal sealed class CacheDict<TKey, TValue> // TypeDefIndex: 3723
{
	// Fields
	private readonly int _mask; // 0x0
	private readonly CacheDict.Entry<TKey, TValue>[] _entries; // 0x0

	// Properties
	internal TKey Item { set; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A387C Offset: 0x28A387C VA: 0x28A387C
	|-CacheDict<object, object>..ctor
	|-CacheDict<MethodBase, ParameterInfo[]>..ctor
	|-CacheDict<Type, Func<LightLambda, Delegate>>..ctor
	|-CacheDict<Type, Func<CallSiteBinder, CallSite>>..ctor
	|-CacheDict<Type, Func<Expression, string, bool, ReadOnlyCollection<ParameterExpression>, LambdaExpression>>..ctor
	|-CacheDict<Type, MethodInfo>..ctor
	*/

	// RVA: -1 Offset: -1
	private static int AlignSize(int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3908 Offset: 0x28A3908 VA: 0x28A3908
	|-CacheDict<object, object>.AlignSize
	*/

	// RVA: -1 Offset: -1
	internal bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3928 Offset: 0x28A3928 VA: 0x28A3928
	|-CacheDict<object, object>.TryGetValue
	|-CacheDict<MethodBase, ParameterInfo[]>.TryGetValue
	|-CacheDict<Type, Func<LightLambda, Delegate>>.TryGetValue
	|-CacheDict<Type, Func<CallSiteBinder, CallSite>>.TryGetValue
	|-CacheDict<Type, Func<Expression, string, bool, ReadOnlyCollection<ParameterExpression>, LambdaExpression>>.TryGetValue
	|-CacheDict<Type, MethodInfo>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	internal void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A39E8 Offset: 0x28A39E8 VA: 0x28A39E8
	|-CacheDict<object, object>.Add
	|-CacheDict<Type, Func<CallSiteBinder, CallSite>>.Add
	*/

	// RVA: -1 Offset: -1
	internal void set_Item(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A3B10 Offset: 0x28A3B10 VA: 0x28A3B10
	|-CacheDict<object, object>.set_Item
	|-CacheDict<MethodBase, ParameterInfo[]>.set_Item
	|-CacheDict<Type, Func<LightLambda, Delegate>>.set_Item
	|-CacheDict<Type, Func<Expression, string, bool, ReadOnlyCollection<ParameterExpression>, LambdaExpression>>.set_Item
	|-CacheDict<Type, MethodInfo>.set_Item
	*/
}

// Namespace: 

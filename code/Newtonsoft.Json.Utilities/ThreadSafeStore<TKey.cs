// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 382019-382073

internal class ThreadSafeStore<TKey, TValue> // TypeDefIndex: 6864
{
	// Fields
	private readonly ConcurrentDictionary<TKey, TValue> _concurrentStore; // 0x0
	private readonly Func<TKey, TValue> _creator; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Func<TKey, TValue> creator) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2057E3C Offset: 0x2057E3C VA: 0x2057E3C
	|-ThreadSafeStore<StructMultiKey<object, object>, object>..ctor
	|-ThreadSafeStore<StructMultiKey<string, string>, Type>..ctor
	|-ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo>..ctor
	|-ThreadSafeStore<StructMultiKey<Type, Type>, Func<object, object>>..ctor
	|
	|-RVA: 0x2057F2C Offset: 0x2057F2C VA: 0x2057F2C
	|-ThreadSafeStore<object, object>..ctor
	|-ThreadSafeStore<string, CallSite<Func<CallSite, object, object>>>..ctor
	|-ThreadSafeStore<string, CallSite<Func<CallSite, object, object, object>>>..ctor
	|-ThreadSafeStore<Type, DiscriminatedUnionConverter.Union>..ctor
	|-ThreadSafeStore<Type, JsonContract>..ctor
	|-ThreadSafeStore<Type, ReflectionObject>..ctor
	|-ThreadSafeStore<Type, Func<object[], object>>..ctor
	|-ThreadSafeStore<Type, Type>..ctor
	*/

	// RVA: -1 Offset: -1
	public TValue Get(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2057EFC Offset: 0x2057EFC VA: 0x2057EFC
	|-ThreadSafeStore<StructMultiKey<object, object>, object>.Get
	|-ThreadSafeStore<StructMultiKey<string, string>, Type>.Get
	|-ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo>.Get
	|-ThreadSafeStore<StructMultiKey<Type, Type>, Func<object, object>>.Get
	|
	|-RVA: 0x2057FEC Offset: 0x2057FEC VA: 0x2057FEC
	|-ThreadSafeStore<object, object>.Get
	|-ThreadSafeStore<string, CallSite<Func<CallSite, object, object>>>.Get
	|-ThreadSafeStore<string, CallSite<Func<CallSite, object, object, object>>>.Get
	|-ThreadSafeStore<Type, DiscriminatedUnionConverter.Union>.Get
	|-ThreadSafeStore<Type, JsonContract>.Get
	|-ThreadSafeStore<Type, ReflectionObject>.Get
	|-ThreadSafeStore<Type, Func<object[], object>>.Get
	|-ThreadSafeStore<Type, Type>.Get
	*/
}

// Namespace: Newtonsoft.Json.Utilities
[NullableAttribute] // RVA: 0xE13E04 Offset: 0xE13E04 VA: 0xE13E04
[NullableContextAttribute] // RVA: 0xE13E04 Offset: 0xE13E04 VA: 0xE13E04
[ExtensionAttribute] // RVA: 0xE13E04 Offset: 0xE13E04 VA: 0xE13E04

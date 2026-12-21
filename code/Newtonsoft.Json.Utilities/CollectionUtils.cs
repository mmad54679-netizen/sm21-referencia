// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 378464-378573

internal static class CollectionUtils // TypeDefIndex: 6784
{
	// Methods

	// RVA: -1 Offset: -1
	public static bool IsNullOrEmpty<T>(ICollection<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2545538 Offset: 0x2545538 VA: 0x2545538
	|-CollectionUtils.IsNullOrEmpty<JsonConverter>
	|-CollectionUtils.IsNullOrEmpty<object>
	*/

	[ExtensionAttribute] // RVA: 0xE1AC8C Offset: 0xE1AC8C VA: 0xE1AC8C
	// RVA: -1 Offset: -1
	public static void AddRange<T>(IList<T> initial, IEnumerable<T> collection) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188D194 Offset: 0x188D194 VA: 0x188D194
	|-CollectionUtils.AddRange<JsonProperty>
	|-CollectionUtils.AddRange<SerializationCallback>
	|-CollectionUtils.AddRange<SerializationErrorCallback>
	|-CollectionUtils.AddRange<Expression>
	|-CollectionUtils.AddRange<object>
	|-CollectionUtils.AddRange<MemberInfo>
	*/

	// RVA: 0x200A840 Offset: 0x200A840 VA: 0x200A840
	public static bool IsDictionaryType(Type type) { }

	// RVA: 0x200AA50 Offset: 0x200AA50 VA: 0x200AA50
	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType) { }

	// RVA: 0x200AB60 Offset: 0x200AB60 VA: 0x200AB60
	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType, Type constructorArgumentType) { }

	[ExtensionAttribute] // RVA: 0xE1AC9C Offset: 0xE1AC9C VA: 0xE1AC9C
	// RVA: -1 Offset: -1
	public static int IndexOf<T>(IEnumerable<T> collection, Func<T, bool> predicate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9BA24 Offset: 0x1C9BA24 VA: 0x1C9BA24
	|-CollectionUtils.IndexOf<object>
	|-CollectionUtils.IndexOf<PropertyInfo>
	*/

	[ExtensionAttribute] // RVA: 0xE1ACAC Offset: 0xE1ACAC VA: 0xE1ACAC
	// RVA: -1 Offset: -1
	public static bool Contains<T>(List<T> list, T value, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25453EC Offset: 0x25453EC VA: 0x25453EC
	|-CollectionUtils.Contains<object>
	*/

	[ExtensionAttribute] // RVA: 0xE1ACBC Offset: 0xE1ACBC VA: 0xE1ACBC
	// RVA: -1 Offset: -1
	public static int IndexOfReference<T>(List<T> list, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C9BD24 Offset: 0x1C9BD24 VA: 0x1C9BD24
	|-CollectionUtils.IndexOfReference<JToken>
	|-CollectionUtils.IndexOfReference<object>
	*/

	[ExtensionAttribute] // RVA: 0xE1ACCC Offset: 0xE1ACCC VA: 0xE1ACCC
	// RVA: -1 Offset: -1
	public static void FastReverse<T>(List<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188D4CC Offset: 0x188D4CC VA: 0x188D4CC
	|-CollectionUtils.FastReverse<JsonPosition>
	|
	|-RVA: 0x188D5E4 Offset: 0x188D5E4 VA: 0x188D5E4
	|-CollectionUtils.FastReverse<object>
	*/

	// RVA: 0x200AE8C Offset: 0x200AE8C VA: 0x200AE8C
	private static IList<int> GetDimensions(IList values, int dimensionsCount) { }

	// RVA: 0x200B148 Offset: 0x200B148 VA: 0x200B148
	private static void CopyFromJaggedToMultidimensionalArray(IList values, Array multidimensionalArray, int[] indices) { }

	// RVA: 0x200B404 Offset: 0x200B404 VA: 0x200B404
	private static object JaggedArrayGetValue(IList values, int[] indices) { }

	// RVA: 0x200B558 Offset: 0x200B558 VA: 0x200B558
	public static Array ToMultidimensionalArray(IList values, Type type, int rank) { }

	// RVA: -1 Offset: -1
	public static T[] ArrayEmpty<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53CE8 Offset: 0x1F53CE8 VA: 0x1F53CE8
	|-CollectionUtils.ArrayEmpty<JToken>
	|-CollectionUtils.ArrayEmpty<DynamicMetaObject>
	|-CollectionUtils.ArrayEmpty<Expression>
	|-CollectionUtils.ArrayEmpty<object>
	|-CollectionUtils.ArrayEmpty<string>
	|
	|-RVA: 0x1F53BB0 Offset: 0x1F53BB0 VA: 0x1F53BB0
	|-CollectionUtils.ArrayEmpty<byte>
	|
	|-RVA: 0x1F53C4C Offset: 0x1F53C4C VA: 0x1F53C4C
	|-CollectionUtils.ArrayEmpty<int>
	*/
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE132B8 Offset: 0xE132B8 VA: 0xE132B8

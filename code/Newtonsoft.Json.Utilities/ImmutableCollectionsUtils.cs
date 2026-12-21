// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 380641-380660

internal static class ImmutableCollectionsUtils // TypeDefIndex: 6827
{
	// Fields
	private static readonly IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo> ArrayContractImmutableCollectionDefinitions; // 0x0
	private static readonly IList<ImmutableCollectionsUtils.ImmutableCollectionTypeInfo> DictionaryContractImmutableCollectionDefinitions; // 0x8

	// Methods

	// RVA: 0x2015F70 Offset: 0x2015F70 VA: 0x2015F70
	internal static bool TryBuildImmutableForArrayContract(Type underlyingType, Type collectionItemType, out Type createdType, out ObjectConstructor<object> parameterizedCreator) { }

	// RVA: 0x201637C Offset: 0x201637C VA: 0x201637C
	internal static bool TryBuildImmutableForDictionaryContract(Type underlyingType, Type keyItemType, Type valueItemType, out Type createdType, out ObjectConstructor<object> parameterizedCreator) { }

	// RVA: 0x20167E4 Offset: 0x20167E4 VA: 0x20167E4
	private static void .cctor() { }
}

// Namespace: 
[NullableAttribute] // RVA: 0xE138CC Offset: 0xE138CC VA: 0xE138CC

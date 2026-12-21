// namespace: UnityEngine
// kind: class
// source: dump.cs lines 295439-295478

public static class JsonUtility // TypeDefIndex: 4669
{
	// Methods

	[FreeFunctionAttribute] // RVA: 0xDE22D4 Offset: 0xDE22D4 VA: 0xDE22D4
	[ThreadSafeAttribute] // RVA: 0xDE22D4 Offset: 0xDE22D4 VA: 0xDE22D4
	// RVA: 0x2BD1824 Offset: 0x2BD1824 VA: 0x2BD1824
	private static string ToJsonInternal(object obj, bool prettyPrint) { }

	[ThreadSafeAttribute] // RVA: 0xDE2324 Offset: 0xDE2324 VA: 0xDE2324
	[FreeFunctionAttribute] // RVA: 0xDE2324 Offset: 0xDE2324 VA: 0xDE2324
	// RVA: 0x2BD1874 Offset: 0x2BD1874 VA: 0x2BD1874
	private static object FromJsonInternal(string json, object objectToOverwrite, Type type) { }

	// RVA: 0x2BD18CC Offset: 0x2BD18CC VA: 0x2BD18CC
	public static string ToJson(object obj) { }

	// RVA: 0x2BD18D4 Offset: 0x2BD18D4 VA: 0x2BD18D4
	public static string ToJson(object obj, bool prettyPrint) { }

	// RVA: -1 Offset: -1
	public static T FromJson<T>(string json) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17244BC Offset: 0x17244BC VA: 0x17244BC
	|-JsonUtility.FromJson<BidStackResonse>
	|-JsonUtility.FromJson<FAQDataDownload>
	|-JsonUtility.FromJson<InitialSupportData>
	|-JsonUtility.FromJson<PlayerAnimationData.ClipData>
	|-JsonUtility.FromJson<PlayerAnimationData.ClipWrapper>
	|-JsonUtility.FromJson<ProductCatalog>
	|-JsonUtility.FromJson<helpData>
	|-JsonUtility.FromJson<object>
	*/

	// RVA: 0x2BD1A28 Offset: 0x2BD1A28 VA: 0x2BD1A28
	public static object FromJson(string json, Type type) { }
}

// Namespace: 

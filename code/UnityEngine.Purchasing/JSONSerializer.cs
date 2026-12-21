// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 399087-399119

internal class JSONSerializer // TypeDefIndex: 7257
{
	// Methods

	// RVA: 0x1BA4D0C Offset: 0x1BA4D0C VA: 0x1BA4D0C
	public static string SerializeProductDef(ProductDefinition product) { }

	// RVA: 0x1BA5454 Offset: 0x1BA5454 VA: 0x1BA5454
	public static string SerializeProductDefs(IEnumerable<ProductDefinition> products) { }

	// RVA: 0x1BA56F8 Offset: 0x1BA56F8 VA: 0x1BA56F8
	public static string SerializeProductDescs(IEnumerable<ProductDescription> products) { }

	// RVA: 0x1B98A84 Offset: 0x1B98A84 VA: 0x1B98A84
	public static List<ProductDescription> DeserializeProductDescriptions(string json) { }

	// RVA: 0x1BA5E18 Offset: 0x1BA5E18 VA: 0x1BA5E18
	public static PurchaseFailureDescription DeserializeFailureReason(string json) { }

	// RVA: 0x1BA5B44 Offset: 0x1BA5B44 VA: 0x1BA5B44
	private static ProductMetadata DeserializeMetadata(Dictionary<string, object> data) { }

	// RVA: 0x1BA4D24 Offset: 0x1BA4D24 VA: 0x1BA4D24
	private static Dictionary<string, object> EncodeProductDef(ProductDefinition product) { }

	// RVA: 0x1BA599C Offset: 0x1BA599C VA: 0x1BA599C
	private static Dictionary<string, object> EncodeProductDesc(ProductDescription product) { }

	// RVA: 0x1BA6164 Offset: 0x1BA6164 VA: 0x1BA6164
	private static Dictionary<string, object> EncodeProductMeta(ProductMetadata product) { }
}

// Namespace: UnityEngine.Purchasing

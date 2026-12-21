// namespace: UnityEngine.Purchasing.Utils
// kind: class
// source: dump.cs lines 402215-402234

internal static class SkuDetailsConverter // TypeDefIndex: 7390
{
	// Methods

	// RVA: 0x2B086E4 Offset: 0x2B086E4 VA: 0x2B086E4
	internal static void ConvertOnQuerySkuDetailsResponse(List<AndroidJavaObject> skus, Action<List<ProductDescription>> onProductsReceived) { }

	// RVA: 0x2B08754 Offset: 0x2B08754 VA: 0x2B08754
	private static List<ProductDescription> ConvertSkusDetailsToProducts(List<AndroidJavaObject> skus) { }

	[ExtensionAttribute] // RVA: 0xE253F8 Offset: 0xE253F8 VA: 0xE253F8
	// RVA: 0x2B08890 Offset: 0x2B08890 VA: 0x2B08890
	private static List<ProductDescription> ToListProducts(AndroidJavaObject skusDetails) { }

	// RVA: 0x2B08948 Offset: 0x2B08948 VA: 0x2B08948
	internal static ProductDescription BuildProductDescription(IAndroidJavaObjectWrapper skuDetails) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE24954 Offset: 0xE24954 VA: 0xE24954

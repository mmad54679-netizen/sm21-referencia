// namespace: RootMotion
// kind: class
// source: dump.cs lines 422567-422615

public static class LayerMaskExtensions // TypeDefIndex: 7826
{
	// Methods

	// RVA: 0x2AE7790 Offset: 0x2AE7790 VA: 0x2AE7790
	public static bool Contains(LayerMask mask, int layer) { }

	// RVA: 0x2AE77E8 Offset: 0x2AE77E8 VA: 0x2AE77E8
	public static LayerMask Create(string[] layerNames) { }

	// RVA: 0x2AE78B4 Offset: 0x2AE78B4 VA: 0x2AE78B4
	public static LayerMask Create(int[] layerNumbers) { }

	// RVA: 0x2AE7800 Offset: 0x2AE7800 VA: 0x2AE7800
	public static LayerMask NamesToMask(string[] layerNames) { }

	// RVA: 0x2AE78CC Offset: 0x2AE78CC VA: 0x2AE78CC
	public static LayerMask LayerNumbersToMask(int[] layerNumbers) { }

	[ExtensionAttribute] // RVA: 0xE34BC8 Offset: 0xE34BC8 VA: 0xE34BC8
	// RVA: 0x2AE7970 Offset: 0x2AE7970 VA: 0x2AE7970
	public static LayerMask Inverse(LayerMask original) { }

	[ExtensionAttribute] // RVA: 0xE34BD8 Offset: 0xE34BD8 VA: 0xE34BD8
	// RVA: 0x2AE799C Offset: 0x2AE799C VA: 0x2AE799C
	public static LayerMask AddToMask(LayerMask original, string[] layerNames) { }

	[ExtensionAttribute] // RVA: 0xE34BE8 Offset: 0xE34BE8 VA: 0xE34BE8
	// RVA: 0x2AE79EC Offset: 0x2AE79EC VA: 0x2AE79EC
	public static LayerMask RemoveFromMask(LayerMask original, string[] layerNames) { }

	[ExtensionAttribute] // RVA: 0xE34BF8 Offset: 0xE34BF8 VA: 0xE34BF8
	// RVA: 0x2AE7A58 Offset: 0x2AE7A58 VA: 0x2AE7A58
	public static string[] MaskToNames(LayerMask original) { }

	[ExtensionAttribute] // RVA: 0xE34C08 Offset: 0xE34C08 VA: 0xE34C08
	// RVA: 0x2AE7B4C Offset: 0x2AE7B4C VA: 0x2AE7B4C
	public static int[] MaskToNumbers(LayerMask original) { }

	[ExtensionAttribute] // RVA: 0xE34C18 Offset: 0xE34C18 VA: 0xE34C18
	// RVA: 0x2AE7C24 Offset: 0x2AE7C24 VA: 0x2AE7C24
	public static string MaskToString(LayerMask original) { }

	[ExtensionAttribute] // RVA: 0xE34C28 Offset: 0xE34C28 VA: 0xE34C28
	// RVA: 0x2AE7C84 Offset: 0x2AE7C84 VA: 0x2AE7C84
	public static string MaskToString(LayerMask original, string delimiter) { }
}

// Namespace: RootMotion

// namespace: TMPro
// kind: class
// source: dump.cs lines 389985-390066

public class MaterialReferenceManager // TypeDefIndex: 7042
{
	// Fields
	private static MaterialReferenceManager s_Instance; // 0x0
	private Dictionary<int, Material> m_FontMaterialReferenceLookup; // 0x10
	private Dictionary<int, TMP_FontAsset> m_FontAssetReferenceLookup; // 0x18
	private Dictionary<int, TMP_SpriteAsset> m_SpriteAssetReferenceLookup; // 0x20
	private Dictionary<int, TMP_ColorGradient> m_ColorGradientReferenceLookup; // 0x28

	// Properties
	public static MaterialReferenceManager instance { get; }

	// Methods

	// RVA: 0x14F0D78 Offset: 0x14F0D78 VA: 0x14F0D78
	public static MaterialReferenceManager get_instance() { }

	// RVA: 0x14F0EDC Offset: 0x14F0EDC VA: 0x14F0EDC
	public static void AddFontAsset(TMP_FontAsset fontAsset) { }

	// RVA: 0x14F0F08 Offset: 0x14F0F08 VA: 0x14F0F08
	private void AddFontAssetInternal(TMP_FontAsset fontAsset) { }

	// RVA: 0x14F0FC8 Offset: 0x14F0FC8 VA: 0x14F0FC8
	public static void AddSpriteAsset(TMP_SpriteAsset spriteAsset) { }

	// RVA: 0x14F0FF4 Offset: 0x14F0FF4 VA: 0x14F0FF4
	private void AddSpriteAssetInternal(TMP_SpriteAsset spriteAsset) { }

	// RVA: 0x14F10B4 Offset: 0x14F10B4 VA: 0x14F10B4
	public static void AddSpriteAsset(int hashCode, TMP_SpriteAsset spriteAsset) { }

	// RVA: 0x14F10E8 Offset: 0x14F10E8 VA: 0x14F10E8
	private void AddSpriteAssetInternal(int hashCode, TMP_SpriteAsset spriteAsset) { }

	// RVA: 0x14F11AC Offset: 0x14F11AC VA: 0x14F11AC
	public static void AddFontMaterial(int hashCode, Material material) { }

	// RVA: 0x14F11E0 Offset: 0x14F11E0 VA: 0x14F11E0
	private void AddFontMaterialInternal(int hashCode, Material material) { }

	// RVA: 0x14F1250 Offset: 0x14F1250 VA: 0x14F1250
	public static void AddColorGradientPreset(int hashCode, TMP_ColorGradient spriteAsset) { }

	// RVA: 0x14F1284 Offset: 0x14F1284 VA: 0x14F1284
	private void AddColorGradientPreset_Internal(int hashCode, TMP_ColorGradient spriteAsset) { }

	// RVA: 0x14F1324 Offset: 0x14F1324 VA: 0x14F1324
	public bool Contains(TMP_FontAsset font) { }

	// RVA: 0x14F1390 Offset: 0x14F1390 VA: 0x14F1390
	public bool Contains(TMP_SpriteAsset sprite) { }

	// RVA: 0x14F13FC Offset: 0x14F13FC VA: 0x14F13FC
	public static bool TryGetFontAsset(int hashCode, out TMP_FontAsset fontAsset) { }

	// RVA: 0x14F1430 Offset: 0x14F1430 VA: 0x14F1430
	private bool TryGetFontAssetInternal(int hashCode, out TMP_FontAsset fontAsset) { }

	// RVA: 0x14F14A4 Offset: 0x14F14A4 VA: 0x14F14A4
	public static bool TryGetSpriteAsset(int hashCode, out TMP_SpriteAsset spriteAsset) { }

	// RVA: 0x14F14D8 Offset: 0x14F14D8 VA: 0x14F14D8
	private bool TryGetSpriteAssetInternal(int hashCode, out TMP_SpriteAsset spriteAsset) { }

	// RVA: 0x14F154C Offset: 0x14F154C VA: 0x14F154C
	public static bool TryGetColorGradientPreset(int hashCode, out TMP_ColorGradient gradientPreset) { }

	// RVA: 0x14F1580 Offset: 0x14F1580 VA: 0x14F1580
	private bool TryGetColorGradientPresetInternal(int hashCode, out TMP_ColorGradient gradientPreset) { }

	// RVA: 0x14F15F4 Offset: 0x14F15F4 VA: 0x14F15F4
	public static bool TryGetMaterial(int hashCode, out Material material) { }

	// RVA: 0x14F1628 Offset: 0x14F1628 VA: 0x14F1628
	private bool TryGetMaterialInternal(int hashCode, out Material material) { }

	// RVA: 0x14F0DF4 Offset: 0x14F0DF4 VA: 0x14F0DF4
	public void .ctor() { }
}

// Namespace: TMPro

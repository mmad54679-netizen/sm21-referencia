// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 313641-313719

public static class TextureXR // TypeDefIndex: 5134
{
	// Fields
	private static int m_MaxViews; // 0x0
	private static Texture m_BlackUIntTexture2DArray; // 0x8
	private static Texture m_BlackUIntTexture; // 0x10
	private static RTHandle m_BlackUIntTexture2DArrayRTH; // 0x18
	private static RTHandle m_BlackUIntTextureRTH; // 0x20
	private static Texture2DArray m_ClearTexture2DArray; // 0x28
	private static Texture2D m_ClearTexture; // 0x30
	private static RTHandle m_ClearTexture2DArrayRTH; // 0x38
	private static RTHandle m_ClearTextureRTH; // 0x40
	private static Texture2DArray m_MagentaTexture2DArray; // 0x48
	private static Texture2D m_MagentaTexture; // 0x50
	private static RTHandle m_MagentaTexture2DArrayRTH; // 0x58
	private static RTHandle m_MagentaTextureRTH; // 0x60
	private static Texture2DArray m_BlackTexture2DArray; // 0x68
	private static RTHandle m_BlackTexture2DArrayRTH; // 0x70
	private static RTHandle m_BlackTextureRTH; // 0x78
	private static Texture2DArray m_WhiteTexture2DArray; // 0x80
	private static RTHandle m_WhiteTexture2DArrayRTH; // 0x88
	private static RTHandle m_WhiteTextureRTH; // 0x90

	// Properties
	public static int maxViews { set; }
	public static int slices { get; }
	public static bool useTexArray { get; }
	public static TextureDimension dimension { get; }

	// Methods

	// RVA: 0x1DBE118 Offset: 0x1DBE118 VA: 0x1DBE118
	public static void set_maxViews(int value) { }

	// RVA: 0x1DBE184 Offset: 0x1DBE184 VA: 0x1DBE184
	public static int get_slices() { }

	// RVA: 0x1DBE1EC Offset: 0x1DBE1EC VA: 0x1DBE1EC
	public static bool get_useTexArray() { }

	// RVA: 0x1DBE240 Offset: 0x1DBE240 VA: 0x1DBE240
	public static TextureDimension get_dimension() { }

	// RVA: 0x1DBE2B0 Offset: 0x1DBE2B0 VA: 0x1DBE2B0
	public static RTHandle GetBlackUIntTexture() { }

	// RVA: 0x1DBE364 Offset: 0x1DBE364 VA: 0x1DBE364
	public static RTHandle GetClearTexture() { }

	// RVA: 0x1DBE418 Offset: 0x1DBE418 VA: 0x1DBE418
	public static RTHandle GetMagentaTexture() { }

	// RVA: 0x1DBE4CC Offset: 0x1DBE4CC VA: 0x1DBE4CC
	public static RTHandle GetBlackTexture() { }

	// RVA: 0x1DBE580 Offset: 0x1DBE580 VA: 0x1DBE580
	public static RTHandle GetBlackTextureArray() { }

	// RVA: 0x1DBE5E8 Offset: 0x1DBE5E8 VA: 0x1DBE5E8
	public static RTHandle GetWhiteTexture() { }

	// RVA: 0x1DBE69C Offset: 0x1DBE69C VA: 0x1DBE69C
	public static void Initialize(CommandBuffer cmd, ComputeShader clearR32_UIntShader) { }

	// RVA: 0x1DBEF64 Offset: 0x1DBEF64 VA: 0x1DBEF64
	private static Texture2DArray CreateTexture2DArrayFromTexture2D(Texture2D source, string name) { }

	// RVA: 0x1DBEAEC Offset: 0x1DBEAEC VA: 0x1DBEAEC
	private static Texture CreateBlackUIntTextureArray(CommandBuffer cmd, ComputeShader clearR32_UIntShader) { }

	// RVA: 0x1DBED28 Offset: 0x1DBED28 VA: 0x1DBED28
	private static Texture CreateBlackUintTexture(CommandBuffer cmd, ComputeShader clearR32_UIntShader) { }

	// RVA: 0x1DBF174 Offset: 0x1DBF174 VA: 0x1DBF174
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
[DefaultMemberAttribute] // RVA: 0xDF4484 Offset: 0xDF4484 VA: 0xDF4484

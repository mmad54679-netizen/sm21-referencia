// namespace: UnityEngine.Experimental.Rendering
// kind: class
// source: dump.cs lines 283538-283580

public class GraphicsFormatUtility // TypeDefIndex: 4367
{
	// Methods

	[FreeFunctionAttribute] // RVA: 0xDBC6E0 Offset: 0xDBC6E0 VA: 0xDBC6E0
	// RVA: 0x2315F28 Offset: 0x2315F28 VA: 0x2315F28
	internal static GraphicsFormat GetFormat(Texture texture) { }

	// RVA: 0x230EB70 Offset: 0x230EB70 VA: 0x230EB70
	public static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB) { }

	[FreeFunctionAttribute] // RVA: 0xDBC6F0 Offset: 0xDBC6F0 VA: 0xDBC6F0
	// RVA: 0x2315F68 Offset: 0x2315F68 VA: 0x2315F68
	private static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB) { }

	// RVA: 0x2315FB8 Offset: 0x2315FB8 VA: 0x2315FB8
	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB) { }

	[FreeFunctionAttribute] // RVA: 0xDBC724 Offset: 0xDBC724 VA: 0xDBC724
	// RVA: 0x2316008 Offset: 0x2316008 VA: 0x2316008
	private static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB) { }

	// RVA: 0x2316058 Offset: 0x2316058 VA: 0x2316058
	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[FreeFunctionAttribute] // RVA: 0xDBC734 Offset: 0xDBC734 VA: 0xDBC734
	// RVA: 0x23160C8 Offset: 0x23160C8 VA: 0x23160C8
	public static bool IsSRGBFormat(GraphicsFormat format) { }

	[FreeFunctionAttribute] // RVA: 0xDBC768 Offset: 0xDBC768 VA: 0xDBC768
	// RVA: 0x2316108 Offset: 0x2316108 VA: 0x2316108
	public static RenderTextureFormat GetRenderTextureFormat(GraphicsFormat format) { }

	[FreeFunctionAttribute] // RVA: 0xDBC79C Offset: 0xDBC79C VA: 0xDBC79C
	// RVA: 0x2316148 Offset: 0x2316148 VA: 0x2316148
	internal static bool IsCompressedTextureFormat(TextureFormat format) { }

	// RVA: 0x230EBC0 Offset: 0x230EBC0 VA: 0x230EBC0
	public static bool IsCrunchFormat(TextureFormat format) { }
}

// Namespace: UnityEngine.Assertions
[DebuggerStepThroughAttribute] // RVA: 0xDB1FC4 Offset: 0xDB1FC4 VA: 0xDB1FC4

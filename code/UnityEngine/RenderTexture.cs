// namespace: UnityEngine
// kind: class
// source: dump.cs lines 269040-269232

public class RenderTexture : Texture // TypeDefIndex: 3914
{
	// Properties
	public override int width { get; set; }
	public override int height { get; set; }
	public override TextureDimension dimension { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE4F8 Offset: 0xDBE4F8 VA: 0xDBE4F8
	public GraphicsFormat graphicsFormat { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE530 Offset: 0xDBE530 VA: 0xDBE530
	public bool useMipMap { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE568 Offset: 0xDBE568 VA: 0xDBE568
	public bool sRGB { get; }
	[NativePropertyAttribute] // RVA: 0xDBE5A0 Offset: 0xDBE5A0 VA: 0xDBE5A0
	public RenderTextureMemoryless memorylessMode { set; }
	public RenderTextureFormat format { get; }
	public GraphicsFormat stencilFormat { set; }
	public bool autoGenerateMips { set; }
	public int volumeDepth { get; set; }
	public int antiAliasing { get; set; }
	public bool bindTextureMS { set; }
	public bool enableRandomWrite { set; }
	public bool useDynamicScale { set; }
	public int depth { set; }
	public RenderTextureDescriptor descriptor { get; set; }

	// Methods

	// RVA: 0x22F1FC4 Offset: 0x22F1FC4 VA: 0x22F1FC4 Slot: 5
	public override int get_width() { }

	// RVA: 0x22F2004 Offset: 0x22F2004 VA: 0x22F2004 Slot: 6
	public override void set_width(int value) { }

	// RVA: 0x22F2054 Offset: 0x22F2054 VA: 0x22F2054 Slot: 7
	public override int get_height() { }

	// RVA: 0x22F2094 Offset: 0x22F2094 VA: 0x22F2094 Slot: 8
	public override void set_height(int value) { }

	// RVA: 0x22F20E4 Offset: 0x22F20E4 VA: 0x22F20E4 Slot: 9
	public override TextureDimension get_dimension() { }

	// RVA: 0x22F2124 Offset: 0x22F2124 VA: 0x22F2124 Slot: 10
	public override void set_dimension(TextureDimension value) { }

	// RVA: 0x22F2174 Offset: 0x22F2174 VA: 0x22F2174
	public GraphicsFormat get_graphicsFormat() { }

	// RVA: 0x22F21B4 Offset: 0x22F21B4 VA: 0x22F21B4
	public void set_graphicsFormat(GraphicsFormat value) { }

	// RVA: 0x22F2204 Offset: 0x22F2204 VA: 0x22F2204
	public bool get_useMipMap() { }

	// RVA: 0x22F2244 Offset: 0x22F2244 VA: 0x22F2244
	public void set_useMipMap(bool value) { }

	// RVA: 0x22F2294 Offset: 0x22F2294 VA: 0x22F2294
	public bool get_sRGB() { }

	// RVA: 0x22F22D4 Offset: 0x22F22D4 VA: 0x22F22D4
	public void set_memorylessMode(RenderTextureMemoryless value) { }

	// RVA: 0x22F2324 Offset: 0x22F2324 VA: 0x22F2324
	public RenderTextureFormat get_format() { }

	// RVA: 0x22F236C Offset: 0x22F236C VA: 0x22F236C
	public void set_stencilFormat(GraphicsFormat value) { }

	// RVA: 0x22F23BC Offset: 0x22F23BC VA: 0x22F23BC
	public void set_autoGenerateMips(bool value) { }

	// RVA: 0x22F240C Offset: 0x22F240C VA: 0x22F240C
	public int get_volumeDepth() { }

	// RVA: 0x22F244C Offset: 0x22F244C VA: 0x22F244C
	public void set_volumeDepth(int value) { }

	// RVA: 0x22F249C Offset: 0x22F249C VA: 0x22F249C
	public int get_antiAliasing() { }

	// RVA: 0x22F24DC Offset: 0x22F24DC VA: 0x22F24DC
	public void set_antiAliasing(int value) { }

	// RVA: 0x22F252C Offset: 0x22F252C VA: 0x22F252C
	public void set_bindTextureMS(bool value) { }

	// RVA: 0x22F257C Offset: 0x22F257C VA: 0x22F257C
	public void set_enableRandomWrite(bool value) { }

	// RVA: 0x22F25CC Offset: 0x22F25CC VA: 0x22F25CC
	public void set_useDynamicScale(bool value) { }

	// RVA: 0x22F261C Offset: 0x22F261C VA: 0x22F261C
	public bool Create() { }

	// RVA: 0x22F265C Offset: 0x22F265C VA: 0x22F265C
	public void Release() { }

	// RVA: 0x22F269C Offset: 0x22F269C VA: 0x22F269C
	internal void SetSRGBReadWrite(bool srgb) { }

	[FreeFunctionAttribute] // RVA: 0xDB76A8 Offset: 0xDB76A8 VA: 0xDB76A8
	// RVA: 0x22F26EC Offset: 0x22F26EC VA: 0x22F26EC
	private static void Internal_Create(RenderTexture rt) { }

	[NativeNameAttribute] // RVA: 0xDB76E0 Offset: 0xDB76E0 VA: 0xDB76E0
	// RVA: 0x22F272C Offset: 0x22F272C VA: 0x22F272C
	private void SetRenderTextureDescriptor(RenderTextureDescriptor desc) { }

	[NativeNameAttribute] // RVA: 0xDB7718 Offset: 0xDB7718 VA: 0xDB7718
	// RVA: 0x22F27CC Offset: 0x22F27CC VA: 0x22F27CC
	private RenderTextureDescriptor GetDescriptor() { }

	[FreeFunctionAttribute] // RVA: 0xDB7750 Offset: 0xDB7750 VA: 0xDB7750
	// RVA: 0x22F28A8 Offset: 0x22F28A8 VA: 0x22F28A8
	private static RenderTexture GetTemporary_Internal(RenderTextureDescriptor desc) { }

	[FreeFunctionAttribute] // RVA: 0xDB7788 Offset: 0xDB7788 VA: 0xDB7788
	// RVA: 0x22F2928 Offset: 0x22F2928 VA: 0x22F2928
	public static void ReleaseTemporary(RenderTexture temp) { }

	[FreeFunctionAttribute] // RVA: 0xDB77C0 Offset: 0xDB77C0 VA: 0xDB77C0
	// RVA: 0x22F2968 Offset: 0x22F2968 VA: 0x22F2968
	public void set_depth(int value) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB7804 Offset: 0xDB7804 VA: 0xDB7804
	// RVA: 0x22F29B8 Offset: 0x22F29B8 VA: 0x22F29B8
	protected internal void .ctor() { }

	// RVA: 0x22F2A20 Offset: 0x22F2A20 VA: 0x22F2A20
	public void .ctor(RenderTextureDescriptor desc) { }

	// RVA: 0x22F2D5C Offset: 0x22F2D5C VA: 0x22F2D5C
	public void .ctor(RenderTexture textureToCopy) { }

	// RVA: 0x22F2F78 Offset: 0x22F2F78 VA: 0x22F2F78
	public void .ctor(int width, int height, int depth, DefaultFormat format) { }

	// RVA: 0x22F2FC8 Offset: 0x22F2FC8 VA: 0x22F2FC8
	public void .ctor(int width, int height, int depth, GraphicsFormat format) { }

	// RVA: 0x22F3184 Offset: 0x22F3184 VA: 0x22F3184
	public void .ctor(int width, int height, int depth, GraphicsFormat format, int mipCount) { }

	// RVA: 0x22F34E8 Offset: 0x22F34E8 VA: 0x22F34E8
	public void .ctor(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB7814 Offset: 0xDB7814 VA: 0xDB7814
	// RVA: 0x22F3680 Offset: 0x22F3680 VA: 0x22F3680
	public void .ctor(int width, int height, int depth, RenderTextureFormat format) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB7824 Offset: 0xDB7824 VA: 0xDB7824
	// RVA: 0x22F36D0 Offset: 0x22F36D0 VA: 0x22F36D0
	public void .ctor(int width, int height, int depth) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB7834 Offset: 0xDB7834 VA: 0xDB7834
	// RVA: 0x22F3720 Offset: 0x22F3720 VA: 0x22F3720
	public void .ctor(int width, int height, int depth, RenderTextureFormat format, int mipCount) { }

	// RVA: 0x22F2EC8 Offset: 0x22F2EC8 VA: 0x22F2EC8
	public RenderTextureDescriptor get_descriptor() { }

	// RVA: 0x22F345C Offset: 0x22F345C VA: 0x22F345C
	public void set_descriptor(RenderTextureDescriptor value) { }

	// RVA: 0x22F2B2C Offset: 0x22F2B2C VA: 0x22F2B2C
	private static void ValidateRenderTextureDesc(RenderTextureDescriptor desc) { }

	// RVA: 0x22F3538 Offset: 0x22F3538 VA: 0x22F3538
	internal static GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite) { }

	// RVA: 0x22F3820 Offset: 0x22F3820 VA: 0x22F3820
	public static RenderTexture GetTemporary(RenderTextureDescriptor desc) { }

	// RVA: 0x22F38C8 Offset: 0x22F38C8 VA: 0x22F38C8
	private static RenderTexture GetTemporaryImpl(int width, int height, int depthBuffer, GraphicsFormat format, int antiAliasing = 1, RenderTextureMemoryless memorylessMode = 0, VRTextureUsage vrUsage = 0, bool useDynamicScale = False) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB7844 Offset: 0xDB7844 VA: 0xDB7844
	// RVA: 0x22F3A24 Offset: 0x22F3A24 VA: 0x22F3A24
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format) { }

	// RVA: 0x22F277C Offset: 0x22F277C VA: 0x22F277C
	private void SetRenderTextureDescriptor_Injected(ref RenderTextureDescriptor desc) { }

	// RVA: 0x22F2858 Offset: 0x22F2858 VA: 0x22F2858
	private void GetDescriptor_Injected(out RenderTextureDescriptor ret) { }

	// RVA: 0x22F28E8 Offset: 0x22F28E8 VA: 0x22F28E8
	private static RenderTexture GetTemporary_Internal_Injected(ref RenderTextureDescriptor desc) { }
}

// Namespace: UnityEngine

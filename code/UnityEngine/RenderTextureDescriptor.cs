// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 269233-269411

public struct RenderTextureDescriptor // TypeDefIndex: 3915
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDB296C Offset: 0xDB296C VA: 0xDB296C
	[DebuggerBrowsableAttribute] // RVA: 0xDB296C Offset: 0xDB296C VA: 0xDB296C
	private int <width>k__BackingField; // 0x0
	[DebuggerBrowsableAttribute] // RVA: 0xDB29A8 Offset: 0xDB29A8 VA: 0xDB29A8
	[CompilerGeneratedAttribute] // RVA: 0xDB29A8 Offset: 0xDB29A8 VA: 0xDB29A8
	private int <height>k__BackingField; // 0x4
	[CompilerGeneratedAttribute] // RVA: 0xDB29E4 Offset: 0xDB29E4 VA: 0xDB29E4
	[DebuggerBrowsableAttribute] // RVA: 0xDB29E4 Offset: 0xDB29E4 VA: 0xDB29E4
	private int <msaaSamples>k__BackingField; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xDB2A20 Offset: 0xDB2A20 VA: 0xDB2A20
	[DebuggerBrowsableAttribute] // RVA: 0xDB2A20 Offset: 0xDB2A20 VA: 0xDB2A20
	private int <volumeDepth>k__BackingField; // 0xC
	[DebuggerBrowsableAttribute] // RVA: 0xDB2A5C Offset: 0xDB2A5C VA: 0xDB2A5C
	[CompilerGeneratedAttribute] // RVA: 0xDB2A5C Offset: 0xDB2A5C VA: 0xDB2A5C
	private int <mipCount>k__BackingField; // 0x10
	private GraphicsFormat _graphicsFormat; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xDB2A98 Offset: 0xDB2A98 VA: 0xDB2A98
	[DebuggerBrowsableAttribute] // RVA: 0xDB2A98 Offset: 0xDB2A98 VA: 0xDB2A98
	private GraphicsFormat <stencilFormat>k__BackingField; // 0x18
	private int _depthBufferBits; // 0x1C
	private static int[] depthFormatBits; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDB2AD4 Offset: 0xDB2AD4 VA: 0xDB2AD4
	[DebuggerBrowsableAttribute] // RVA: 0xDB2AD4 Offset: 0xDB2AD4 VA: 0xDB2AD4
	private TextureDimension <dimension>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDB2B10 Offset: 0xDB2B10 VA: 0xDB2B10
	[DebuggerBrowsableAttribute] // RVA: 0xDB2B10 Offset: 0xDB2B10 VA: 0xDB2B10
	private ShadowSamplingMode <shadowSamplingMode>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xDB2B4C Offset: 0xDB2B4C VA: 0xDB2B4C
	[DebuggerBrowsableAttribute] // RVA: 0xDB2B4C Offset: 0xDB2B4C VA: 0xDB2B4C
	private VRTextureUsage <vrUsage>k__BackingField; // 0x28
	private RenderTextureCreationFlags _flags; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xDB2B88 Offset: 0xDB2B88 VA: 0xDB2B88
	[DebuggerBrowsableAttribute] // RVA: 0xDB2B88 Offset: 0xDB2B88 VA: 0xDB2B88
	private RenderTextureMemoryless <memoryless>k__BackingField; // 0x30

	// Properties
	public int width { get; set; }
	public int height { get; set; }
	public int msaaSamples { get; set; }
	public int volumeDepth { get; set; }
	public int mipCount { set; }
	public GraphicsFormat graphicsFormat { get; set; }
	public RenderTextureFormat colorFormat { get; set; }
	public bool sRGB { get; set; }
	public int depthBufferBits { get; set; }
	public TextureDimension dimension { get; set; }
	public ShadowSamplingMode shadowSamplingMode { set; }
	public VRTextureUsage vrUsage { set; }
	public RenderTextureMemoryless memoryless { set; }
	public bool useMipMap { set; }
	public bool autoGenerateMips { set; }
	public bool enableRandomWrite { set; }
	public bool bindMS { set; }
	internal bool createdFromScript { set; }
	public bool useDynamicScale { set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDB7854 Offset: 0xDB7854 VA: 0xDB7854
	// RVA: 0xF53CE4 Offset: 0xF53CE4 VA: 0xF53CE4
	public int get_width() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7864 Offset: 0xDB7864 VA: 0xDB7864
	// RVA: 0xF53CEC Offset: 0xF53CEC VA: 0xF53CEC
	public void set_width(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7874 Offset: 0xDB7874 VA: 0xDB7874
	// RVA: 0xF53CF4 Offset: 0xF53CF4 VA: 0xF53CF4
	public int get_height() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7884 Offset: 0xDB7884 VA: 0xDB7884
	// RVA: 0xF53CFC Offset: 0xF53CFC VA: 0xF53CFC
	public void set_height(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7894 Offset: 0xDB7894 VA: 0xDB7894
	// RVA: 0xF53D04 Offset: 0xF53D04 VA: 0xF53D04
	public int get_msaaSamples() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB78A4 Offset: 0xDB78A4 VA: 0xDB78A4
	// RVA: 0xF53D0C Offset: 0xF53D0C VA: 0xF53D0C
	public void set_msaaSamples(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB78B4 Offset: 0xDB78B4 VA: 0xDB78B4
	// RVA: 0xF53D14 Offset: 0xF53D14 VA: 0xF53D14
	public int get_volumeDepth() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB78C4 Offset: 0xDB78C4 VA: 0xDB78C4
	// RVA: 0xF53D1C Offset: 0xF53D1C VA: 0xF53D1C
	public void set_volumeDepth(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB78D4 Offset: 0xDB78D4 VA: 0xDB78D4
	// RVA: 0xF53D24 Offset: 0xF53D24 VA: 0xF53D24
	public void set_mipCount(int value) { }

	// RVA: 0xF53D2C Offset: 0xF53D2C VA: 0xF53D2C
	public GraphicsFormat get_graphicsFormat() { }

	// RVA: 0xF53D34 Offset: 0xF53D34 VA: 0xF53D34
	public void set_graphicsFormat(GraphicsFormat value) { }

	// RVA: 0xF53D78 Offset: 0xF53D78 VA: 0xF53D78
	public RenderTextureFormat get_colorFormat() { }

	// RVA: 0xF53D84 Offset: 0xF53D84 VA: 0xF53D84
	public void set_colorFormat(RenderTextureFormat value) { }

	// RVA: 0xF53D8C Offset: 0xF53D8C VA: 0xF53D8C
	public bool get_sRGB() { }

	// RVA: 0xF53D98 Offset: 0xF53D98 VA: 0xF53D98
	public void set_sRGB(bool value) { }

	// RVA: 0xF53DA4 Offset: 0xF53DA4 VA: 0xF53DA4
	public int get_depthBufferBits() { }

	// RVA: 0xF53DAC Offset: 0xF53DAC VA: 0xF53DAC
	public void set_depthBufferBits(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB78E4 Offset: 0xDB78E4 VA: 0xDB78E4
	// RVA: 0xF53DD8 Offset: 0xF53DD8 VA: 0xF53DD8
	public TextureDimension get_dimension() { }

	[CompilerGeneratedAttribute] // RVA: 0xDB78F4 Offset: 0xDB78F4 VA: 0xDB78F4
	// RVA: 0xF53DE0 Offset: 0xF53DE0 VA: 0xF53DE0
	public void set_dimension(TextureDimension value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7904 Offset: 0xDB7904 VA: 0xDB7904
	// RVA: 0xF53DE8 Offset: 0xF53DE8 VA: 0xF53DE8
	public void set_shadowSamplingMode(ShadowSamplingMode value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7914 Offset: 0xDB7914 VA: 0xDB7914
	// RVA: 0xF53DF0 Offset: 0xF53DF0 VA: 0xF53DF0
	public void set_vrUsage(VRTextureUsage value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDB7924 Offset: 0xDB7924 VA: 0xDB7924
	// RVA: 0xF53DF8 Offset: 0xF53DF8 VA: 0xF53DF8
	public void set_memoryless(RenderTextureMemoryless value) { }

	// RVA: 0xF53E00 Offset: 0xF53E00 VA: 0xF53E00
	public void .ctor(int width, int height) { }

	// RVA: 0xF53E08 Offset: 0xF53E08 VA: 0xF53E08
	public void .ctor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits) { }

	// RVA: 0xF53E10 Offset: 0xF53E10 VA: 0xF53E10
	public void .ctor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits, int mipCount) { }

	// RVA: 0xF53E18 Offset: 0xF53E18 VA: 0xF53E18
	private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag) { }

	// RVA: 0xF53E34 Offset: 0xF53E34 VA: 0xF53E34
	public void set_useMipMap(bool value) { }

	// RVA: 0xF53E50 Offset: 0xF53E50 VA: 0xF53E50
	public void set_autoGenerateMips(bool value) { }

	// RVA: 0xF53E6C Offset: 0xF53E6C VA: 0xF53E6C
	public void set_enableRandomWrite(bool value) { }

	// RVA: 0xF53E88 Offset: 0xF53E88 VA: 0xF53E88
	public void set_bindMS(bool value) { }

	// RVA: 0xF53EA4 Offset: 0xF53EA4 VA: 0xF53EA4
	internal void set_createdFromScript(bool value) { }

	// RVA: 0xF53EC0 Offset: 0xF53EC0 VA: 0xF53EC0
	public void set_useDynamicScale(bool value) { }

	// RVA: 0x22F3DC0 Offset: 0x22F3DC0 VA: 0x22F3DC0
	private static void .cctor() { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAE7D8 Offset: 0xDAE7D8 VA: 0xDAE7D8
[NativeHeaderAttribute] // RVA: 0xDAE7D8 Offset: 0xDAE7D8 VA: 0xDAE7D8
[Serializable]

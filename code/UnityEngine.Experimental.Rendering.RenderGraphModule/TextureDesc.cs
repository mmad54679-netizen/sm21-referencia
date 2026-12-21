// namespace: UnityEngine.Experimental.Rendering.RenderGraphModule
// kind: struct
// source: dump.cs lines 309819-309869

public struct TextureDesc // TypeDefIndex: 5035
{
	// Fields
	public TextureSizeMode sizeMode; // 0x0
	public int width; // 0x4
	public int height; // 0x8
	public int slices; // 0xC
	public Vector2 scale; // 0x10
	public ScaleFunc func; // 0x18
	public DepthBits depthBufferBits; // 0x20
	public GraphicsFormat colorFormat; // 0x24
	public FilterMode filterMode; // 0x28
	public TextureWrapMode wrapMode; // 0x2C
	public TextureDimension dimension; // 0x30
	public bool enableRandomWrite; // 0x34
	public bool useMipMap; // 0x35
	public bool autoGenerateMips; // 0x36
	public bool isShadowMap; // 0x37
	public int anisoLevel; // 0x38
	public float mipMapBias; // 0x3C
	public bool enableMSAA; // 0x40
	public MSAASamples msaaSamples; // 0x44
	public bool bindTextureMS; // 0x48
	public bool useDynamicScale; // 0x49
	public RenderTextureMemoryless memoryless; // 0x4C
	public string name; // 0x50
	public bool clearBuffer; // 0x58
	public Color clearColor; // 0x5C

	// Methods

	// RVA: 0xF41FF0 Offset: 0xF41FF0 VA: 0xF41FF0
	private void InitDefaultValues(bool dynamicResolution, bool xrReady) { }

	// RVA: 0xF42000 Offset: 0xF42000 VA: 0xF42000
	public void .ctor(int width, int height, bool dynamicResolution = False, bool xrReady = False) { }

	// RVA: 0xF42068 Offset: 0xF42068 VA: 0xF42068
	public void .ctor(Vector2 scale, bool dynamicResolution = False, bool xrReady = False) { }

	// RVA: 0xF420D8 Offset: 0xF420D8 VA: 0xF420D8
	public void .ctor(ScaleFunc func, bool dynamicResolution = False, bool xrReady = False) { }

	// RVA: 0xF4213C Offset: 0xF4213C VA: 0xF4213C
	public void .ctor(TextureDesc input) { }

	// RVA: 0xF42158 Offset: 0xF42158 VA: 0xF42158 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.Experimental.Rendering.RenderGraphModule

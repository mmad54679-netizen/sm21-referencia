// namespace: (global)
// kind: struct
// source: dump.cs lines 309979-310003

internal struct RenderGraphResourceRegistry.TextureResource // TypeDefIndex: 5037
{
	// Fields
	public TextureDesc desc; // 0x0
	public bool imported; // 0x70
	public RTHandle rt; // 0x78
	public int cachedHash; // 0x80
	public int firstWritePassIndex; // 0x84
	public int lastReadPassIndex; // 0x88
	public int shaderProperty; // 0x8C
	public bool wasReleased; // 0x90

	// Methods

	// RVA: 0xF41C80 Offset: 0xF41C80 VA: 0xF41C80
	internal void .ctor(RTHandle rt, int shaderProperty) { }

	// RVA: 0xF41CE0 Offset: 0xF41CE0 VA: 0xF41CE0
	internal void .ctor(in TextureDesc desc, int shaderProperty) { }

	// RVA: 0xF41D4C Offset: 0xF41D4C VA: 0xF41D4C
	private void Reset() { }
}

// Namespace: 

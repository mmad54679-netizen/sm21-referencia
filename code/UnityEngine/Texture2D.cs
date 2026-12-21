// namespace: UnityEngine
// kind: class
// source: dump.cs lines 268675-268819

public sealed class Texture2D : Texture // TypeDefIndex: 3909
{
	// Properties
	public TextureFormat format { get; }
	[StaticAccessorAttribute] // RVA: 0xDBE480 Offset: 0xDBE480 VA: 0xDBE480
	public static Texture2D whiteTexture { get; }
	[StaticAccessorAttribute] // RVA: 0xDBE4BC Offset: 0xDBE4BC VA: 0xDBE4BC
	public static Texture2D blackTexture { get; }
	public override bool isReadable { get; }

	// Methods

	[NativeNameAttribute] // RVA: 0xDB70DC Offset: 0xDB70DC VA: 0xDB70DC
	// RVA: 0x2AF7044 Offset: 0x2AF7044 VA: 0x2AF7044
	public TextureFormat get_format() { }

	// RVA: 0x2AF7084 Offset: 0x2AF7084 VA: 0x2AF7084
	public static Texture2D get_whiteTexture() { }

	// RVA: 0x2AF70B8 Offset: 0x2AF70B8 VA: 0x2AF70B8
	public static Texture2D get_blackTexture() { }

	[FreeFunctionAttribute] // RVA: 0xDB7114 Offset: 0xDB7114 VA: 0xDB7114
	// RVA: 0x2AF70EC Offset: 0x2AF70EC VA: 0x2AF70EC
	private static bool Internal_CreateImpl(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex) { }

	// RVA: 0x2AF7174 Offset: 0x2AF7174 VA: 0x2AF7174
	private static void Internal_Create(Texture2D mono, int w, int h, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex) { }

	// RVA: 0x2AF7260 Offset: 0x2AF7260 VA: 0x2AF7260 Slot: 11
	public override bool get_isReadable() { }

	[NativeNameAttribute] // RVA: 0xDB714C Offset: 0xDB714C VA: 0xDB714C
	// RVA: 0x2AF72A0 Offset: 0x2AF72A0 VA: 0x2AF72A0
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[NativeNameAttribute] // RVA: 0xDB7184 Offset: 0xDB7184 VA: 0xDB7184
	// RVA: 0x2AF72F8 Offset: 0x2AF72F8 VA: 0x2AF72F8
	private bool ResizeImpl(int width, int height) { }

	[NativeNameAttribute] // RVA: 0xDB71BC Offset: 0xDB71BC VA: 0xDB71BC
	// RVA: 0x2AF7350 Offset: 0x2AF7350 VA: 0x2AF7350
	private void SetPixelImpl(int image, int x, int y, Color color) { }

	[NativeNameAttribute] // RVA: 0xDB71F4 Offset: 0xDB71F4 VA: 0xDB71F4
	// RVA: 0x2AF7440 Offset: 0x2AF7440 VA: 0x2AF7440
	private Color GetPixelBilinearImpl(int image, float u, float v) { }

	[FreeFunctionAttribute] // RVA: 0xDB722C Offset: 0xDB722C VA: 0xDB722C
	// RVA: 0x2AF7534 Offset: 0x2AF7534 VA: 0x2AF7534
	private bool ResizeWithFormatImpl(int width, int height, TextureFormat format, bool hasMipMap) { }

	[FreeFunctionAttribute] // RVA: 0xDB7270 Offset: 0xDB7270 VA: 0xDB7270
	// RVA: 0x2AF75A4 Offset: 0x2AF75A4 VA: 0x2AF75A4
	private void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame) { }

	[FreeFunctionAttribute] // RVA: 0xDB72B4 Offset: 0xDB72B4 VA: 0xDB72B4
	// RVA: 0x2AF763C Offset: 0x2AF763C VA: 0x2AF763C
	private bool LoadRawTextureDataImplArray(byte[] data) { }

	[FreeFunctionAttribute] // RVA: 0xDB72F8 Offset: 0xDB72F8 VA: 0xDB72F8
	// RVA: 0x2AF768C Offset: 0x2AF768C VA: 0x2AF768C
	private void SetAllPixels32(Color32[] colors, int miplevel) { }

	[FreeFunctionAttribute] // RVA: 0xDB733C Offset: 0xDB733C VA: 0xDB733C
	// RVA: 0x2AF76E4 Offset: 0x2AF76E4 VA: 0x2AF76E4
	public byte[] GetRawTextureData() { }

	[FreeFunctionAttribute] // RVA: 0xDB7380 Offset: 0xDB7380 VA: 0xDB7380
	// RVA: 0x2AF7724 Offset: 0x2AF7724 VA: 0x2AF7724
	public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight, int miplevel) { }

	// RVA: 0x2AF77A4 Offset: 0x2AF77A4 VA: 0x2AF77A4
	internal void .ctor(int width, int height, GraphicsFormat format, TextureCreationFlags flags, int mipCount, IntPtr nativeTex) { }

	// RVA: 0x2AF7884 Offset: 0x2AF7884 VA: 0x2AF7884
	public void .ctor(int width, int height, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x2AF7928 Offset: 0x2AF7928 VA: 0x2AF7928
	internal void .ctor(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, IntPtr nativeTex) { }

	// RVA: 0x2AF7A38 Offset: 0x2AF7A38 VA: 0x2AF7A38
	public void .ctor(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear) { }

	// RVA: 0x2AF7AD0 Offset: 0x2AF7AD0 VA: 0x2AF7AD0
	public void .ctor(int width, int height, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x2AF7B5C Offset: 0x2AF7B5C VA: 0x2AF7B5C
	public void .ctor(int width, int height) { }

	// RVA: 0x2AF7BF0 Offset: 0x2AF7BF0 VA: 0x2AF7BF0
	public void SetPixel(int x, int y, Color color) { }

	// RVA: 0x2AF7CAC Offset: 0x2AF7CAC VA: 0x2AF7CAC
	public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel) { }

	// RVA: 0x2AF7D88 Offset: 0x2AF7D88 VA: 0x2AF7D88
	public void SetPixels(Color[] colors, int miplevel) { }

	// RVA: 0x2AF7E04 Offset: 0x2AF7E04 VA: 0x2AF7E04
	public void SetPixels(Color[] colors) { }

	// RVA: 0x2AF7E6C Offset: 0x2AF7E6C VA: 0x2AF7E6C
	public Color GetPixelBilinear(float u, float v) { }

	// RVA: 0x2AF7EF8 Offset: 0x2AF7EF8 VA: 0x2AF7EF8
	public void LoadRawTextureData(byte[] data) { }

	// RVA: 0x2AF8028 Offset: 0x2AF8028 VA: 0x2AF8028
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	// RVA: 0x2AF80D0 Offset: 0x2AF80D0 VA: 0x2AF80D0
	public void Apply(bool updateMipmaps) { }

	// RVA: 0x2AF80DC Offset: 0x2AF80DC VA: 0x2AF80DC
	public void Apply() { }

	// RVA: 0x2AF80E8 Offset: 0x2AF80E8 VA: 0x2AF80E8
	public bool Resize(int width, int height) { }

	// RVA: 0x2AF8190 Offset: 0x2AF8190 VA: 0x2AF8190
	public bool Resize(int width, int height, TextureFormat format, bool hasMipMap) { }

	// RVA: 0x2AF8250 Offset: 0x2AF8250 VA: 0x2AF8250
	public void SetPixels32(Color32[] colors, int miplevel) { }

	// RVA: 0x2AF82A8 Offset: 0x2AF82A8 VA: 0x2AF82A8
	public void SetPixels32(Color32[] colors) { }

	// RVA: 0x2AF82FC Offset: 0x2AF82FC VA: 0x2AF82FC
	public Color[] GetPixels(int miplevel) { }

	// RVA: 0x2AF839C Offset: 0x2AF839C VA: 0x2AF839C
	public Color[] GetPixels() { }

	// RVA: 0x2AF73D0 Offset: 0x2AF73D0 VA: 0x2AF73D0
	private void SetPixelImpl_Injected(int image, int x, int y, ref Color color) { }

	// RVA: 0x2AF74C4 Offset: 0x2AF74C4 VA: 0x2AF74C4
	private void GetPixelBilinearImpl_Injected(int image, float u, float v, out Color ret) { }
}

// Namespace: UnityEngine
[ExcludeFromPresetAttribute] // RVA: 0xDAE618 Offset: 0xDAE618 VA: 0xDAE618
[NativeHeaderAttribute] // RVA: 0xDAE618 Offset: 0xDAE618 VA: 0xDAE618

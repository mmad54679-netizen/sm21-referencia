// namespace: UnityEngine
// kind: class
// source: dump.cs lines 268820-268882

public sealed class Cubemap : Texture // TypeDefIndex: 3910
{
	// Properties
	public override bool isReadable { get; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB73C4 Offset: 0xDB73C4 VA: 0xDB73C4
	// RVA: 0x230E4F8 Offset: 0x230E4F8 VA: 0x230E4F8
	private static bool Internal_CreateImpl(Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex) { }

	// RVA: 0x230E578 Offset: 0x230E578 VA: 0x230E578
	private static void Internal_Create(Cubemap mono, int ext, int mipCount, GraphicsFormat format, TextureCreationFlags flags, IntPtr nativeTex) { }

	[FreeFunctionAttribute] // RVA: 0xDB73FC Offset: 0xDB73FC VA: 0xDB73FC
	// RVA: 0x230E660 Offset: 0x230E660 VA: 0x230E660
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	// RVA: 0x230E6B8 Offset: 0x230E6B8 VA: 0x230E6B8 Slot: 11
	public override bool get_isReadable() { }

	[NativeNameAttribute] // RVA: 0xDB7440 Offset: 0xDB7440 VA: 0xDB7440
	// RVA: 0x230E6F8 Offset: 0x230E6F8 VA: 0x230E6F8
	private void SetPixelImpl(int image, int x, int y, Color color) { }

	// RVA: 0x230E7E8 Offset: 0x230E7E8 VA: 0x230E7E8
	public void .ctor(int width, DefaultFormat format, TextureCreationFlags flags) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB7478 Offset: 0xDB7478 VA: 0xDB7478
	// RVA: 0x230E830 Offset: 0x230E830 VA: 0x230E830
	public void .ctor(int width, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x230E91C Offset: 0x230E91C VA: 0x230E91C
	public void .ctor(int width, TextureFormat format, int mipCount) { }

	// RVA: 0x230EAA0 Offset: 0x230EAA0 VA: 0x230EAA0
	public void .ctor(int width, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	// RVA: 0x230E98C Offset: 0x230E98C VA: 0x230E98C
	internal void .ctor(int width, TextureFormat textureFormat, int mipCount, IntPtr nativeTex) { }

	// RVA: 0x230EBE4 Offset: 0x230EBE4 VA: 0x230EBE4
	internal void .ctor(int width, TextureFormat textureFormat, bool mipChain, IntPtr nativeTex) { }

	// RVA: 0x230EC04 Offset: 0x230EC04 VA: 0x230EC04
	public void .ctor(int width, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x230EC84 Offset: 0x230EC84 VA: 0x230EC84
	public void SetPixel(CubemapFace face, int x, int y, Color color) { }

	// RVA: 0x230ED54 Offset: 0x230ED54 VA: 0x230ED54
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	// RVA: 0x230EE04 Offset: 0x230EE04 VA: 0x230EE04
	public void Apply() { }

	// RVA: 0x230E778 Offset: 0x230E778 VA: 0x230E778
	private void SetPixelImpl_Injected(int image, int x, int y, ref Color color) { }
}

// Namespace: UnityEngine
[ExcludeFromPresetAttribute] // RVA: 0xDAE664 Offset: 0xDAE664 VA: 0xDAE664
[NativeHeaderAttribute] // RVA: 0xDAE664 Offset: 0xDAE664 VA: 0xDAE664

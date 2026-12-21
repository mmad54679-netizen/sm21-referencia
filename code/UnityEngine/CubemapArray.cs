// namespace: UnityEngine
// kind: class
// source: dump.cs lines 268980-269039

public sealed class CubemapArray : Texture // TypeDefIndex: 3913
{
	// Properties
	public override bool isReadable { get; }

	// Methods

	// RVA: 0x230EE10 Offset: 0x230EE10 VA: 0x230EE10 Slot: 11
	public override bool get_isReadable() { }

	[FreeFunctionAttribute] // RVA: 0xDB75D8 Offset: 0xDB75D8 VA: 0xDB75D8
	// RVA: 0x230EE50 Offset: 0x230EE50 VA: 0x230EE50
	private static bool Internal_CreateImpl(CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x230EED0 Offset: 0x230EED0 VA: 0x230EED0
	private static void Internal_Create(CubemapArray mono, int ext, int count, int mipCount, GraphicsFormat format, TextureCreationFlags flags) { }

	[FreeFunctionAttribute] // RVA: 0xDB7610 Offset: 0xDB7610 VA: 0xDB7610
	// RVA: 0x230EFB8 Offset: 0x230EFB8 VA: 0x230EFB8
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[FreeFunctionAttribute] // RVA: 0xDB7654 Offset: 0xDB7654 VA: 0xDB7654
	// RVA: 0x230F010 Offset: 0x230F010 VA: 0x230F010
	public void SetPixels(Color[] colors, CubemapFace face, int arrayElement, int miplevel) { }

	// RVA: 0x230F080 Offset: 0x230F080 VA: 0x230F080
	public void SetPixels(Color[] colors, CubemapFace face, int arrayElement) { }

	// RVA: 0x230F0EC Offset: 0x230F0EC VA: 0x230F0EC
	public void .ctor(int width, int cubemapCount, DefaultFormat format, TextureCreationFlags flags) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB7698 Offset: 0xDB7698 VA: 0xDB7698
	// RVA: 0x230F13C Offset: 0x230F13C VA: 0x230F13C
	public void .ctor(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x230F1DC Offset: 0x230F1DC VA: 0x230F1DC
	public void .ctor(int width, int cubemapCount, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	// RVA: 0x230F2BC Offset: 0x230F2BC VA: 0x230F2BC
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, int mipCount, bool linear) { }

	// RVA: 0x230F3E4 Offset: 0x230F3E4 VA: 0x230F3E4
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain, bool linear) { }

	// RVA: 0x230F408 Offset: 0x230F408 VA: 0x230F408
	public void .ctor(int width, int cubemapCount, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x230F42C Offset: 0x230F42C VA: 0x230F42C
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	// RVA: 0x230F4DC Offset: 0x230F4DC VA: 0x230F4DC
	public void Apply() { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE720 Offset: 0xDAE720 VA: 0xDAE720
[UsedByNativeCodeAttribute] // RVA: 0xDAE720 Offset: 0xDAE720 VA: 0xDAE720
[NativeHeaderAttribute] // RVA: 0xDAE720 Offset: 0xDAE720 VA: 0xDAE720
[NativeHeaderAttribute] // RVA: 0xDAE720 Offset: 0xDAE720 VA: 0xDAE720
[NativeHeaderAttribute] // RVA: 0xDAE720 Offset: 0xDAE720 VA: 0xDAE720

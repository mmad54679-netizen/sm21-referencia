// namespace: UnityEngine
// kind: class
// source: dump.cs lines 268883-268935

public sealed class Texture3D : Texture // TypeDefIndex: 3911
{
	// Properties
	public override bool isReadable { get; }

	// Methods

	// RVA: 0x2AF88FC Offset: 0x2AF88FC VA: 0x2AF88FC Slot: 11
	public override bool get_isReadable() { }

	[FreeFunctionAttribute] // RVA: 0xDB7488 Offset: 0xDB7488 VA: 0xDB7488
	// RVA: 0x2AF893C Offset: 0x2AF893C VA: 0x2AF893C
	private static bool Internal_CreateImpl(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x2AF89C4 Offset: 0x2AF89C4 VA: 0x2AF89C4
	private static void Internal_Create(Texture3D mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags) { }

	[FreeFunctionAttribute] // RVA: 0xDB74C0 Offset: 0xDB74C0 VA: 0xDB74C0
	// RVA: 0x2AF8AB0 Offset: 0x2AF8AB0 VA: 0x2AF8AB0
	private void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }

	[FreeFunctionAttribute] // RVA: 0xDB7504 Offset: 0xDB7504 VA: 0xDB7504
	// RVA: 0x2AF8B08 Offset: 0x2AF8B08 VA: 0x2AF8B08
	public void SetPixels(Color[] colors, int miplevel) { }

	// RVA: 0x2AF8B60 Offset: 0x2AF8B60 VA: 0x2AF8B60
	public void SetPixels(Color[] colors) { }

	// RVA: 0x2AF8BB4 Offset: 0x2AF8BB4 VA: 0x2AF8BB4
	public void .ctor(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB7548 Offset: 0xDB7548 VA: 0xDB7548
	// RVA: 0x2AF8C3C Offset: 0x2AF8C3C VA: 0x2AF8C3C
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x2AF8CEC Offset: 0x2AF8CEC VA: 0x2AF8CEC
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	// RVA: 0x2AF8DCC Offset: 0x2AF8DCC VA: 0x2AF8DCC
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, int mipCount) { }

	// RVA: 0x2AF8ED4 Offset: 0x2AF8ED4 VA: 0x2AF8ED4
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }

	// RVA: 0x2AF8EF4 Offset: 0x2AF8EF4 VA: 0x2AF8EF4
	public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }

	// RVA: 0x2AF8F9C Offset: 0x2AF8F9C VA: 0x2AF8F9C
	public void Apply() { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE6B0 Offset: 0xDAE6B0 VA: 0xDAE6B0

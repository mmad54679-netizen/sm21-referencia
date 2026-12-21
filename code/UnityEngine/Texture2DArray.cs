// namespace: UnityEngine
// kind: class
// source: dump.cs lines 268936-268979

public sealed class Texture2DArray : Texture // TypeDefIndex: 3912
{
	// Properties
	public static int allSlices { get; }
	public override bool isReadable { get; }

	// Methods

	[NativeNameAttribute] // RVA: 0xDB7558 Offset: 0xDB7558 VA: 0xDB7558
	// RVA: 0x2AF83A4 Offset: 0x2AF83A4 VA: 0x2AF83A4
	public static int get_allSlices() { }

	// RVA: 0x2AF83D8 Offset: 0x2AF83D8 VA: 0x2AF83D8 Slot: 11
	public override bool get_isReadable() { }

	[FreeFunctionAttribute] // RVA: 0xDB7590 Offset: 0xDB7590 VA: 0xDB7590
	// RVA: 0x2AF8418 Offset: 0x2AF8418 VA: 0x2AF8418
	private static bool Internal_CreateImpl(Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x2AF84A0 Offset: 0x2AF84A0 VA: 0x2AF84A0
	private static void Internal_Create(Texture2DArray mono, int w, int h, int d, int mipCount, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x2AF858C Offset: 0x2AF858C VA: 0x2AF858C
	public void .ctor(int width, int height, int depth, DefaultFormat format, TextureCreationFlags flags) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB75C8 Offset: 0xDB75C8 VA: 0xDB75C8
	// RVA: 0x2AF8614 Offset: 0x2AF8614 VA: 0x2AF8614
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags) { }

	// RVA: 0x2AF86C4 Offset: 0x2AF86C4 VA: 0x2AF86C4
	public void .ctor(int width, int height, int depth, GraphicsFormat format, TextureCreationFlags flags, int mipCount) { }

	// RVA: 0x2AF87A4 Offset: 0x2AF87A4 VA: 0x2AF87A4
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, int mipCount, bool linear) { }

	// RVA: 0x2AF88B4 Offset: 0x2AF88B4 VA: 0x2AF88B4
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain, bool linear) { }

	// RVA: 0x2AF88D8 Offset: 0x2AF88D8 VA: 0x2AF88D8
	public void .ctor(int width, int height, int depth, TextureFormat textureFormat, bool mipChain) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE6E8 Offset: 0xDAE6E8 VA: 0xDAE6E8

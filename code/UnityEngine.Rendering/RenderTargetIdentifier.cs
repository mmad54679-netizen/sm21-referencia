// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 278958-279014

public struct RenderTargetIdentifier : IEquatable<RenderTargetIdentifier> // TypeDefIndex: 4248
{
	// Fields
	private BuiltinRenderTextureType m_Type; // 0x0
	private int m_NameID; // 0x4
	private int m_InstanceID; // 0x8
	private IntPtr m_BufferPointer; // 0x10
	private int m_MipLevel; // 0x18
	private CubemapFace m_CubeFace; // 0x1C
	private int m_DepthSlice; // 0x20

	// Methods

	// RVA: 0xF5472C Offset: 0xF5472C VA: 0xF5472C
	public void .ctor(BuiltinRenderTextureType type) { }

	// RVA: 0xF54794 Offset: 0xF54794 VA: 0xF54794
	public void .ctor(int nameID) { }

	// RVA: 0xF547FC Offset: 0xF547FC VA: 0xF547FC
	public void .ctor(int nameID, int mipLevel = 0, CubemapFace cubeFace = -1, int depthSlice = 0) { }

	// RVA: 0xF54874 Offset: 0xF54874 VA: 0xF54874
	public void .ctor(RenderTargetIdentifier renderTargetIdentifier, int mipLevel, CubemapFace cubeFace = -1, int depthSlice = 0) { }

	// RVA: 0xF54898 Offset: 0xF54898 VA: 0xF54898
	public void .ctor(Texture tex) { }

	// RVA: 0x22FD08C Offset: 0x22FD08C VA: 0x22FD08C
	public static RenderTargetIdentifier op_Implicit(BuiltinRenderTextureType type) { }

	// RVA: 0x22FD0F8 Offset: 0x22FD0F8 VA: 0x22FD0F8
	public static RenderTargetIdentifier op_Implicit(int nameID) { }

	// RVA: 0x22FD15C Offset: 0x22FD15C VA: 0x22FD15C
	public static RenderTargetIdentifier op_Implicit(Texture tex) { }

	// RVA: 0xF548A0 Offset: 0xF548A0 VA: 0xF548A0 Slot: 3
	public override string ToString() { }

	// RVA: 0xF548A8 Offset: 0xF548A8 VA: 0xF548A8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF548B0 Offset: 0xF548B0 VA: 0xF548B0 Slot: 4
	public bool Equals(RenderTargetIdentifier rhs) { }

	// RVA: 0xF548E8 Offset: 0xF548E8 VA: 0xF548E8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x22FD4C4 Offset: 0x22FD4C4 VA: 0x22FD4C4
	public static bool op_Equality(RenderTargetIdentifier lhs, RenderTargetIdentifier rhs) { }

	// RVA: 0x22FD4F8 Offset: 0x22FD4F8 VA: 0x22FD4F8
	public static bool op_Inequality(RenderTargetIdentifier lhs, RenderTargetIdentifier rhs) { }
}

// Namespace: UnityEngine.Rendering

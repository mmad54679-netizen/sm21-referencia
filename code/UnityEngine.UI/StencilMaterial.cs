// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 302255-302283

public static class StencilMaterial // TypeDefIndex: 4811
{
	// Fields
	private static List<StencilMaterial.MatEntry> m_List; // 0x0

	// Methods

	[EditorBrowsableAttribute] // RVA: 0xDED178 Offset: 0xDED178 VA: 0xDED178
	[ObsoleteAttribute] // RVA: 0xDED178 Offset: 0xDED178 VA: 0xDED178
	// RVA: 0x2B60920 Offset: 0x2B60920 VA: 0x2B60920
	public static Material Add(Material baseMat, int stencilID) { }

	// RVA: 0x2B60928 Offset: 0x2B60928 VA: 0x2B60928
	public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask) { }

	// RVA: 0x2B609C4 Offset: 0x2B609C4 VA: 0x2B609C4
	public static Material Add(Material baseMat, int stencilID, StencilOp operation, CompareFunction compareFunction, ColorWriteMask colorWriteMask, int readMask, int writeMask) { }

	// RVA: 0x2B611F8 Offset: 0x2B611F8 VA: 0x2B611F8
	public static void Remove(Material customMat) { }

	// RVA: 0x2B613B0 Offset: 0x2B613B0 VA: 0x2B613B0
	public static void ClearAll() { }

	// RVA: 0x2B614C8 Offset: 0x2B614C8 VA: 0x2B614C8
	private static void .cctor() { }
}

// Namespace: 

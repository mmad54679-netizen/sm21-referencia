// namespace: TMPro
// kind: class
// source: dump.cs lines 396402-396491

public class TMP_TextInfo // TypeDefIndex: 7160
{
	// Fields
	private static Vector2 k_InfinityVectorPositive; // 0x0
	private static Vector2 k_InfinityVectorNegative; // 0x8
	public TMP_Text textComponent; // 0x10
	public int characterCount; // 0x18
	public int spriteCount; // 0x1C
	public int spaceCount; // 0x20
	public int wordCount; // 0x24
	public int linkCount; // 0x28
	public int lineCount; // 0x2C
	public int pageCount; // 0x30
	public int materialCount; // 0x34
	public TMP_CharacterInfo[] characterInfo; // 0x38
	public TMP_WordInfo[] wordInfo; // 0x40
	public TMP_LinkInfo[] linkInfo; // 0x48
	public TMP_LineInfo[] lineInfo; // 0x50
	public TMP_PageInfo[] pageInfo; // 0x58
	public TMP_MeshInfo[] meshInfo; // 0x60
	private TMP_MeshInfo[] m_CachedMeshInfo; // 0x68

	// Methods

	// RVA: 0x1A2A534 Offset: 0x1A2A534 VA: 0x1A2A534
	public void .ctor() { }

	// RVA: 0x1A2A610 Offset: 0x1A2A610 VA: 0x1A2A610
	public void .ctor(TMP_Text textComponent) { }

	// RVA: 0x1A2A740 Offset: 0x1A2A740 VA: 0x1A2A740
	public void Clear() { }

	// RVA: 0x1A2A7A4 Offset: 0x1A2A7A4 VA: 0x1A2A7A4
	public void ClearMeshInfo(bool updateMesh) { }

	// RVA: 0x1A2A824 Offset: 0x1A2A824 VA: 0x1A2A824
	public void ClearAllMeshInfo() { }

	// RVA: 0x1A2A8A0 Offset: 0x1A2A8A0 VA: 0x1A2A8A0
	public void ResetVertexLayout(bool isVolumetric) { }

	// RVA: 0x1A2A924 Offset: 0x1A2A924 VA: 0x1A2A924
	public void ClearUnusedVertices(MaterialReference[] materials) { }

	// RVA: 0x1A2A9A0 Offset: 0x1A2A9A0 VA: 0x1A2A9A0
	public void ClearLineInfo() { }

	// RVA: 0x1A2ABA0 Offset: 0x1A2ABA0 VA: 0x1A2ABA0
	public TMP_MeshInfo[] CopyMeshInfoVertexData() { }

	// RVA: -1 Offset: -1
	public static void Resize<T>(ref T[] array, int size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1933BF4 Offset: 0x1933BF4 VA: 0x1933BF4
	|-TMP_TextInfo.Resize<object>
	|-TMP_TextInfo.Resize<TMP_SubMesh>
	|-TMP_TextInfo.Resize<TMP_SubMeshUI>
	|
	|-RVA: 0x1933E54 Offset: 0x1933E54 VA: 0x1933E54
	|-TMP_TextInfo.Resize<TMP_LinkInfo>
	|
	|-RVA: 0x19340B4 Offset: 0x19340B4 VA: 0x19340B4
	|-TMP_TextInfo.Resize<TMP_WordInfo>
	*/

	// RVA: -1 Offset: -1
	public static void Resize<T>(ref T[] array, int size, bool isBlockAllocated) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1933C94 Offset: 0x1933C94 VA: 0x1933C94
	|-TMP_TextInfo.Resize<object>
	|-TMP_TextInfo.Resize<Material>
	|
	|-RVA: 0x1933D74 Offset: 0x1933D74 VA: 0x1933D74
	|-TMP_TextInfo.Resize<TMP_CharacterInfo>
	|
	|-RVA: 0x1933EF4 Offset: 0x1933EF4 VA: 0x1933EF4
	|-TMP_TextInfo.Resize<TMP_MeshInfo>
	|
	|-RVA: 0x1933FD4 Offset: 0x1933FD4 VA: 0x1933FD4
	|-TMP_TextInfo.Resize<TMP_PageInfo>
	*/

	// RVA: 0x1A2AF6C Offset: 0x1A2AF6C VA: 0x1A2AF6C
	private static void .cctor() { }
}

// Namespace: TMPro

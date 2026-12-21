// namespace: TMPro
// kind: struct
// source: dump.cs lines 393474-393752

public struct TMP_RichTextTagStack<T> // TypeDefIndex: 7121
{
	// Fields
	public T[] m_ItemStack; // 0x0
	public int m_Index; // 0x0
	private int m_Capacity; // 0x0
	private T m_DefaultItem; // 0x0
	private const int k_DefaultCapacity = 4;

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] tagStack) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF3C Offset: 0xF4BF3C VA: 0xF4BF3C
	|-TMP_RichTextTagStack<int>..ctor
	|
	|-RVA: 0xF4BFB0 Offset: 0xF4BFB0 VA: 0xF4BFB0
	|-TMP_RichTextTagStack<Int32Enum>..ctor
	|-TMP_RichTextTagStack<TextAlignmentOptions>..ctor
	|
	|-RVA: 0xF4C024 Offset: 0xF4C024 VA: 0xF4C024
	|-TMP_RichTextTagStack<object>..ctor
	|-TMP_RichTextTagStack<TMP_ColorGradient>..ctor
	|
	|-RVA: 0xF4C098 Offset: 0xF4C098 VA: 0xF4C098
	|-TMP_RichTextTagStack<float>..ctor
	|
	|-RVA: 0xF4C10C Offset: 0xF4C10C VA: 0xF4C10C
	|-TMP_RichTextTagStack<MaterialReference>..ctor
	|
	|-RVA: 0xF4C228 Offset: 0xF4C228 VA: 0xF4C228
	|-TMP_RichTextTagStack<Color32>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF60 Offset: 0xF4BF60 VA: 0xF4BF60
	|-TMP_RichTextTagStack<int>..ctor
	|
	|-RVA: 0xF4BFD4 Offset: 0xF4BFD4 VA: 0xF4BFD4
	|-TMP_RichTextTagStack<Int32Enum>..ctor
	|-TMP_RichTextTagStack<FontWeight>..ctor
	|
	|-RVA: 0xF4C048 Offset: 0xF4C048 VA: 0xF4C048
	|-TMP_RichTextTagStack<object>..ctor
	|
	|-RVA: 0xF4C0BC Offset: 0xF4C0BC VA: 0xF4C0BC
	|-TMP_RichTextTagStack<float>..ctor
	|
	|-RVA: 0xF4C13C Offset: 0xF4C13C VA: 0xF4C13C
	|-TMP_RichTextTagStack<MaterialReference>..ctor
	|
	|-RVA: 0xF4C24C Offset: 0xF4C24C VA: 0xF4C24C
	|-TMP_RichTextTagStack<Color32>..ctor
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF68 Offset: 0xF4BF68 VA: 0xF4BF68
	|-TMP_RichTextTagStack<int>.Clear
	|
	|-RVA: 0xF4BFDC Offset: 0xF4BFDC VA: 0xF4BFDC
	|-TMP_RichTextTagStack<Int32Enum>.Clear
	|
	|-RVA: 0xF4C050 Offset: 0xF4C050 VA: 0xF4C050
	|-TMP_RichTextTagStack<object>.Clear
	|
	|-RVA: 0xF4C0C4 Offset: 0xF4C0C4 VA: 0xF4C0C4
	|-TMP_RichTextTagStack<float>.Clear
	|
	|-RVA: 0xF4C144 Offset: 0xF4C144 VA: 0xF4C144
	|-TMP_RichTextTagStack<MaterialReference>.Clear
	|
	|-RVA: 0xF4C254 Offset: 0xF4C254 VA: 0xF4C254
	|-TMP_RichTextTagStack<Color32>.Clear
	*/

	// RVA: -1 Offset: -1
	public void SetDefault(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF70 Offset: 0xF4BF70 VA: 0xF4BF70
	|-TMP_RichTextTagStack<int>.SetDefault
	|
	|-RVA: 0xF4BFE4 Offset: 0xF4BFE4 VA: 0xF4BFE4
	|-TMP_RichTextTagStack<Int32Enum>.SetDefault
	|-TMP_RichTextTagStack<FontWeight>.SetDefault
	|-TMP_RichTextTagStack<TextAlignmentOptions>.SetDefault
	|
	|-RVA: 0xF4C058 Offset: 0xF4C058 VA: 0xF4C058
	|-TMP_RichTextTagStack<object>.SetDefault
	|-TMP_RichTextTagStack<TMP_ColorGradient>.SetDefault
	|
	|-RVA: 0xF4C0CC Offset: 0xF4C0CC VA: 0xF4C0CC
	|-TMP_RichTextTagStack<float>.SetDefault
	|
	|-RVA: 0xF4C14C Offset: 0xF4C14C VA: 0xF4C14C
	|-TMP_RichTextTagStack<MaterialReference>.SetDefault
	|
	|-RVA: 0xF4C25C Offset: 0xF4C25C VA: 0xF4C25C
	|-TMP_RichTextTagStack<Color32>.SetDefault
	*/

	// RVA: -1 Offset: -1
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF78 Offset: 0xF4BF78 VA: 0xF4BF78
	|-TMP_RichTextTagStack<int>.Add
	|
	|-RVA: 0xF4BFEC Offset: 0xF4BFEC VA: 0xF4BFEC
	|-TMP_RichTextTagStack<Int32Enum>.Add
	|-TMP_RichTextTagStack<FontWeight>.Add
	|-TMP_RichTextTagStack<TextAlignmentOptions>.Add
	|
	|-RVA: 0xF4C060 Offset: 0xF4C060 VA: 0xF4C060
	|-TMP_RichTextTagStack<object>.Add
	|-TMP_RichTextTagStack<TMP_ColorGradient>.Add
	|
	|-RVA: 0xF4C0D4 Offset: 0xF4C0D4 VA: 0xF4C0D4
	|-TMP_RichTextTagStack<float>.Add
	|
	|-RVA: 0xF4C188 Offset: 0xF4C188 VA: 0xF4C188
	|-TMP_RichTextTagStack<MaterialReference>.Add
	|
	|-RVA: 0xF4C268 Offset: 0xF4C268 VA: 0xF4C268
	|-TMP_RichTextTagStack<Color32>.Add
	*/

	// RVA: -1 Offset: -1
	public T Remove() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF80 Offset: 0xF4BF80 VA: 0xF4BF80
	|-TMP_RichTextTagStack<int>.Remove
	|
	|-RVA: 0xF4BFF4 Offset: 0xF4BFF4 VA: 0xF4BFF4
	|-TMP_RichTextTagStack<Int32Enum>.Remove
	|-TMP_RichTextTagStack<FontWeight>.Remove
	|-TMP_RichTextTagStack<TextAlignmentOptions>.Remove
	|
	|-RVA: 0xF4C068 Offset: 0xF4C068 VA: 0xF4C068
	|-TMP_RichTextTagStack<object>.Remove
	|-TMP_RichTextTagStack<TMP_ColorGradient>.Remove
	|
	|-RVA: 0xF4C0DC Offset: 0xF4C0DC VA: 0xF4C0DC
	|-TMP_RichTextTagStack<float>.Remove
	|
	|-RVA: 0xF4C1C4 Offset: 0xF4C1C4 VA: 0xF4C1C4
	|-TMP_RichTextTagStack<MaterialReference>.Remove
	|
	|-RVA: 0xF4C274 Offset: 0xF4C274 VA: 0xF4C274
	|-TMP_RichTextTagStack<Color32>.Remove
	*/

	// RVA: -1 Offset: -1
	public void Push(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF88 Offset: 0xF4BF88 VA: 0xF4BF88
	|-TMP_RichTextTagStack<int>.Push
	|
	|-RVA: 0xF4BFFC Offset: 0xF4BFFC VA: 0xF4BFFC
	|-TMP_RichTextTagStack<Int32Enum>.Push
	|
	|-RVA: 0xF4C070 Offset: 0xF4C070 VA: 0xF4C070
	|-TMP_RichTextTagStack<object>.Push
	|
	|-RVA: 0xF4C0E4 Offset: 0xF4C0E4 VA: 0xF4C0E4
	|-TMP_RichTextTagStack<float>.Push
	|
	|-RVA: 0xF4C1CC Offset: 0xF4C1CC VA: 0xF4C1CC
	|-TMP_RichTextTagStack<MaterialReference>.Push
	|
	|-RVA: 0xF4C290 Offset: 0xF4C290 VA: 0xF4C290
	|-TMP_RichTextTagStack<Color32>.Push
	*/

	// RVA: -1 Offset: -1
	public T Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF90 Offset: 0xF4BF90 VA: 0xF4BF90
	|-TMP_RichTextTagStack<int>.Pop
	|
	|-RVA: 0xF4C004 Offset: 0xF4C004 VA: 0xF4C004
	|-TMP_RichTextTagStack<Int32Enum>.Pop
	|
	|-RVA: 0xF4C078 Offset: 0xF4C078 VA: 0xF4C078
	|-TMP_RichTextTagStack<object>.Pop
	|
	|-RVA: 0xF4C0EC Offset: 0xF4C0EC VA: 0xF4C0EC
	|-TMP_RichTextTagStack<float>.Pop
	|
	|-RVA: 0xF4C208 Offset: 0xF4C208 VA: 0xF4C208
	|-TMP_RichTextTagStack<MaterialReference>.Pop
	|
	|-RVA: 0xF4C29C Offset: 0xF4C29C VA: 0xF4C29C
	|-TMP_RichTextTagStack<Color32>.Pop
	*/

	// RVA: -1 Offset: -1
	public T Peek() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BF98 Offset: 0xF4BF98 VA: 0xF4BF98
	|-TMP_RichTextTagStack<int>.Peek
	|
	|-RVA: 0xF4C00C Offset: 0xF4C00C VA: 0xF4C00C
	|-TMP_RichTextTagStack<Int32Enum>.Peek
	|-TMP_RichTextTagStack<FontWeight>.Peek
	|
	|-RVA: 0xF4C080 Offset: 0xF4C080 VA: 0xF4C080
	|-TMP_RichTextTagStack<object>.Peek
	|
	|-RVA: 0xF4C0F4 Offset: 0xF4C0F4 VA: 0xF4C0F4
	|-TMP_RichTextTagStack<float>.Peek
	|
	|-RVA: 0xF4C210 Offset: 0xF4C210 VA: 0xF4C210
	|-TMP_RichTextTagStack<MaterialReference>.Peek
	|
	|-RVA: 0xF4C2B8 Offset: 0xF4C2B8 VA: 0xF4C2B8
	|-TMP_RichTextTagStack<Color32>.Peek
	*/

	// RVA: -1 Offset: -1
	public T CurrentItem() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BFA0 Offset: 0xF4BFA0 VA: 0xF4BFA0
	|-TMP_RichTextTagStack<int>.CurrentItem
	|
	|-RVA: 0xF4C014 Offset: 0xF4C014 VA: 0xF4C014
	|-TMP_RichTextTagStack<Int32Enum>.CurrentItem
	|
	|-RVA: 0xF4C088 Offset: 0xF4C088 VA: 0xF4C088
	|-TMP_RichTextTagStack<object>.CurrentItem
	|
	|-RVA: 0xF4C0FC Offset: 0xF4C0FC VA: 0xF4C0FC
	|-TMP_RichTextTagStack<float>.CurrentItem
	|
	|-RVA: 0xF4C218 Offset: 0xF4C218 VA: 0xF4C218
	|-TMP_RichTextTagStack<MaterialReference>.CurrentItem
	|
	|-RVA: 0xF4C2D4 Offset: 0xF4C2D4 VA: 0xF4C2D4
	|-TMP_RichTextTagStack<Color32>.CurrentItem
	*/

	// RVA: -1 Offset: -1
	public T PreviousItem() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF4BFA8 Offset: 0xF4BFA8 VA: 0xF4BFA8
	|-TMP_RichTextTagStack<int>.PreviousItem
	|
	|-RVA: 0xF4C01C Offset: 0xF4C01C VA: 0xF4C01C
	|-TMP_RichTextTagStack<Int32Enum>.PreviousItem
	|
	|-RVA: 0xF4C090 Offset: 0xF4C090 VA: 0xF4C090
	|-TMP_RichTextTagStack<object>.PreviousItem
	|
	|-RVA: 0xF4C104 Offset: 0xF4C104 VA: 0xF4C104
	|-TMP_RichTextTagStack<float>.PreviousItem
	|
	|-RVA: 0xF4C220 Offset: 0xF4C220 VA: 0xF4C220
	|-TMP_RichTextTagStack<MaterialReference>.PreviousItem
	|
	|-RVA: 0xF4C2F0 Offset: 0xF4C2F0 VA: 0xF4C2F0
	|-TMP_RichTextTagStack<Color32>.PreviousItem
	*/
}

// Namespace: TMPro

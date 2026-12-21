// namespace: UnityEngine
// kind: class
// source: dump.cs lines 268571-268674

public class Texture : Object // TypeDefIndex: 3908
{
	// Fields
	public static readonly int GenerateAllMips; // 0x0

	// Properties
	public virtual GraphicsFormat graphicsFormat { get; }
	public virtual int width { get; set; }
	public virtual int height { get; set; }
	public virtual TextureDimension dimension { get; set; }
	public virtual bool isReadable { get; }
	public TextureWrapMode wrapMode { get; set; }
	public FilterMode filterMode { get; set; }
	public int anisoLevel { get; set; }
	public float mipMapBias { get; set; }
	public Vector2 texelSize { get; }

	// Methods

	// RVA: 0x2AF65C8 Offset: 0x2AF65C8 VA: 0x2AF65C8
	protected void .ctor() { }

	// RVA: 0x2AF6630 Offset: 0x2AF6630 VA: 0x2AF6630 Slot: 4
	public virtual GraphicsFormat get_graphicsFormat() { }

	// RVA: 0x2AF6638 Offset: 0x2AF6638 VA: 0x2AF6638
	private int GetDataWidth() { }

	// RVA: 0x2AF6678 Offset: 0x2AF6678 VA: 0x2AF6678
	private int GetDataHeight() { }

	// RVA: 0x2AF66B8 Offset: 0x2AF66B8 VA: 0x2AF66B8
	private TextureDimension GetDimension() { }

	// RVA: 0x2AF66F8 Offset: 0x2AF66F8 VA: 0x2AF66F8 Slot: 5
	public virtual int get_width() { }

	// RVA: 0x2AF6738 Offset: 0x2AF6738 VA: 0x2AF6738 Slot: 6
	public virtual void set_width(int value) { }

	// RVA: 0x2AF6798 Offset: 0x2AF6798 VA: 0x2AF6798 Slot: 7
	public virtual int get_height() { }

	// RVA: 0x2AF67D8 Offset: 0x2AF67D8 VA: 0x2AF67D8 Slot: 8
	public virtual void set_height(int value) { }

	// RVA: 0x2AF6838 Offset: 0x2AF6838 VA: 0x2AF6838 Slot: 9
	public virtual TextureDimension get_dimension() { }

	// RVA: 0x2AF6878 Offset: 0x2AF6878 VA: 0x2AF6878 Slot: 10
	public virtual void set_dimension(TextureDimension value) { }

	// RVA: 0x2AF68D8 Offset: 0x2AF68D8 VA: 0x2AF68D8 Slot: 11
	public virtual bool get_isReadable() { }

	[NativeNameAttribute] // RVA: 0xDB706C Offset: 0xDB706C VA: 0xDB706C
	// RVA: 0x2AF6918 Offset: 0x2AF6918 VA: 0x2AF6918
	public TextureWrapMode get_wrapMode() { }

	// RVA: 0x2AF6958 Offset: 0x2AF6958 VA: 0x2AF6958
	public void set_wrapMode(TextureWrapMode value) { }

	// RVA: 0x2AF69A8 Offset: 0x2AF69A8 VA: 0x2AF69A8
	public FilterMode get_filterMode() { }

	// RVA: 0x2AF69E8 Offset: 0x2AF69E8 VA: 0x2AF69E8
	public void set_filterMode(FilterMode value) { }

	// RVA: 0x2AF6A38 Offset: 0x2AF6A38 VA: 0x2AF6A38
	public int get_anisoLevel() { }

	// RVA: 0x2AF6A78 Offset: 0x2AF6A78 VA: 0x2AF6A78
	public void set_anisoLevel(int value) { }

	// RVA: 0x2AF6AC8 Offset: 0x2AF6AC8 VA: 0x2AF6AC8
	public float get_mipMapBias() { }

	// RVA: 0x2AF6B08 Offset: 0x2AF6B08 VA: 0x2AF6B08
	public void set_mipMapBias(float value) { }

	[NativeNameAttribute] // RVA: 0xDB70A4 Offset: 0xDB70A4 VA: 0xDB70A4
	// RVA: 0x2AF6B58 Offset: 0x2AF6B58 VA: 0x2AF6B58
	public Vector2 get_texelSize() { }

	// RVA: 0x2AF6C00 Offset: 0x2AF6C00 VA: 0x2AF6C00
	internal bool ValidateFormat(TextureFormat format) { }

	// RVA: 0x2AF6D68 Offset: 0x2AF6D68 VA: 0x2AF6D68
	internal bool ValidateFormat(GraphicsFormat format, FormatUsage usage) { }

	// RVA: 0x2AF6ED0 Offset: 0x2AF6ED0 VA: 0x2AF6ED0
	internal UnityException CreateNonReadableException(Texture t) { }

	// RVA: 0x2AF6FF0 Offset: 0x2AF6FF0 VA: 0x2AF6FF0
	private static void .cctor() { }

	// RVA: 0x2AF6BB0 Offset: 0x2AF6BB0 VA: 0x2AF6BB0
	private void get_texelSize_Injected(out Vector2 ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAE5A8 Offset: 0xDAE5A8 VA: 0xDAE5A8
[NativeHeaderAttribute] // RVA: 0xDAE5A8 Offset: 0xDAE5A8 VA: 0xDAE5A8
[UsedByNativeCodeAttribute] // RVA: 0xDAE5A8 Offset: 0xDAE5A8 VA: 0xDAE5A8

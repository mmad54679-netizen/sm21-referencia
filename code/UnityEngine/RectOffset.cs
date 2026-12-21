// namespace: UnityEngine
// kind: class
// source: dump.cs lines 266168-266255

public class RectOffset // TypeDefIndex: 3849
{
	// Fields
	[VisibleToOtherModulesAttribute] // RVA: 0xDB26A4 Offset: 0xDB26A4 VA: 0xDB26A4
	internal IntPtr m_Ptr; // 0x10
	private readonly object m_SourceStyle; // 0x18

	// Properties
	[NativePropertyAttribute] // RVA: 0xDBE14C Offset: 0xDBE14C VA: 0xDBE14C
	public int left { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE18C Offset: 0xDBE18C VA: 0xDBE18C
	public int right { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE1CC Offset: 0xDBE1CC VA: 0xDBE1CC
	public int top { get; set; }
	[NativePropertyAttribute] // RVA: 0xDBE20C Offset: 0xDBE20C VA: 0xDBE20C
	public int bottom { get; set; }
	public int horizontal { get; }
	public int vertical { get; }

	// Methods

	// RVA: 0x24E41BC Offset: 0x24E41BC VA: 0x24E41BC
	public void .ctor() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDB5918 Offset: 0xDB5918 VA: 0xDB5918
	// RVA: 0x24E423C Offset: 0x24E423C VA: 0x24E423C
	internal void .ctor(object sourceStyle, IntPtr source) { }

	// RVA: 0x24E4274 Offset: 0x24E4274 VA: 0x24E4274 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x24E4374 Offset: 0x24E4374 VA: 0x24E4374
	public void .ctor(int left, int right, int top, int bottom) { }

	// RVA: 0x24E45CC Offset: 0x24E45CC VA: 0x24E45CC Slot: 3
	public override string ToString() { }

	// RVA: 0x24E42E8 Offset: 0x24E42E8 VA: 0x24E42E8
	private void Destroy() { }

	[ThreadAndSerializationSafeAttribute] // RVA: 0xDB5990 Offset: 0xDB5990 VA: 0xDB5990
	// RVA: 0x24E4208 Offset: 0x24E4208 VA: 0x24E4208
	private static IntPtr InternalCreate() { }

	[ThreadAndSerializationSafeAttribute] // RVA: 0xDB59A0 Offset: 0xDB59A0 VA: 0xDB59A0
	// RVA: 0x24E4910 Offset: 0x24E4910 VA: 0x24E4910
	private static void InternalDestroy(IntPtr ptr) { }

	// RVA: 0x24E4810 Offset: 0x24E4810 VA: 0x24E4810
	public int get_left() { }

	// RVA: 0x24E448C Offset: 0x24E448C VA: 0x24E448C
	public void set_left(int value) { }

	// RVA: 0x24E4850 Offset: 0x24E4850 VA: 0x24E4850
	public int get_right() { }

	// RVA: 0x24E44DC Offset: 0x24E44DC VA: 0x24E44DC
	public void set_right(int value) { }

	// RVA: 0x24E4890 Offset: 0x24E4890 VA: 0x24E4890
	public int get_top() { }

	// RVA: 0x24E452C Offset: 0x24E452C VA: 0x24E452C
	public void set_top(int value) { }

	// RVA: 0x24E48D0 Offset: 0x24E48D0 VA: 0x24E48D0
	public int get_bottom() { }

	// RVA: 0x24E457C Offset: 0x24E457C VA: 0x24E457C
	public void set_bottom(int value) { }

	// RVA: 0x24E4950 Offset: 0x24E4950 VA: 0x24E4950
	public int get_horizontal() { }

	// RVA: 0x24E4990 Offset: 0x24E4990 VA: 0x24E4990
	public int get_vertical() { }

	// RVA: 0x24E49D0 Offset: 0x24E49D0 VA: 0x24E49D0
	public Rect Remove(Rect rect) { }

	// RVA: 0x24E4A38 Offset: 0x24E4A38 VA: 0x24E4A38
	private void Remove_Injected(ref Rect rect, out Rect ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAD898 Offset: 0xDAD898 VA: 0xDAD898
[StaticAccessorAttribute] // RVA: 0xDAD898 Offset: 0xDAD898 VA: 0xDAD898

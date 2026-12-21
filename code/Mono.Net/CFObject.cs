// namespace: Mono.Net
// kind: class
// source: dump.cs lines 208749-208809

internal class CFObject : IDisposable // TypeDefIndex: 2505
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA41BC Offset: 0xDA41BC VA: 0xDA41BC
	private IntPtr <Handle>k__BackingField; // 0x10

	// Properties
	public IntPtr Handle { get; set; }

	// Methods

	// RVA: 0x1CF1284 Offset: 0x1CF1284 VA: 0x1CF1284
	public static extern IntPtr dlopen(string path, int mode) { }

	// RVA: 0x1CF42A8 Offset: 0x1CF42A8 VA: 0x1CF42A8
	private static extern IntPtr dlsym(IntPtr handle, string symbol) { }

	// RVA: 0x1CF1330 Offset: 0x1CF1330 VA: 0x1CF1330
	public static extern void dlclose(IntPtr handle) { }

	// RVA: 0x1CF132C Offset: 0x1CF132C VA: 0x1CF132C
	public static IntPtr GetIndirect(IntPtr handle, string symbol) { }

	// RVA: 0x1CF4354 Offset: 0x1CF4354 VA: 0x1CF4354
	public static IntPtr GetCFObjectHandle(IntPtr handle, string symbol) { }

	// RVA: 0x1CF1168 Offset: 0x1CF1168 VA: 0x1CF1168
	public void .ctor(IntPtr handle, bool own) { }

	// RVA: 0x1CF4404 Offset: 0x1CF4404 VA: 0x1CF4404 Slot: 1
	protected override void Finalize() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA45B4 Offset: 0xDA45B4 VA: 0xDA45B4
	// RVA: 0x1CF4478 Offset: 0x1CF4478 VA: 0x1CF4478 Slot: 5
	public IntPtr get_Handle() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA45C4 Offset: 0xDA45C4 VA: 0xDA45C4
	// RVA: 0x1CF4480 Offset: 0x1CF4480 VA: 0x1CF4480
	private void set_Handle(IntPtr value) { }

	// RVA: 0x1CF4488 Offset: 0x1CF4488 VA: 0x1CF4488
	internal static extern IntPtr CFRetain(IntPtr handle) { }

	// RVA: 0x1CF43FC Offset: 0x1CF43FC VA: 0x1CF43FC
	private void Retain() { }

	// RVA: 0x1CF4504 Offset: 0x1CF4504 VA: 0x1CF4504
	internal static extern void CFRelease(IntPtr handle) { }

	// RVA: 0x1CF4584 Offset: 0x1CF4584 VA: 0x1CF4584
	private void Release() { }

	// RVA: 0x1CF458C Offset: 0x1CF458C VA: 0x1CF458C Slot: 6
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1CF22F0 Offset: 0x1CF22F0 VA: 0x1CF22F0 Slot: 4
	public void Dispose() { }
}

// Namespace: Mono.Net
[DefaultMemberAttribute] // RVA: 0xDA2C5C Offset: 0xDA2C5C VA: 0xDA2C5C

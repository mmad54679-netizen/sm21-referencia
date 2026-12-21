// namespace: Mono.Net
// kind: class
// source: dump.cs lines 208954-208995

internal class CFRunLoop : CFObject // TypeDefIndex: 2513
{
	// Properties
	public static CFRunLoop CurrentRunLoop { get; }

	// Methods

	// RVA: 0x1CF4C90 Offset: 0x1CF4C90 VA: 0x1CF4C90
	private static extern void CFRunLoopAddSource(IntPtr rl, IntPtr source, IntPtr mode) { }

	// RVA: 0x1CF4D28 Offset: 0x1CF4D28 VA: 0x1CF4D28
	private static extern void CFRunLoopRemoveSource(IntPtr rl, IntPtr source, IntPtr mode) { }

	// RVA: 0x1CF4DC0 Offset: 0x1CF4DC0 VA: 0x1CF4DC0
	private static extern int CFRunLoopRunInMode(IntPtr mode, double seconds, bool returnAfterSourceHandled) { }

	// RVA: 0x1CF4E60 Offset: 0x1CF4E60 VA: 0x1CF4E60
	private static extern IntPtr CFRunLoopGetCurrent() { }

	// RVA: 0x1CF4ED4 Offset: 0x1CF4ED4 VA: 0x1CF4ED4
	private static extern void CFRunLoopStop(IntPtr rl) { }

	// RVA: 0x1CF4F54 Offset: 0x1CF4F54 VA: 0x1CF4F54
	public void .ctor(IntPtr handle, bool own) { }

	// RVA: 0x1CF2710 Offset: 0x1CF2710 VA: 0x1CF2710
	public static CFRunLoop get_CurrentRunLoop() { }

	// RVA: 0x1CF285C Offset: 0x1CF285C VA: 0x1CF285C
	public void AddSource(IntPtr source, CFString mode) { }

	// RVA: 0x1CF2894 Offset: 0x1CF2894 VA: 0x1CF2894
	public void RemoveSource(IntPtr source, CFString mode) { }

	// RVA: 0x1CF2878 Offset: 0x1CF2878 VA: 0x1CF2878
	public int RunInMode(CFString mode, double seconds, bool returnAfterSourceHandled) { }

	// RVA: 0x1CF3104 Offset: 0x1CF3104 VA: 0x1CF3104
	public void Stop() { }
}

// Namespace: Mono.Net

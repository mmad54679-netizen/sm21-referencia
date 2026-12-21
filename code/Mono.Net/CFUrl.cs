// namespace: Mono.Net
// kind: class
// source: dump.cs lines 208939-208953

internal class CFUrl : CFObject // TypeDefIndex: 2512
{
	// Methods

	// RVA: 0x1CF5264 Offset: 0x1CF5264 VA: 0x1CF5264
	public void .ctor(IntPtr handle, bool own) { }

	// RVA: 0x1CF52B4 Offset: 0x1CF52B4 VA: 0x1CF52B4
	private static extern IntPtr CFURLCreateWithString(IntPtr allocator, IntPtr str, IntPtr baseURL) { }

	// RVA: 0x1CF24B8 Offset: 0x1CF24B8 VA: 0x1CF24B8
	public static CFUrl Create(string absolute) { }
}

// Namespace: Mono.Net

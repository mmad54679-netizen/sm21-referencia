// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 218071-218138

internal class DeflateStreamNative // TypeDefIndex: 2801
{
	// Fields
	private DeflateStreamNative.UnmanagedReadOrWrite feeder; // 0x10
	private Stream base_stream; // 0x18
	private DeflateStreamNative.SafeDeflateStreamHandle z_stream; // 0x20
	private GCHandle data; // 0x28
	private bool disposed; // 0x2C
	private byte[] io_buffer; // 0x30

	// Methods

	// RVA: 0x23A3220 Offset: 0x23A3220 VA: 0x23A3220
	private void .ctor() { }

	// RVA: 0x23A1470 Offset: 0x23A1470 VA: 0x23A1470
	public static DeflateStreamNative Create(Stream compressedStream, CompressionMode mode, bool gzip) { }

	// RVA: 0x23A32D8 Offset: 0x23A32D8 VA: 0x23A32D8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x23A1634 Offset: 0x23A1634 VA: 0x23A1634
	public void Dispose(bool disposing) { }

	// RVA: 0x23A1D04 Offset: 0x23A1D04 VA: 0x23A1D04
	public void Flush() { }

	// RVA: 0x23A1748 Offset: 0x23A1748 VA: 0x23A1748
	public int ReadZStream(IntPtr buffer, int length) { }

	// RVA: 0x23A19DC Offset: 0x23A19DC VA: 0x23A19DC
	public void WriteZStream(IntPtr buffer, int length) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDA4AB4 Offset: 0xDA4AB4 VA: 0xDA4AB4
	// RVA: 0x23A3088 Offset: 0x23A3088 VA: 0x23A3088
	private static int UnmanagedRead(IntPtr buffer, int length, IntPtr data) { }

	// RVA: 0x23A3580 Offset: 0x23A3580 VA: 0x23A3580
	private int UnmanagedRead(IntPtr buffer, int length) { }

	[MonoPInvokeCallbackAttribute] // RVA: 0xDA4B18 Offset: 0xDA4B18 VA: 0xDA4B18
	// RVA: 0x23A3154 Offset: 0x23A3154 VA: 0x23A3154
	private static int UnmanagedWrite(IntPtr buffer, int length, IntPtr data) { }

	// RVA: 0x23A36A0 Offset: 0x23A36A0 VA: 0x23A36A0
	private int UnmanagedWrite(IntPtr buffer, int length) { }

	// RVA: 0x23A33B4 Offset: 0x23A33B4 VA: 0x23A33B4
	private static void CheckResult(int result, string where) { }

	// RVA: 0x23A3238 Offset: 0x23A3238 VA: 0x23A3238
	private static extern DeflateStreamNative.SafeDeflateStreamHandle CreateZStream(CompressionMode compress, bool gzip, DeflateStreamNative.UnmanagedReadOrWrite feeder, IntPtr data) { }

	// RVA: 0x23A3848 Offset: 0x23A3848 VA: 0x23A3848
	private static extern int CloseZStream(IntPtr stream) { }

	// RVA: 0x23A3344 Offset: 0x23A3344 VA: 0x23A3344
	private static extern int Flush(DeflateStreamNative.SafeDeflateStreamHandle stream) { }

	// RVA: 0x23A3480 Offset: 0x23A3480 VA: 0x23A3480
	private static extern int ReadZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length) { }

	// RVA: 0x23A3500 Offset: 0x23A3500 VA: 0x23A3500
	private static extern int WriteZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length) { }
}

// Namespace: 
[UnmanagedFunctionPointerAttribute] // RVA: 0xDA39EC Offset: 0xDA39EC VA: 0xDA39EC

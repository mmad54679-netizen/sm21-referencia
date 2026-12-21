// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 308181-308214

internal static class ZipHelper // TypeDefIndex: 4975
{
	// Fields
	private static readonly DateTime s_invalidDateIndicator; // 0x0

	// Methods

	// RVA: 0x26CBB4C Offset: 0x26CBB4C VA: 0x26CBB4C
	internal static bool RequiresUnicode(string test) { }

	// RVA: 0x26CC340 Offset: 0x26CC340 VA: 0x26CC340
	internal static void ReadBytes(Stream stream, byte[] buffer, int bytesToRead) { }

	// RVA: 0x26CAB18 Offset: 0x26CAB18 VA: 0x26CAB18
	internal static DateTime DosTimeToDateTime(uint dateTime) { }

	// RVA: 0x26CBF8C Offset: 0x26CBF8C VA: 0x26CBF8C
	internal static uint DateTimeToDosTime(DateTime dateTime) { }

	// RVA: 0x26C9DE0 Offset: 0x26C9DE0 VA: 0x26C9DE0
	internal static bool SeekBackwardsToSignature(Stream stream, uint signatureToFind) { }

	[ExtensionAttribute] // RVA: 0xDF3844 Offset: 0xDF3844 VA: 0xDF3844
	// RVA: 0x26CDC4C Offset: 0x26CDC4C VA: 0x26CDC4C
	internal static void AdvanceToPosition(Stream stream, long position) { }

	// RVA: 0x26CDE14 Offset: 0x26CDE14 VA: 0x26CDE14
	private static bool SeekBackwardsAndRead(Stream stream, byte[] buffer, out int bufferPointer) { }

	// RVA: 0x26CDF98 Offset: 0x26CDF98 VA: 0x26CDF98
	private static void .cctor() { }
}

// Namespace: System.IO.Compression

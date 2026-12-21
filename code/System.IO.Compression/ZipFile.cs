// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 333633-333658

public static class ZipFile // TypeDefIndex: 5524
{
	// Methods

	// RVA: 0x2BC3FC0 Offset: 0x2BC3FC0 VA: 0x2BC3FC0
	public static ZipArchive Open(string archiveFileName, ZipArchiveMode mode, Encoding entryNameEncoding) { }

	// RVA: 0x2BC4178 Offset: 0x2BC4178 VA: 0x2BC4178
	public static void CreateFromDirectory(string sourceDirectoryName, string destinationArchiveFileName) { }

	// RVA: 0x2BC4188 Offset: 0x2BC4188 VA: 0x2BC4188
	private static void DoCreateFromDirectory(string sourceDirectoryName, string destinationArchiveFileName, Nullable<CompressionLevel> compressionLevel, bool includeBaseDirectory, Encoding entryNameEncoding) { }

	// RVA: 0x2BC495C Offset: 0x2BC495C VA: 0x2BC495C
	private static string EntryFromPath(string entry, int offset, int length, ref char[] buffer, bool appendPathSeparator = False) { }

	// RVA: 0x2BC51F0 Offset: 0x2BC51F0 VA: 0x2BC51F0
	private static void EnsureCapacity(ref char[] buffer, int min) { }

	// RVA: 0x2BC4FF4 Offset: 0x2BC4FF4 VA: 0x2BC4FF4
	private static bool IsDirEmpty(DirectoryInfo possiblyEmptyDir) { }
}

// Namespace: System.IO.Compression
[EditorBrowsableAttribute] // RVA: 0xDFA740 Offset: 0xDFA740 VA: 0xDFA740
[ExtensionAttribute] // RVA: 0xDFA740 Offset: 0xDFA740 VA: 0xDFA740

// namespace: System.IO
// kind: class
// source: dump.cs lines 68186-68253

public sealed class DirectoryInfo : FileSystemInfo // TypeDefIndex: 658
{
	// Fields
	private string current; // 0x60
	private string parent; // 0x68

	// Properties
	public override bool Exists { get; }
	public override string Name { get; }
	public DirectoryInfo Parent { get; }

	// Methods

	// RVA: 0x1E218DC Offset: 0x1E218DC VA: 0x1E218DC
	public void .ctor(string path) { }

	// RVA: 0x1E20900 Offset: 0x1E20900 VA: 0x1E20900
	internal void .ctor(string path, bool simpleOriginalPath) { }

	// RVA: 0x1E21CB4 Offset: 0x1E21CB4 VA: 0x1E21CB4
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1E21A38 Offset: 0x1E21A38 VA: 0x1E21A38
	private void Initialize() { }

	// RVA: 0x1E21CDC Offset: 0x1E21CDC VA: 0x1E21CDC Slot: 9
	public override bool get_Exists() { }

	// RVA: 0x1E21D28 Offset: 0x1E21D28 VA: 0x1E21D28 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1E209DC Offset: 0x1E209DC VA: 0x1E209DC
	public DirectoryInfo get_Parent() { }

	// RVA: 0x1E20A58 Offset: 0x1E20A58 VA: 0x1E20A58
	public void Create() { }

	// RVA: 0x1E21D30 Offset: 0x1E21D30 VA: 0x1E21D30
	public FileInfo[] GetFiles() { }

	// RVA: 0x1E21D80 Offset: 0x1E21D80 VA: 0x1E21D80
	public FileInfo[] GetFiles(string searchPattern) { }

	// RVA: 0x1E21F8C Offset: 0x1E21F8C VA: 0x1E21F8C
	public DirectoryInfo[] GetDirectories() { }

	// RVA: 0x1E21FDC Offset: 0x1E21FDC VA: 0x1E21FDC
	public DirectoryInfo[] GetDirectories(string searchPattern) { }

	// RVA: 0x1E22148 Offset: 0x1E22148 VA: 0x1E22148
	public void Delete(bool recursive) { }

	// RVA: 0x1E22154 Offset: 0x1E22154 VA: 0x1E22154 Slot: 3
	public override string ToString() { }

	// RVA: 0x1E2215C Offset: 0x1E2215C VA: 0x1E2215C
	public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string searchPattern, SearchOption searchOption) { }

	[IteratorStateMachineAttribute] // RVA: 0xD99A3C Offset: 0xD99A3C VA: 0xD99A3C
	// RVA: 0x1E2222C Offset: 0x1E2222C VA: 0x1E2222C
	internal static IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string basePath, string searchPattern, SearchOption searchOption) { }

	// RVA: 0x1E218E4 Offset: 0x1E218E4 VA: 0x1E218E4
	internal void CheckPath(string path) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD8FF4C Offset: 0xD8FF4C VA: 0xD8FF4C

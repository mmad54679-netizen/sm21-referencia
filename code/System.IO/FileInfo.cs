// namespace: System.IO
// kind: class
// source: dump.cs lines 66238-66284

public sealed class FileInfo : FileSystemInfo // TypeDefIndex: 620
{
	// Fields
	private string _name; // 0x60

	// Properties
	public override string Name { get; }
	public string DirectoryName { get; }
	public DirectoryInfo Directory { get; }
	public override bool Exists { get; }

	// Methods

	// RVA: 0x1E21EE8 Offset: 0x1E21EE8 VA: 0x1E21EE8
	public void .ctor(string fileName) { }

	// RVA: 0x1E2465C Offset: 0x1E2465C VA: 0x1E2465C
	private void Init(string fileName, bool checkHost) { }

	// RVA: 0x1E246F0 Offset: 0x1E246F0 VA: 0x1E246F0
	private string GetDisplayPath(string originalPath) { }

	// RVA: 0x1E246F8 Offset: 0x1E246F8 VA: 0x1E246F8
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1E247A4 Offset: 0x1E247A4 VA: 0x1E247A4 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1E247AC Offset: 0x1E247AC VA: 0x1E247AC
	public string get_DirectoryName() { }

	// RVA: 0x1E24818 Offset: 0x1E24818 VA: 0x1E24818
	public DirectoryInfo get_Directory() { }

	// RVA: 0x1E24894 Offset: 0x1E24894 VA: 0x1E24894
	public StreamWriter CreateText() { }

	// RVA: 0x1E24900 Offset: 0x1E24900 VA: 0x1E24900 Slot: 9
	public override bool get_Exists() { }

	// RVA: 0x1E249EC Offset: 0x1E249EC VA: 0x1E249EC Slot: 3
	public override string ToString() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FDE4 Offset: 0xD8FDE4 VA: 0xD8FDE4
[Serializable]

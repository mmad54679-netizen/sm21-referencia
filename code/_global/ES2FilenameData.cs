// namespace: (global)
// kind: struct
// source: dump.cs lines 417855-417931

public struct ES2FilenameData // TypeDefIndex: 7707
{
	// Fields
	public string fullString; // 0x0
	public string persistentPath; // 0x8
	public string userFolder; // 0x10
	public string filename; // 0x18
	public string extension; // 0x20
	public string tag; // 0x28
	public string playerPrefsPath; // 0x30
	public string filePath; // 0x38
	public ES2FilenameData.PathType pathType; // 0x40
	public bool isAbsolute; // 0x44
	public static string persistentDataPath; // 0x0

	// Properties
	public string directoryPath { get; }
	public string resourcesPath { get; }

	// Methods

	// RVA: 0xF52B18 Offset: 0xF52B18 VA: 0xF52B18
	public void .ctor(string path, ES2Settings settings, bool useParameters) { }

	// RVA: 0xF52B24 Offset: 0xF52B24 VA: 0xF52B24
	public void .ctor(string path, ES2Settings settings) { }

	// RVA: 0xF52B2C Offset: 0xF52B2C VA: 0xF52B2C
	public void Init(string path, ES2Settings settings, bool useParameters) { }

	// RVA: 0xF52B38 Offset: 0xF52B38 VA: 0xF52B38
	private void ProcessParameter(string name, string value, ES2Settings settings) { }

	// RVA: 0x222A608 Offset: 0x222A608 VA: 0x222A608
	private static ES2FilenameData.PathType GetPathType(string path) { }

	// RVA: 0x222AF28 Offset: 0x222AF28 VA: 0x222AF28
	private static bool PathIsURL(string path) { }

	// RVA: 0x222A544 Offset: 0x222A544 VA: 0x222A544
	private static bool PathIsAbsolute(string path) { }

	// RVA: 0x222B0C0 Offset: 0x222B0C0 VA: 0x222B0C0
	private static bool PathIsFolder(string path) { }

	// RVA: 0xF52B40 Offset: 0xF52B40 VA: 0xF52B40
	public bool HasTag() { }

	// RVA: 0x221F80C Offset: 0x221F80C VA: 0x221F80C
	public static string GetPersistentPath() { }

	// RVA: 0xF52B64 Offset: 0xF52B64 VA: 0xF52B64
	public bool IsURL() { }

	// RVA: 0xF52B74 Offset: 0xF52B74 VA: 0xF52B74
	public bool IsFolder() { }

	// RVA: 0xF52B84 Offset: 0xF52B84 VA: 0xF52B84
	public bool IsFile() { }

	// RVA: 0xF52B94 Offset: 0xF52B94 VA: 0xF52B94
	public bool IsAbsolute() { }

	// RVA: 0xF52B9C Offset: 0xF52B9C VA: 0xF52B9C
	public string GetSavePath(ES2Settings.SaveLocation saveLocation) { }

	// RVA: 0xF52BA4 Offset: 0xF52BA4 VA: 0xF52BA4
	public string get_directoryPath() { }

	// RVA: 0xF52BAC Offset: 0xF52BAC VA: 0xF52BAC
	public string get_resourcesPath() { }

	// RVA: 0x222B190 Offset: 0x222B190 VA: 0x222B190
	private static void .cctor() { }
}

// Namespace: 

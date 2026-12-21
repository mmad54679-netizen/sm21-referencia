// namespace: (global)
// kind: class
// source: dump.cs lines 418040-418114

public sealed class ES2Settings // TypeDefIndex: 7712
{
	// Fields
	[EditorBrowsableAttribute] // RVA: 0xE2BE80 Offset: 0xE2BE80 VA: 0xE2BE80
	public ES2FilenameData filenameData; // 0x10
	public ES2Settings.SaveLocation saveLocation; // 0x58
	public ES2Settings.OptimizeMode optimizeMode; // 0x5C
	public ES2Settings.Format format; // 0x60
	public bool encrypt; // 0x64
	public string encryptionPassword; // 0x68
	public ES2Settings.EncryptionType encryptionType; // 0x70
	public string webUsername; // 0x78
	public string webPassword; // 0x80
	public string webFilename; // 0x88
	public bool saveNormals; // 0x90
	public bool saveUV; // 0x91
	public bool saveUV2; // 0x92
	public bool saveTangents; // 0x93
	public bool saveSubmeshes; // 0x94
	public bool saveSkinning; // 0x95
	public bool saveColors; // 0x96
	[EditorBrowsableAttribute] // RVA: 0xE2BE94 Offset: 0xE2BE94 VA: 0xE2BE94
	public byte meshSettingsCount; // 0x97
	public string name; // 0x98
	[EditorBrowsableAttribute] // RVA: 0xE2BEA8 Offset: 0xE2BEA8 VA: 0xE2BEA8
	public ES2Settings.ES2FileMode fileMode; // 0xA0
	public int bufferSize; // 0xA4

	// Properties
	public string tag { get; set; }
	[EditorBrowsableAttribute] // RVA: 0xE37750 Offset: 0xE37750 VA: 0xE37750
	public bool IsImageFile { get; }

	// Methods

	[EditorBrowsableAttribute] // RVA: 0xE3479C Offset: 0xE3479C VA: 0xE3479C
	// RVA: 0x222F384 Offset: 0x222F384 VA: 0x222F384
	public void Init() { }

	[EditorBrowsableAttribute] // RVA: 0xE347B0 Offset: 0xE347B0 VA: 0xE347B0
	// RVA: 0x222F498 Offset: 0x222F498 VA: 0x222F498
	public ES2Settings Clone() { }

	[EditorBrowsableAttribute] // RVA: 0xE347C4 Offset: 0xE347C4 VA: 0xE347C4
	// RVA: 0x221D584 Offset: 0x221D584 VA: 0x221D584
	public ES2Settings Clone(string identifier) { }

	[EditorBrowsableAttribute] // RVA: 0xE347D8 Offset: 0xE347D8 VA: 0xE347D8
	// RVA: 0x222F5B4 Offset: 0x222F5B4 VA: 0x222F5B4
	public byte[] MeshSettingsToByteArray() { }

	[EditorBrowsableAttribute] // RVA: 0xE347EC Offset: 0xE347EC VA: 0xE347EC
	// RVA: 0x222F6A8 Offset: 0x222F6A8 VA: 0x222F6A8
	public void MeshSettingsFromByteArray(byte[] bytes) { }

	// RVA: 0x221D43C Offset: 0x221D43C VA: 0x221D43C
	public void .ctor(string identifier) { }

	// RVA: 0x22294B4 Offset: 0x22294B4 VA: 0x22294B4
	public void .ctor(ES2Settings.SaveLocation saveLocation) { }

	// RVA: 0x2223B8C Offset: 0x2223B8C VA: 0x2223B8C
	public void .ctor() { }

	// RVA: 0x2229124 Offset: 0x2229124 VA: 0x2229124
	public string get_tag() { }

	// RVA: 0x222F854 Offset: 0x222F854 VA: 0x222F854
	public void set_tag(string value) { }

	// RVA: 0x221EBB0 Offset: 0x221EBB0 VA: 0x221EBB0
	public bool get_IsImageFile() { }
}

// Namespace: 

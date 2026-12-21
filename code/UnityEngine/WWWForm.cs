// namespace: UnityEngine
// kind: class
// source: dump.cs lines 291576-291623

public class WWWForm // TypeDefIndex: 4578
{
	// Fields
	private List<byte[]> formData; // 0x10
	private List<string> fieldNames; // 0x18
	private List<string> fileNames; // 0x20
	private List<string> types; // 0x28
	private byte[] boundary; // 0x30
	private bool containsFiles; // 0x38

	// Properties
	internal static Encoding DefaultEncoding { get; }
	public Dictionary<string, string> headers { get; }
	public byte[] data { get; }

	// Methods

	// RVA: 0x2B7349C Offset: 0x2B7349C VA: 0x2B7349C
	internal static Encoding get_DefaultEncoding() { }

	// RVA: 0x2B734A4 Offset: 0x2B734A4 VA: 0x2B734A4
	public void .ctor() { }

	// RVA: 0x2B735F8 Offset: 0x2B735F8 VA: 0x2B735F8
	public void AddField(string fieldName, string value) { }

	// RVA: 0x2B7363C Offset: 0x2B7363C VA: 0x2B7363C
	public void AddField(string fieldName, string value, Encoding e) { }

	// RVA: 0x2B73754 Offset: 0x2B73754 VA: 0x2B73754
	public void AddField(string fieldName, int i) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD625C Offset: 0xDD625C VA: 0xDD625C
	// RVA: 0x2B737AC Offset: 0x2B737AC VA: 0x2B737AC
	public void AddBinaryData(string fieldName, byte[] contents) { }

	// RVA: 0x2B737B8 Offset: 0x2B737B8 VA: 0x2B737B8
	public void AddBinaryData(string fieldName, byte[] contents, string fileName, string mimeType) { }

	// RVA: 0x2B73040 Offset: 0x2B73040 VA: 0x2B73040
	public Dictionary<string, string> get_headers() { }

	// RVA: 0x2B71FB4 Offset: 0x2B71FB4 VA: 0x2B71FB4
	public byte[] get_data() { }
}

// Namespace: UnityEngine
[VisibleToOtherModulesAttribute] // RVA: 0xDD5F14 Offset: 0xDD5F14 VA: 0xDD5F14

// namespace: System.Net
// kind: class
// source: dump.cs lines 219071-219188

public class WebHeaderCollection : NameValueCollection, ISerializable // TypeDefIndex: 2838
{
	// Fields
	private static readonly HeaderInfoTable HInfo; // 0x0
	private string[] m_CommonHeaders; // 0x60
	private int m_NumCommonHeaders; // 0x68
	private static readonly string[] s_CommonHeaderNames; // 0x8
	private static readonly sbyte[] s_CommonHeaderHints; // 0x10
	private NameValueCollection m_InnerCollection; // 0x70
	private WebHeaderCollectionType m_Type; // 0x78
	private static readonly char[] HttpTrimCharacters; // 0x18
	private static WebHeaderCollection.RfcChar[] RfcCharMap; // 0x20

	// Properties
	private NameValueCollection InnerCollection { get; }
	private bool AllowHttpRequestHeader { get; }
	public override int Count { get; }

	// Methods

	// RVA: 0x1A9C200 Offset: 0x1A9C200 VA: 0x1A9C200
	private void NormalizeCommonHeaders() { }

	// RVA: 0x1A9C320 Offset: 0x1A9C320 VA: 0x1A9C320
	private NameValueCollection get_InnerCollection() { }

	// RVA: 0x1A94C18 Offset: 0x1A94C18 VA: 0x1A94C18
	internal static bool AllowMultiValues(string name) { }

	// RVA: 0x1A9C3C8 Offset: 0x1A9C3C8 VA: 0x1A9C3C8
	private bool get_AllowHttpRequestHeader() { }

	// RVA: 0x1A9C400 Offset: 0x1A9C400 VA: 0x1A9C400
	public void Remove(HttpRequestHeader header) { }

	// RVA: 0x1A94CC8 Offset: 0x1A94CC8 VA: 0x1A94CC8
	internal void AddInternal(string name, string value) { }

	// RVA: 0x1A9C500 Offset: 0x1A9C500 VA: 0x1A9C500
	internal void ChangeInternal(string name, string value) { }

	// RVA: 0x1A9C560 Offset: 0x1A9C560 VA: 0x1A9C560
	internal void RemoveInternal(string name) { }

	// RVA: 0x1A9C5C0 Offset: 0x1A9C5C0 VA: 0x1A9C5C0
	internal static string CheckBadChars(string name, bool isHeaderValue) { }

	// RVA: 0x1A9C93C Offset: 0x1A9C93C VA: 0x1A9C93C
	internal static bool ContainsNonAsciiChars(string token) { }

	// RVA: 0x1A9C9C4 Offset: 0x1A9C9C4 VA: 0x1A9C9C4
	internal void ThrowOnRestrictedHeader(string headerName) { }

	// RVA: 0x1A9CB50 Offset: 0x1A9CB50 VA: 0x1A9CB50 Slot: 14
	public override void Add(string name, string value) { }

	// RVA: 0x1A92CDC Offset: 0x1A92CDC VA: 0x1A92CDC
	public void Add(string header) { }

	// RVA: 0x1A9CD08 Offset: 0x1A9CD08 VA: 0x1A9CD08 Slot: 17
	public override void Set(string name, string value) { }

	// RVA: 0x1A94D28 Offset: 0x1A94D28 VA: 0x1A94D28
	internal void SetInternal(string name, string value) { }

	// RVA: 0x1A9CF28 Offset: 0x1A9CF28 VA: 0x1A9CF28 Slot: 18
	public override void Remove(string name) { }

	// RVA: 0x1A9D060 Offset: 0x1A9D060 VA: 0x1A9D060 Slot: 16
	public override string[] GetValues(string header) { }

	// RVA: 0x1A9D264 Offset: 0x1A9D264 VA: 0x1A9D264 Slot: 3
	public override string ToString() { }

	// RVA: 0x1A9D2D0 Offset: 0x1A9D2D0 VA: 0x1A9D2D0
	internal static string GetAsString(NameValueCollection cc, bool winInetCompat, bool forTrace) { }

	// RVA: 0x1A92BC4 Offset: 0x1A92BC4 VA: 0x1A92BC4
	public void .ctor() { }

	// RVA: 0x1A9D580 Offset: 0x1A9D580 VA: 0x1A9D580
	internal void .ctor(WebHeaderCollectionType type) { }

	// RVA: 0x1A9D664 Offset: 0x1A9D664 VA: 0x1A9D664
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9D818 Offset: 0x1A9D818 VA: 0x1A9D818 Slot: 11
	public override void OnDeserialization(object sender) { }

	// RVA: 0x1A9D81C Offset: 0x1A9D81C VA: 0x1A9D81C Slot: 10
	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9D9A4 Offset: 0x1A9D9A4 VA: 0x1A9D9A4 Slot: 8
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9D9B0 Offset: 0x1A9D9B0 VA: 0x1A9D9B0 Slot: 15
	public override string Get(string name) { }

	// RVA: 0x1A9DD14 Offset: 0x1A9DD14 VA: 0x1A9DD14 Slot: 12
	public override IEnumerator GetEnumerator() { }

	// RVA: 0x1A9DD90 Offset: 0x1A9DD90 VA: 0x1A9DD90 Slot: 13
	public override int get_Count() { }

	// RVA: 0x1A9DDCC Offset: 0x1A9DDCC VA: 0x1A9DDCC Slot: 19
	public override string Get(int index) { }

	// RVA: 0x1A9DE10 Offset: 0x1A9DE10 VA: 0x1A9DE10 Slot: 20
	public override string[] GetValues(int index) { }

	// RVA: 0x1A9DE54 Offset: 0x1A9DE54 VA: 0x1A9DE54 Slot: 21
	public override string GetKey(int index) { }

	// RVA: 0x1A9DE98 Offset: 0x1A9DE98 VA: 0x1A9DE98
	private static void .cctor() { }
}

// Namespace: 

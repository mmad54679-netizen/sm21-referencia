// namespace: System.Globalization
// kind: class
// source: dump.cs lines 74666-74716

internal static class EncodingTable // TypeDefIndex: 757
{
	// Fields
	internal static InternalEncodingDataItem[] encodingDataPtr; // 0x0
	internal static InternalCodePageDataItem[] codePageDataPtr; // 0x8
	private const int MIMECONTF_MAILNEWS = 1;
	private const int MIMECONTF_BROWSER = 2;
	private const int MIMECONTF_MINIMAL = 4;
	private const int MIMECONTF_IMPORT = 8;
	private const int MIMECONTF_SAVABLE_MAILNEWS = 256;
	private const int MIMECONTF_SAVABLE_BROWSER = 512;
	private const int MIMECONTF_EXPORT = 1024;
	private const int MIMECONTF_PRIVCONVERTER = 65536;
	private const int MIMECONTF_VALID = 131072;
	private const int MIMECONTF_VALID_NLS = 262144;
	private const int MIMECONTF_MIME_IE4 = 268435456;
	private const int MIMECONTF_MIME_LATEST = 536870912;
	private const int MIMECONTF_MIME_REGISTRY = 1073741824;
	private static int lastEncodingItem; // 0x10
	private static int lastCodePageItem; // 0x14
	private static Hashtable hashByName; // 0x18
	private static Hashtable hashByCodePage; // 0x20

	// Methods

	// RVA: 0x1D1D898 Offset: 0x1D1D898 VA: 0x1D1D898
	private static int GetNumEncodingItems() { }

	// RVA: 0x1D1D90C Offset: 0x1D1D90C VA: 0x1D1D90C
	private static InternalEncodingDataItem ENC(string name, ushort cp) { }

	// RVA: 0x1D1D914 Offset: 0x1D1D914 VA: 0x1D1D914
	private static InternalCodePageDataItem MapCodePageDataItem(ushort cp, ushort fcp, string names, uint flags) { }

	// RVA: 0x1D1D928 Offset: 0x1D1D928 VA: 0x1D1D928
	private static void .cctor() { }

	// RVA: 0x1D219D8 Offset: 0x1D219D8 VA: 0x1D219D8
	private static int internalGetCodePageFromName(string name) { }

	// RVA: 0x1D21C70 Offset: 0x1D21C70 VA: 0x1D21C70
	internal static EncodingInfo[] GetEncodings() { }

	// RVA: 0x1D21F48 Offset: 0x1D21F48 VA: 0x1D21F48
	internal static int GetCodePageFromName(string name) { }

	// RVA: 0x1D220BC Offset: 0x1D220BC VA: 0x1D220BC
	internal static CodePageDataItem GetCodePageDataItem(int codepage) { }
}

// Namespace: System.Globalization

// namespace: UnityEngine.Purchasing.Security
// kind: class
// source: dump.cs lines 353875-353921

public class AppleReceiptParser // TypeDefIndex: 6093
{
	// Fields
	private static Dictionary<string, object> _mostRecentReceiptData; // 0x0

	// Methods

	// RVA: 0x2B5DE8C Offset: 0x2B5DE8C VA: 0x2B5DE8C
	public AppleReceipt Parse(byte[] receiptData) { }

	// RVA: 0x2B5DEB0 Offset: 0x2B5DEB0 VA: 0x2B5DEB0
	internal AppleReceipt Parse(byte[] receiptData, out PKCS7 receipt) { }

	// RVA: 0x2B5E440 Offset: 0x2B5E440 VA: 0x2B5E440
	private static CultureInfo PushInvariantCultureOnThread() { }

	// RVA: 0x2B5E934 Offset: 0x2B5E934 VA: 0x2B5E934
	private static void PopCultureOffThread(CultureInfo originalCulture) { }

	// RVA: 0x2B5E518 Offset: 0x2B5E518 VA: 0x2B5E518
	private AppleReceipt ParseReceipt(Asn1Node data) { }

	// RVA: 0x2B5E970 Offset: 0x2B5E970 VA: 0x2B5E970
	private AppleInAppPurchaseReceipt ParseInAppReceipt(Asn1Node inApp) { }

	// RVA: 0x2B5EDA8 Offset: 0x2B5EDA8 VA: 0x2B5EDA8
	private static DateTime TryParseDateTimeNode(Asn1Node node) { }

	// RVA: -1 Offset: -1
	public static bool ArrayEquals<T>(T[] a, T[] b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AC2F8 Offset: 0x16AC2F8 VA: 0x16AC2F8
	|-AppleReceiptParser.ArrayEquals<byte>
	|
	|-RVA: 0x16AC3B4 Offset: 0x16AC3B4 VA: 0x16AC3B4
	|-AppleReceiptParser.ArrayEquals<object>
	*/

	// RVA: 0x2B5EEAC Offset: 0x2B5EEAC VA: 0x2B5EEAC
	public void .ctor() { }

	// RVA: 0x2B5EEB4 Offset: 0x2B5EEB4 VA: 0x2B5EEB4
	private static void .cctor() { }
}

// Namespace: UnityEngine.Purchasing.Security

// namespace: UnityEngine.Purchasing
// kind: class
// source: dump.cs lines 353197-353221

internal class TransactionLog // TypeDefIndex: 6068
{
	// Fields
	private readonly ILogger logger; // 0x10
	private readonly string persistentDataPath; // 0x18

	// Methods

	// RVA: 0x2B68DEC Offset: 0x2B68DEC VA: 0x2B68DEC
	public void .ctor(ILogger logger, string persistentDataPath) { }

	// RVA: 0x2B683A4 Offset: 0x2B683A4 VA: 0x2B683A4
	public bool HasRecordOf(string transactionID) { }

	// RVA: 0x2B67274 Offset: 0x2B67274 VA: 0x2B67274
	public void Record(string transactionID) { }

	// RVA: 0x2B68EAC Offset: 0x2B68EAC VA: 0x2B68EAC
	private string GetRecordPath(string transactionID) { }

	// RVA: 0x2B68F38 Offset: 0x2B68F38 VA: 0x2B68F38
	internal static string ComputeHash(string transactionID) { }
}

// Namespace: UnityEngine.Purchasing

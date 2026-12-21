// namespace: (global)
// kind: class
// source: dump.cs lines 546705-546750

public class SaveFileUpload // TypeDefIndex: 10807
{
	// Methods

	// RVA: 0x1752718 Offset: 0x1752718 VA: 0x1752718
	public void StartUpload(string filename, int CloudSlotNum, int LocalSlotNum) { }

	// RVA: 0x175285C Offset: 0x175285C VA: 0x175285C
	public string CreateZipForSave(int slot) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61C98 Offset: 0xE61C98 VA: 0xE61C98
	// RVA: 0x17527C8 Offset: 0x17527C8 VA: 0x17527C8
	public IEnumerator UploadCloudSave(string filename, int CloudSlotNum, int LocalSlotNum) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61CFC Offset: 0xE61CFC VA: 0xE61CFC
	// RVA: 0x1752CDC Offset: 0x1752CDC VA: 0x1752CDC
	public IEnumerator UploadFile(string filename, int CloudSlotNum, int LocalSlotNum) { }

	// RVA: 0x1752D90 Offset: 0x1752D90 VA: 0x1752D90
	public void StartTicketFileUpload(List<SignedUrlPassBack> signedURLS, bool silentUpload = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61D60 Offset: 0xE61D60 VA: 0xE61D60
	// RVA: 0x1752E30 Offset: 0x1752E30 VA: 0x1752E30
	public IEnumerator UploadTicketFile(List<SignedUrlPassBack> signedURLS, bool silentUpload = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61DC4 Offset: 0xE61DC4 VA: 0xE61DC4
	// RVA: 0x1752EE4 Offset: 0x1752EE4 VA: 0x1752EE4
	private IEnumerator UploadPart(string signedUrl, byte[] uploadData, bool silentUpload, int partNum) { }

	// RVA: 0x1752FA8 Offset: 0x1752FA8 VA: 0x1752FA8
	public void StartBetaFileUpload(string filename, int LocalSlotNum, int TicketID, bool isHealthCheckError = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61E28 Offset: 0xE61E28 VA: 0xE61E28
	// RVA: 0x17530D4 Offset: 0x17530D4 VA: 0x17530D4
	public IEnumerator UploadBetaFile(string filename, int LocalSlotNum, int TicketID, bool isHealthCheckError = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE61E8C Offset: 0xE61E8C VA: 0xE61E8C
	// RVA: 0x175304C Offset: 0x175304C VA: 0x175304C
	public IEnumerator UploadBetaFile20(string filename, int LocalSlotNum, int TicketID, bool isHealthCheckError = False) { }

	// RVA: 0x17531C4 Offset: 0x17531C4 VA: 0x17531C4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C808 Offset: 0xE3C808 VA: 0xE3C808

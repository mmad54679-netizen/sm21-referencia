// namespace: (global)
// kind: class
// source: dump.cs lines 538830-538869

public class CrashSubmit : MonoBehaviour // TypeDefIndex: 10610
{
	// Fields
	private Dictionary<string, object> tempsavedPostData; // 0x18
	private bool onlyErrorLogNoSaveLocalSav; // 0x20

	// Methods

	// RVA: 0x166E2CC Offset: 0x166E2CC VA: 0x166E2CC
	public void SubmitCrash(string report, string userComment, bool HasAlreadyUploaded, bool sendErrorLog, bool onlyErrorLogNoSave = False) { }

	// RVA: 0x166EA14 Offset: 0x166EA14 VA: 0x166EA14
	public void SubmitCrashCallback(UnityWebRequest response) { }

	// RVA: 0x166E6BC Offset: 0x166E6BC VA: 0x166E6BC
	public void GetS3SignedUrl(bool sendErrorLog, bool onlyErrorLogNoSave = False) { }

	// RVA: 0x166EB7C Offset: 0x166EB7C VA: 0x166EB7C
	public void GetS3SignedCrashTicketCallback(UnityWebRequest response) { }

	// RVA: 0x166ED84 Offset: 0x166ED84 VA: 0x166ED84
	private void UpdateSubmitCrashSend(List<SignedUrlPassBack> SignedUrlList) { }

	// RVA: 0x166EF68 Offset: 0x166EF68 VA: 0x166EF68
	public void StartTicketFileUploadNoSaves(List<SignedUrlPassBack> signedURLS, bool silentUpload = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60870 Offset: 0xE60870 VA: 0xE60870
	// RVA: 0x166F008 Offset: 0x166F008 VA: 0x166F008
	public IEnumerator UploadTicketFile(List<SignedUrlPassBack> signedURLS, bool silentUpload = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE608D4 Offset: 0xE608D4 VA: 0xE608D4
	// RVA: 0x166F0BC Offset: 0x166F0BC VA: 0x166F0BC
	private IEnumerator UploadPart(string signedUrl, byte[] uploadData, bool silentUpload, int partNum) { }

	// RVA: 0x166F180 Offset: 0x166F180 VA: 0x166F180
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C338 Offset: 0xE3C338 VA: 0xE3C338

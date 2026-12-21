// namespace: (global)
// kind: class
// source: dump.cs lines 539002-539048

public class CrashSubmitSilent : MonoBehaviour // TypeDefIndex: 10614
{
	// Fields
	private Dictionary<string, object> tempsavedPostData; // 0x18
	private bool onlyErrorLogNoSaveLocalSav; // 0x20

	// Methods

	// RVA: 0x166FF64 Offset: 0x166FF64 VA: 0x166FF64
	public void SubmitCrash(string report, bool sendErrorLog) { }

	// RVA: 0x1670494 Offset: 0x1670494 VA: 0x1670494
	public void SubmitCrashCallback(UnityWebRequest response) { }

	// RVA: 0x167030C Offset: 0x167030C VA: 0x167030C
	public void GetS3SignedUrl(bool sendErrorLog) { }

	// RVA: 0x1670544 Offset: 0x1670544 VA: 0x1670544
	public void GetS3SignedCrashTicketCallback(UnityWebRequest response) { }

	// RVA: 0x16706A4 Offset: 0x16706A4 VA: 0x16706A4
	private void UpdateSubmitCrashSend(List<SignedUrlPassBack> SignedUrlList) { }

	// RVA: 0x1670858 Offset: 0x1670858 VA: 0x1670858
	public void StartTicketFileUploadNoSaves(List<SignedUrlPassBack> signedURLS, bool silentUpload = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE60998 Offset: 0xE60998 VA: 0xE60998
	// RVA: 0x16708E0 Offset: 0x16708E0 VA: 0x16708E0
	public IEnumerator UploadTicketFile(List<SignedUrlPassBack> signedURLS, bool silentUpload = False) { }

	[IteratorStateMachineAttribute] // RVA: 0xE609FC Offset: 0xE609FC VA: 0xE609FC
	// RVA: 0x1670994 Offset: 0x1670994 VA: 0x1670994
	private IEnumerator UploadPart(string signedUrl, byte[] uploadData, bool silentUpload, int partNum) { }

	[AsyncStateMachineAttribute] // RVA: 0xE60A60 Offset: 0xE60A60 VA: 0xE60A60
	// RVA: 0x16701CC Offset: 0x16701CC VA: 0x16701CC
	public Task<string> PostAsync(Dictionary<string, object> postData, AjaxRequestUnityWebRequestCallback callback, AjaxRequest.DataTitles linkType = 24, int timeoutLength = 30) { }

	// RVA: 0x1670A58 Offset: 0x1670A58 VA: 0x1670A58
	public bool isParseable(UnityWebRequest result) { }

	// RVA: 0x1670B44 Offset: 0x1670B44 VA: 0x1670B44
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C358 Offset: 0xE3C358 VA: 0xE3C358

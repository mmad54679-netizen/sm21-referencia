// namespace: (global)
// kind: class
// source: dump.cs lines 544962-544989

public class AjaxRequest // TypeDefIndex: 10771
{
	// Methods

	// RVA: 0x130F6DC Offset: 0x130F6DC VA: 0x130F6DC
	public void Sync(int credits, Action<bool> callback) { }

	// RVA: 0x130F6E0 Offset: 0x130F6E0 VA: 0x130F6E0
	public bool isParseable(UnityWebRequest result) { }

	[AsyncStateMachineAttribute] // RVA: 0xE61A30 Offset: 0xE61A30 VA: 0xE61A30
	// RVA: 0x130F7CC Offset: 0x130F7CC VA: 0x130F7CC
	public Task<string> PostAsync(Dictionary<string, object> postData, AjaxRequestUnityWebRequestCallback callback, AjaxRequest.DataTitles linkType = 24, int timeoutLength = 30, Dictionary<string, object> callBackedVars) { }

	// RVA: 0x130F918 Offset: 0x130F918 VA: 0x130F918
	public string GetServerURL(AjaxRequest.DataTitles linkType) { }

	// RVA: 0x130F97C Offset: 0x130F97C VA: 0x130F97C
	private string GetBuildTargetString() { }

	// RVA: 0x130FA40 Offset: 0x130FA40 VA: 0x130FA40
	private void HandleSpecificError(Dictionary<string, object> tempLoad, AjaxRequest.DataTitles linkType, AjaxRequestUnityWebRequestCallback callback, UnityWebRequest response, int timeoutLength, Dictionary<string, object> callBackedVars) { }

	// RVA: 0x130FCA4 Offset: 0x130FCA4 VA: 0x130FCA4
	public void .ctor() { }
}

// Namespace: 

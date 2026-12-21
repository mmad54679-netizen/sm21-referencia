// namespace: UnityEngine
// kind: class
// source: dump.cs lines 305998-306052

public class WWW : CustomYieldInstruction, IDisposable // TypeDefIndex: 4916
{
	// Fields
	private UnityWebRequest _uwr; // 0x10
	private Dictionary<string, string> _responseHeaders; // 0x18

	// Properties
	public byte[] bytes { get; }
	public string error { get; }
	public bool isDone { get; }
	public Dictionary<string, string> responseHeaders { get; }
	public string text { get; }
	public string url { get; }
	public override bool keepWaiting { get; }

	// Methods

	// RVA: 0x2BCDBD4 Offset: 0x2BCDBD4 VA: 0x2BCDBD4
	public static string EscapeURL(string s) { }

	// RVA: 0x2BCDC04 Offset: 0x2BCDC04 VA: 0x2BCDC04
	public static string EscapeURL(string s, Encoding e) { }

	// RVA: 0x2BCDC0C Offset: 0x2BCDC0C VA: 0x2BCDC0C
	public void .ctor(string url) { }

	// RVA: 0x2BCDC50 Offset: 0x2BCDC50 VA: 0x2BCDC50
	public byte[] get_bytes() { }

	// RVA: 0x2BCDDC8 Offset: 0x2BCDDC8 VA: 0x2BCDDC8
	public string get_error() { }

	// RVA: 0x2BCDEE8 Offset: 0x2BCDEE8 VA: 0x2BCDEE8
	public bool get_isDone() { }

	// RVA: 0x2BCDF04 Offset: 0x2BCDF04 VA: 0x2BCDF04
	public Dictionary<string, string> get_responseHeaders() { }

	// RVA: 0x2BCE078 Offset: 0x2BCE078 VA: 0x2BCE078
	public string get_text() { }

	// RVA: 0x2BCE10C Offset: 0x2BCE10C VA: 0x2BCE10C
	public string get_url() { }

	// RVA: 0x2BCE128 Offset: 0x2BCE128 VA: 0x2BCE128 Slot: 7
	public override bool get_keepWaiting() { }

	// RVA: 0x2BCE158 Offset: 0x2BCE158 VA: 0x2BCE158 Slot: 8
	public void Dispose() { }

	// RVA: 0x2BCDCEC Offset: 0x2BCDCEC VA: 0x2BCDCEC
	private bool WaitUntilDoneIfPossible() { }
}

// Namespace: 

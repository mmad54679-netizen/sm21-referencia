// namespace: System.Net
// kind: class
// source: dump.cs lines 221713-221786

public class FtpWebResponse : WebResponse // TypeDefIndex: 2911
{
	// Fields
	private Stream stream; // 0x18
	private Uri uri; // 0x20
	private FtpStatusCode statusCode; // 0x28
	private DateTime lastModified; // 0x30
	private string bannerMessage; // 0x38
	private string welcomeMessage; // 0x40
	private string exitMessage; // 0x48
	private string statusDescription; // 0x50
	private string method; // 0x58
	private bool disposed; // 0x60
	private FtpWebRequest request; // 0x68
	internal long contentLength; // 0x70

	// Properties
	public override WebHeaderCollection Headers { get; }
	public override Uri ResponseUri { get; }
	internal DateTime LastModified { set; }
	internal string BannerMessage { set; }
	internal string WelcomeMessage { set; }
	internal FtpStatusCode StatusCode { set; }
	internal Stream Stream { set; }

	// Methods

	// RVA: 0x1A1E488 Offset: 0x1A1E488 VA: 0x1A1E488
	internal void .ctor(FtpWebRequest request, Uri uri, string method, bool keepAlive) { }

	// RVA: 0x1A1D898 Offset: 0x1A1D898 VA: 0x1A1D898
	internal void .ctor(FtpWebRequest request, Uri uri, string method, FtpStatusCode statusCode, string statusDescription) { }

	// RVA: 0x1A210B8 Offset: 0x1A210B8 VA: 0x1A210B8
	internal void .ctor(FtpWebRequest request, Uri uri, string method, FtpStatus status) { }

	// RVA: 0x1A21B88 Offset: 0x1A21B88 VA: 0x1A21B88 Slot: 13
	public override WebHeaderCollection get_Headers() { }

	// RVA: 0x1A21BE4 Offset: 0x1A21BE4 VA: 0x1A21BE4 Slot: 12
	public override Uri get_ResponseUri() { }

	// RVA: 0x1A21BEC Offset: 0x1A21BEC VA: 0x1A21BEC
	internal void set_LastModified(DateTime value) { }

	// RVA: 0x1A21BF4 Offset: 0x1A21BF4 VA: 0x1A21BF4
	internal void set_BannerMessage(string value) { }

	// RVA: 0x1A21BFC Offset: 0x1A21BFC VA: 0x1A21BFC
	internal void set_WelcomeMessage(string value) { }

	// RVA: 0x1A21C04 Offset: 0x1A21C04 VA: 0x1A21C04
	internal void set_StatusCode(FtpStatusCode value) { }

	// RVA: 0x1A21C0C Offset: 0x1A21C0C VA: 0x1A21C0C Slot: 9
	public override void Close() { }

	// RVA: 0x1A21CD0 Offset: 0x1A21CD0 VA: 0x1A21CD0 Slot: 11
	public override Stream GetResponseStream() { }

	// RVA: 0x1A21E38 Offset: 0x1A21E38 VA: 0x1A21E38
	internal void set_Stream(Stream value) { }

	// RVA: 0x1A1E294 Offset: 0x1A1E294 VA: 0x1A1E294
	internal void UpdateStatus(FtpStatus status) { }

	// RVA: 0x1A21D8C Offset: 0x1A21D8C VA: 0x1A21D8C
	private void CheckDisposed() { }

	// RVA: 0x1A1ECCC Offset: 0x1A1ECCC VA: 0x1A1ECCC
	internal bool IsFinal() { }
}

// Namespace: System.Net

// namespace: System.Net
// kind: class
// source: dump.cs lines 223165-223221

internal class WebConnectionGroup // TypeDefIndex: 2938
{
	// Fields
	private ServicePoint sPoint; // 0x10
	private string name; // 0x18
	private LinkedList<WebConnectionGroup.ConnectionState> connections; // 0x20
	private Queue queue; // 0x28
	private bool closing; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xDA4394 Offset: 0xDA4394 VA: 0xDA4394
	private EventHandler ConnectionClosed; // 0x38

	// Properties
	public string Name { get; }
	internal Queue Queue { get; }

	// Methods

	// RVA: 0x1A9799C Offset: 0x1A9799C VA: 0x1A9799C
	public void .ctor(ServicePoint sPoint, string name) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4DF4 Offset: 0xDA4DF4 VA: 0xDA4DF4
	// RVA: 0x1A97A44 Offset: 0x1A97A44 VA: 0x1A97A44
	public void add_ConnectionClosed(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4E04 Offset: 0xDA4E04 VA: 0xDA4E04
	// RVA: 0x1A97AE8 Offset: 0x1A97AE8 VA: 0x1A97AE8
	public void remove_ConnectionClosed(EventHandler value) { }

	// RVA: 0x1A97B8C Offset: 0x1A97B8C VA: 0x1A97B8C
	private void OnConnectionClosed() { }

	// RVA: 0x1A97BA8 Offset: 0x1A97BA8 VA: 0x1A97BA8
	public void Close() { }

	// RVA: 0x1A97E54 Offset: 0x1A97E54 VA: 0x1A97E54
	public WebConnection GetConnection(HttpWebRequest request, out bool created) { }

	// RVA: 0x1A98034 Offset: 0x1A98034 VA: 0x1A98034
	private static void PrepareSharingNtlm(WebConnection cnc, HttpWebRequest request) { }

	// RVA: 0x1A98364 Offset: 0x1A98364 VA: 0x1A98364
	private WebConnectionGroup.ConnectionState FindIdleConnection() { }

	// RVA: 0x1A97F04 Offset: 0x1A97F04 VA: 0x1A97F04
	private WebConnection CreateOrReuseConnection(HttpWebRequest request, out bool created) { }

	// RVA: 0x1A98578 Offset: 0x1A98578 VA: 0x1A98578
	public string get_Name() { }

	// RVA: 0x1A98580 Offset: 0x1A98580 VA: 0x1A98580
	internal Queue get_Queue() { }

	// RVA: 0x1A98588 Offset: 0x1A98588 VA: 0x1A98588
	internal bool TryRecycle(TimeSpan maxIdleTime, ref DateTime idleSince) { }
}

// Namespace: 

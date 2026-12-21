// namespace: (global)
// kind: class
// source: dump.cs lines 223222-223276

private class WebConnectionGroup.ConnectionState : IWebConnectionState // TypeDefIndex: 2939
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA43A4 Offset: 0xDA43A4 VA: 0xDA43A4
	private WebConnection <Connection>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA43B4 Offset: 0xDA43B4 VA: 0xDA43B4
	private WebConnectionGroup <Group>k__BackingField; // 0x18
	private bool busy; // 0x20
	private DateTime idleSince; // 0x28

	// Properties
	public WebConnection Connection { get; set; }
	public WebConnectionGroup Group { get; set; }
	public ServicePoint ServicePoint { get; }
	public bool Busy { get; }
	public DateTime IdleSince { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDA4E14 Offset: 0xDA4E14 VA: 0xDA4E14
	// RVA: 0x1A98A70 Offset: 0x1A98A70 VA: 0x1A98A70
	public WebConnection get_Connection() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4E24 Offset: 0xDA4E24 VA: 0xDA4E24
	// RVA: 0x1A98A78 Offset: 0x1A98A78 VA: 0x1A98A78
	private void set_Connection(WebConnection value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4E34 Offset: 0xDA4E34 VA: 0xDA4E34
	// RVA: 0x1A98A80 Offset: 0x1A98A80 VA: 0x1A98A80 Slot: 4
	public WebConnectionGroup get_Group() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4E44 Offset: 0xDA4E44 VA: 0xDA4E44
	// RVA: 0x1A98A88 Offset: 0x1A98A88 VA: 0x1A98A88
	private void set_Group(WebConnectionGroup value) { }

	// RVA: 0x1A98A90 Offset: 0x1A98A90 VA: 0x1A98A90 Slot: 7
	public ServicePoint get_ServicePoint() { }

	// RVA: 0x1A98AAC Offset: 0x1A98AAC VA: 0x1A98AAC Slot: 8
	public bool get_Busy() { }

	// RVA: 0x1A98AB4 Offset: 0x1A98AB4 VA: 0x1A98AB4 Slot: 9
	public DateTime get_IdleSince() { }

	// RVA: 0x1A98ABC Offset: 0x1A98ABC VA: 0x1A98ABC Slot: 5
	public bool TrySetBusy() { }

	// RVA: 0x1A98C14 Offset: 0x1A98C14 VA: 0x1A98C14 Slot: 6
	public void SetIdle() { }

	// RVA: 0x1A984C0 Offset: 0x1A984C0 VA: 0x1A984C0
	public void .ctor(WebConnectionGroup group) { }
}

// Namespace: System.Net

// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 209339-209409

internal abstract class AsyncProtocolRequest // TypeDefIndex: 2526
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA41EC Offset: 0xDA41EC VA: 0xDA41EC
	private readonly MobileAuthenticatedStream <Parent>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA41FC Offset: 0xDA41FC VA: 0xDA41FC
	private readonly bool <RunSynchronously>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA420C Offset: 0xDA420C VA: 0xDA420C
	private int <UserResult>k__BackingField; // 0x1C
	private int Started; // 0x20
	private int RequestedSize; // 0x24
	private int WriteRequested; // 0x28
	private readonly object locker; // 0x30

	// Properties
	public MobileAuthenticatedStream Parent { get; }
	public bool RunSynchronously { get; }
	public string Name { get; }
	public int UserResult { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDA45F4 Offset: 0xDA45F4 VA: 0xDA45F4
	// RVA: 0x1CF55BC Offset: 0x1CF55BC VA: 0x1CF55BC
	public MobileAuthenticatedStream get_Parent() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4604 Offset: 0xDA4604 VA: 0xDA4604
	// RVA: 0x1CF55C4 Offset: 0x1CF55C4 VA: 0x1CF55C4
	public bool get_RunSynchronously() { }

	// RVA: 0x1CF55CC Offset: 0x1CF55CC VA: 0x1CF55CC
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4614 Offset: 0xDA4614 VA: 0xDA4614
	// RVA: 0x1CF55F4 Offset: 0x1CF55F4 VA: 0x1CF55F4
	public int get_UserResult() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4624 Offset: 0xDA4624 VA: 0xDA4624
	// RVA: 0x1CF55FC Offset: 0x1CF55FC VA: 0x1CF55FC
	protected void set_UserResult(int value) { }

	// RVA: 0x1CF5354 Offset: 0x1CF5354 VA: 0x1CF5354
	public void .ctor(MobileAuthenticatedStream parent, bool sync) { }

	// RVA: 0x1CF5604 Offset: 0x1CF5604 VA: 0x1CF5604
	internal void RequestRead(int size) { }

	// RVA: 0x1CF569C Offset: 0x1CF569C VA: 0x1CF569C
	internal void RequestWrite() { }

	[AsyncStateMachineAttribute] // RVA: 0xDA4634 Offset: 0xDA4634 VA: 0xDA4634
	// RVA: 0x1CF56A8 Offset: 0x1CF56A8 VA: 0x1CF56A8
	internal Task<AsyncProtocolResult> StartOperation(CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xDA4698 Offset: 0xDA4698 VA: 0xDA4698
	// RVA: 0x1CF57B4 Offset: 0x1CF57B4 VA: 0x1CF57B4
	private Task ProcessOperation(CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xDA46FC Offset: 0xDA46FC VA: 0xDA46FC
	// RVA: 0x1CF58B4 Offset: 0x1CF58B4 VA: 0x1CF58B4
	private Task<Nullable<int>> InnerRead(CancellationToken cancellationToken) { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract AsyncOperationStatus Run(AsyncOperationStatus status);

	// RVA: 0x1CF59C4 Offset: 0x1CF59C4 VA: 0x1CF59C4 Slot: 3
	public override string ToString() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA2CDC Offset: 0xDA2CDC VA: 0xDA2CDC

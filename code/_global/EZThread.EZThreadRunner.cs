// namespace: (global)
// kind: class
// source: dump.cs lines 555419-555462

public class EZThread.EZThreadRunner // TypeDefIndex: 11007
{
	// Fields
	private bool running; // 0x10
	private Action action; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE4B318 Offset: 0xE4B318 VA: 0xE4B318
	private AutoResetEvent <SyncEvent>k__BackingField; // 0x20

	// Properties
	public AutoResetEvent SyncEvent { get; set; }

	// Methods

	// RVA: 0x16B737C Offset: 0x16B737C VA: 0x16B737C
	private void ThreadFunction() { }

	// RVA: 0x16B73BC Offset: 0x16B73BC VA: 0x16B73BC
	private void ThreadFunctionSync() { }

	// RVA: 0x16B6F24 Offset: 0x16B6F24 VA: 0x16B6F24
	internal void .ctor(Action action, bool synchronizeWithUpdate) { }

	// RVA: 0x16B6AA0 Offset: 0x16B6AA0 VA: 0x16B6AA0
	public void Stop() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69BC8 Offset: 0xE69BC8 VA: 0xE69BC8
	// RVA: 0x16B7414 Offset: 0x16B7414 VA: 0x16B7414
	public AutoResetEvent get_SyncEvent() { }

	[CompilerGeneratedAttribute] // RVA: 0xE69BD8 Offset: 0xE69BD8 VA: 0xE69BD8
	// RVA: 0x16B741C Offset: 0x16B741C VA: 0x16B741C
	private void set_SyncEvent(AutoResetEvent value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69BE8 Offset: 0xE69BE8 VA: 0xE69BE8
	// RVA: 0x16B7424 Offset: 0x16B7424 VA: 0x16B7424
	private void <.ctor>b__4_0(object s) { }

	[CompilerGeneratedAttribute] // RVA: 0xE69BF8 Offset: 0xE69BF8 VA: 0xE69BF8
	// RVA: 0x16B7428 Offset: 0x16B7428 VA: 0x16B7428
	private void <.ctor>b__4_1(object s) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3CAA8 Offset: 0xE3CAA8 VA: 0xE3CAA8

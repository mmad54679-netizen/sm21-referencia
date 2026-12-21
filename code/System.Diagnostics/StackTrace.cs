// namespace: System.Diagnostics
// kind: class
// source: dump.cs lines 169651-169709

public class StackTrace // TypeDefIndex: 1538
{
	// Fields
	public const int METHODS_TO_SKIP = 0;
	private StackFrame[] frames; // 0x10
	private readonly StackTrace[] captured_traces; // 0x18
	private bool debug_info; // 0x20
	private static bool isAotidSet; // 0x0
	private static string aotid; // 0x8

	// Properties
	public virtual int FrameCount { get; }

	// Methods

	// RVA: 0x211E170 Offset: 0x211E170 VA: 0x211E170
	public void .ctor() { }

	// RVA: 0x211E334 Offset: 0x211E334 VA: 0x211E334
	public void .ctor(bool fNeedFileInfo) { }

	// RVA: 0x211E368 Offset: 0x211E368 VA: 0x211E368
	public void .ctor(int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x211E1A0 Offset: 0x211E1A0 VA: 0x211E1A0
	private void init_frames(int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x211E3A8 Offset: 0x211E3A8 VA: 0x211E3A8
	private static StackFrame[] get_trace(Exception e, int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x211E3B0 Offset: 0x211E3B0 VA: 0x211E3B0
	public void .ctor(Exception e, bool fNeedFileInfo) { }

	// RVA: 0x211E3BC Offset: 0x211E3BC VA: 0x211E3BC
	public void .ctor(Exception e, int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x211E4BC Offset: 0x211E4BC VA: 0x211E4BC Slot: 4
	public virtual int get_FrameCount() { }

	// RVA: 0x211E4D4 Offset: 0x211E4D4 VA: 0x211E4D4 Slot: 5
	public virtual StackFrame GetFrame(int index) { }

	// RVA: 0x211E540 Offset: 0x211E540 VA: 0x211E540
	private static string GetAotId() { }

	// RVA: 0x211E614 Offset: 0x211E614 VA: 0x211E614
	private bool AddFrames(StringBuilder sb) { }

	// RVA: 0x211EB0C Offset: 0x211EB0C VA: 0x211EB0C
	internal void GetFullNameForStackTrace(StringBuilder sb, MethodBase mi) { }

	// RVA: 0x211EF24 Offset: 0x211EF24 VA: 0x211EF24 Slot: 3
	public override string ToString() { }

	// RVA: 0x211F048 Offset: 0x211F048 VA: 0x211F048
	internal string ToString(StackTrace.TraceFormat traceFormat) { }
}

// Namespace: 

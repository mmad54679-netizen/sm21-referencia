// namespace: System.Diagnostics
// kind: class
// source: dump.cs lines 169591-169650

public class StackFrame // TypeDefIndex: 1537
{
	// Fields
	public const int OFFSET_UNKNOWN = -1;
	private int ilOffset; // 0x10
	private int nativeOffset; // 0x14
	private long methodAddress; // 0x18
	private uint methodIndex; // 0x20
	private MethodBase methodBase; // 0x28
	private string fileName; // 0x30
	private int lineNumber; // 0x38
	private int columnNumber; // 0x3C
	private string internalMethodName; // 0x40

	// Methods

	// RVA: 0x211DD90 Offset: 0x211DD90 VA: 0x211DD90
	private static bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column) { }

	// RVA: 0x211DD98 Offset: 0x211DD98 VA: 0x211DD98
	public void .ctor() { }

	// RVA: 0x211DDF4 Offset: 0x211DDF4 VA: 0x211DDF4
	public void .ctor(int skipFrames, bool fNeedFileInfo) { }

	// RVA: 0x211DE60 Offset: 0x211DE60 VA: 0x211DE60 Slot: 4
	public virtual int GetFileLineNumber() { }

	// RVA: 0x211DE68 Offset: 0x211DE68 VA: 0x211DE68 Slot: 5
	public virtual string GetFileName() { }

	// RVA: 0x211DE70 Offset: 0x211DE70 VA: 0x211DE70
	internal string GetSecureFileName() { }

	// RVA: 0x211DF4C Offset: 0x211DF4C VA: 0x211DF4C Slot: 6
	public virtual int GetILOffset() { }

	// RVA: 0x211DF54 Offset: 0x211DF54 VA: 0x211DF54 Slot: 7
	public virtual MethodBase GetMethod() { }

	// RVA: 0x211DF5C Offset: 0x211DF5C VA: 0x211DF5C Slot: 8
	public virtual int GetNativeOffset() { }

	// RVA: 0x211DF64 Offset: 0x211DF64 VA: 0x211DF64
	internal long GetMethodAddress() { }

	// RVA: 0x211DF6C Offset: 0x211DF6C VA: 0x211DF6C
	internal uint GetMethodIndex() { }

	// RVA: 0x211DF74 Offset: 0x211DF74 VA: 0x211DF74
	internal string GetInternalMethodName() { }

	// RVA: 0x211DF7C Offset: 0x211DF7C VA: 0x211DF7C Slot: 3
	public override string ToString() { }
}

// Namespace: System.Diagnostics
[ComVisibleAttribute] // RVA: 0xD95A84 Offset: 0xD95A84 VA: 0xD95A84
[MonoTODOAttribute] // RVA: 0xD95A84 Offset: 0xD95A84 VA: 0xD95A84
[Serializable]

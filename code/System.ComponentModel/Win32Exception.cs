// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 216291-216331

public class Win32Exception : ExternalException, ISerializable // TypeDefIndex: 2735
{
	// Fields
	private readonly int nativeErrorCode; // 0x88
	private static bool s_ErrorMessagesInitialized; // 0x0
	private static Dictionary<int, string> s_ErrorMessage; // 0x8

	// Properties
	public int NativeErrorCode { get; }

	// Methods

	// RVA: 0x239E060 Offset: 0x239E060 VA: 0x239E060
	public void .ctor() { }

	// RVA: 0x239E0D0 Offset: 0x239E0D0 VA: 0x239E0D0
	public void .ctor(int error) { }

	// RVA: 0x239E270 Offset: 0x239E270 VA: 0x239E270
	public void .ctor(int error, string message) { }

	// RVA: 0x239E2A0 Offset: 0x239E2A0 VA: 0x239E2A0
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x239E338 Offset: 0x239E338 VA: 0x239E338
	public int get_NativeErrorCode() { }

	// RVA: 0x239E340 Offset: 0x239E340 VA: 0x239E340 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x239E158 Offset: 0x239E158 VA: 0x239E158
	internal static string GetErrorMessage(int error) { }

	// RVA: 0x239E40C Offset: 0x239E40C VA: 0x239E40C
	private static void InitializeErrorMessages() { }

	// RVA: 0x239F50C Offset: 0x239F50C VA: 0x239F50C
	private static void .cctor() { }
}

// Namespace: System.ComponentModel

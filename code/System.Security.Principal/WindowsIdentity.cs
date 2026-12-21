// namespace: System.Security.Principal
// kind: class
// source: dump.cs lines 82363-82422

public class WindowsIdentity : ClaimsIdentity, IIdentity, IDeserializationCallback, ISerializable, IDisposable // TypeDefIndex: 948
{
	// Fields
	private IntPtr _token; // 0x78
	private string _type; // 0x80
	private WindowsAccountType _account; // 0x88
	private bool _authenticated; // 0x8C
	private string _name; // 0x90
	private SerializationInfo _info; // 0x98
	private static IntPtr invalidWindows; // 0x0

	// Properties
	public sealed override string AuthenticationType { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x20765B0 Offset: 0x20765B0 VA: 0x20765B0
	public void .ctor(IntPtr userToken, string type, WindowsAccountType acctType, bool isAuthenticated) { }

	// RVA: 0x2076744 Offset: 0x2076744 VA: 0x2076744
	public void .ctor(SerializationInfo info, StreamingContext context) { }

	[ComVisibleAttribute] // RVA: 0xD9A698 Offset: 0xD9A698 VA: 0xD9A698
	// RVA: 0x2076770 Offset: 0x2076770 VA: 0x2076770 Slot: 14
	public void Dispose() { }

	// RVA: 0x20767B4 Offset: 0x20767B4 VA: 0x20767B4
	public static WindowsIdentity GetCurrent() { }

	// RVA: 0x2076858 Offset: 0x2076858 VA: 0x2076858 Slot: 15
	public virtual WindowsImpersonationContext Impersonate() { }

	// RVA: 0x2076968 Offset: 0x2076968 VA: 0x2076968 Slot: 6
	public sealed override string get_AuthenticationType() { }

	// RVA: 0x2076970 Offset: 0x2076970 VA: 0x2076970 Slot: 8
	public override string get_Name() { }

	// RVA: 0x20769EC Offset: 0x20769EC VA: 0x20769EC Slot: 12
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x2076C84 Offset: 0x2076C84 VA: 0x2076C84 Slot: 13
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2076610 Offset: 0x2076610 VA: 0x2076610
	private void SetToken(IntPtr token) { }

	// RVA: 0x2076854 Offset: 0x2076854 VA: 0x2076854
	internal static IntPtr GetCurrentToken() { }

	// RVA: 0x20769E8 Offset: 0x20769E8 VA: 0x20769E8
	private static string GetTokenName(IntPtr token) { }

	// RVA: 0x2076DA4 Offset: 0x2076DA4 VA: 0x2076DA4
	private static void .cctor() { }
}

// Namespace: System.Security.Principal
[ComVisibleAttribute] // RVA: 0xD910AC Offset: 0xD910AC VA: 0xD910AC

// namespace: Firebase.Auth
// kind: class
// source: dump.cs lines 363166-363213

public class UserInfoInterface : IUserInfo, IDisposable // TypeDefIndex: 6354
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public Uri PhotoUrl { get; }
	public string UserId { get; }
	public string Email { get; }
	public string DisplayName { get; }
	internal string PhotoUrlInternal { get; }
	public string ProviderId { get; }

	// Methods

	// RVA: 0x2562D98 Offset: 0x2562D98 VA: 0x2562D98
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x2562DFC Offset: 0x2562DFC VA: 0x2562DFC
	internal static HandleRef getCPtr(UserInfoInterface obj) { }

	// RVA: 0x2562E6C Offset: 0x2562E6C VA: 0x2562E6C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2562EDC Offset: 0x2562EDC VA: 0x2562EDC Slot: 10
	public virtual void Dispose() { }

	// RVA: 0x256304C Offset: 0x256304C VA: 0x256304C Slot: 6
	public Uri get_PhotoUrl() { }

	// RVA: 0x2563160 Offset: 0x2563160 VA: 0x2563160 Slot: 8
	public string get_UserId() { }

	// RVA: 0x25631FC Offset: 0x25631FC VA: 0x25631FC Slot: 5
	public string get_Email() { }

	// RVA: 0x2563298 Offset: 0x2563298 VA: 0x2563298 Slot: 4
	public string get_DisplayName() { }

	// RVA: 0x25630C4 Offset: 0x25630C4 VA: 0x25630C4
	internal string get_PhotoUrlInternal() { }

	// RVA: 0x2563334 Offset: 0x2563334 VA: 0x2563334 Slot: 7
	public string get_ProviderId() { }
}

// Namespace: Firebase.Auth

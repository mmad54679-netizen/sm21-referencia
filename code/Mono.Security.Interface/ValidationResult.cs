// namespace: Mono.Security.Interface
// kind: class
// source: dump.cs lines 171429-171453

public class ValidationResult // TypeDefIndex: 1646
{
	// Fields
	private bool trusted; // 0x10
	private bool user_denied; // 0x11
	private int error_code; // 0x14
	private Nullable<MonoSslPolicyErrors> policy_errors; // 0x18

	// Properties
	public bool Trusted { get; }
	public bool UserDenied { get; }

	// Methods

	// RVA: 0x25704EC Offset: 0x25704EC VA: 0x25704EC
	public void .ctor(bool trusted, bool user_denied, int error_code, Nullable<MonoSslPolicyErrors> policy_errors) { }

	// RVA: 0x2570548 Offset: 0x2570548 VA: 0x2570548
	public bool get_Trusted() { }

	// RVA: 0x2570550 Offset: 0x2570550 VA: 0x2570550
	public bool get_UserDenied() { }
}

// Namespace: Mono.Security.Interface

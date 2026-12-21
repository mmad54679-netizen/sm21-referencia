// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 256852-256874

public class CallSite // TypeDefIndex: 3675
{
	// Fields
	private static CacheDict<Type, Func<CallSiteBinder, CallSite>> s_siteCtors; // 0x0
	internal readonly CallSiteBinder _binder; // 0x10
	internal bool _match; // 0x18

	// Properties
	public CallSiteBinder Binder { get; }

	// Methods

	// RVA: 0x2B37C68 Offset: 0x2B37C68 VA: 0x2B37C68
	internal void .ctor(CallSiteBinder binder) { }

	// RVA: 0x2B37C94 Offset: 0x2B37C94 VA: 0x2B37C94
	public CallSiteBinder get_Binder() { }

	// RVA: 0x2B37C9C Offset: 0x2B37C9C VA: 0x2B37C9C
	public static CallSite Create(Type delegateType, CallSiteBinder binder) { }
}

// Namespace: System.Runtime.CompilerServices

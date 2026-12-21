// namespace: System.Security.Cryptography.X509Certificates
// kind: class
// source: dump.cs lines 217671-217700

internal static class X509Helper2 // TypeDefIndex: 2790
{
	// Methods

	// RVA: 0x1FBCD50 Offset: 0x1FBCD50 VA: 0x1FBCD50
	internal static void Initialize() { }

	// RVA: 0x1FBCDB8 Offset: 0x1FBCDB8 VA: 0x1FBCDB8
	internal static void ThrowIfContextInvalid(X509CertificateImpl impl) { }

	// RVA: 0x1FBCDC0 Offset: 0x1FBCDC0 VA: 0x1FBCDC0
	internal static X509Certificate2Impl Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags, bool disableProvider = False) { }

	// RVA: 0x1FBCE58 Offset: 0x1FBCE58 VA: 0x1FBCE58
	internal static X509Certificate2Impl Import(X509Certificate cert, bool disableProvider = False) { }

	// RVA: 0x1FBBA28 Offset: 0x1FBBA28 VA: 0x1FBBA28
	internal static X509ChainImpl CreateChainImpl(bool useMachineContext) { }

	// RVA: 0x1FBCF48 Offset: 0x1FBCF48 VA: 0x1FBCF48
	public static bool IsValid(X509ChainImpl impl) { }

	// RVA: 0x1FBB958 Offset: 0x1FBB958 VA: 0x1FBB958
	internal static void ThrowIfContextInvalid(X509ChainImpl impl) { }

	// RVA: 0x1FBCF5C Offset: 0x1FBCF5C VA: 0x1FBCF5C
	internal static Exception GetInvalidChainContextException() { }
}

// Namespace: 

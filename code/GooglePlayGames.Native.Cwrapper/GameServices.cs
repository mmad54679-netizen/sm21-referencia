// namespace: GooglePlayGames.Native.Cwrapper
// kind: class
// source: dump.cs lines 565559-565579

internal static class GameServices // TypeDefIndex: 11336
{
	// Methods

	// RVA: 0x287FAEC Offset: 0x287FAEC VA: 0x287FAEC
	internal static extern void GameServices_Flush(HandleRef self, GameServices.FlushCallback callback, IntPtr callback_arg) { }

	// RVA: 0x287FB8C Offset: 0x287FB8C VA: 0x287FB8C
	internal static extern bool GameServices_IsAuthorized(HandleRef self) { }

	// RVA: 0x287FC14 Offset: 0x287FC14 VA: 0x287FC14
	internal static extern void GameServices_Dispose(HandleRef self) { }

	// RVA: 0x287FC94 Offset: 0x287FC94 VA: 0x287FC94
	internal static extern void GameServices_SignOut(HandleRef self) { }

	// RVA: 0x287FD14 Offset: 0x287FD14 VA: 0x287FD14
	internal static extern void GameServices_StartAuthorizationUI(HandleRef self) { }
}

// Namespace: 

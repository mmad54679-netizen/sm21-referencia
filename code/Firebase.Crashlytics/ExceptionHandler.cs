// namespace: Firebase.Crashlytics
// kind: class
// source: dump.cs lines 364901-364928

internal class ExceptionHandler // TypeDefIndex: 6415
{
	// Fields
	private bool isRegistered; // 0x10

	// Methods

	// RVA: 0x2B76FB4 Offset: 0x2B76FB4 VA: 0x2B76FB4
	public void .ctor() { }

	// RVA: 0x2B77068 Offset: 0x2B77068 VA: 0x2B77068
	internal void Register() { }

	// RVA: 0x2B79738 Offset: 0x2B79738 VA: 0x2B79738
	internal void HandleException(object sender, UnhandledExceptionEventArgs eArgs) { }

	// RVA: 0x2B797E0 Offset: 0x2B797E0 VA: 0x2B797E0
	internal void HandleLog(string message, string stackTraceString, LogType type) { }

	// RVA: 0x2B798BC Offset: 0x2B798BC VA: 0x2B798BC
	private string[] getMessageParts(string message) { }

	// RVA: 0x2B79B70 Offset: 0x2B79B70 VA: 0x2B79B70 Slot: 4
	internal virtual void LogException(LoggedException e) { }
}

// Namespace: Firebase.Crashlytics
[PreserveAttribute] // RVA: 0xE0E988 Offset: 0xE0E988 VA: 0xE0E988

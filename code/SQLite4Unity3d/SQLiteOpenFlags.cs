// namespace: SQLite4Unity3d
// kind: enum
// source: dump.cs lines 552584-552602

public enum SQLiteOpenFlags // TypeDefIndex: 10953
{
	// Fields
	public int value__; // 0x0
	public const SQLiteOpenFlags ReadOnly = 1;
	public const SQLiteOpenFlags ReadWrite = 2;
	public const SQLiteOpenFlags Create = 4;
	public const SQLiteOpenFlags NoMutex = 32768;
	public const SQLiteOpenFlags FullMutex = 65536;
	public const SQLiteOpenFlags SharedCache = 131072;
	public const SQLiteOpenFlags PrivateCache = 262144;
	public const SQLiteOpenFlags ProtectionComplete = 1048576;
	public const SQLiteOpenFlags ProtectionCompleteUnlessOpen = 2097152;
	public const SQLiteOpenFlags ProtectionCompleteUntilFirstUserAuthentication = 3145728;
	public const SQLiteOpenFlags ProtectionNone = 4194304;
}

// Namespace: SQLite4Unity3d
[FlagsAttribute] // RVA: 0xE38710 Offset: 0xE38710 VA: 0xE38710

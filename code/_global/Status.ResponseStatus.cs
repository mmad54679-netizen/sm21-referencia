// namespace: (global)
// kind: enum
// source: dump.cs lines 567318-567331

internal enum Status.ResponseStatus // TypeDefIndex: 11405
{
	// Fields
	public int value__; // 0x0
	public const Status.ResponseStatus VALID = 1;
	public const Status.ResponseStatus VALID_BUT_STALE = 2;
	public const Status.ResponseStatus ERROR_LICENSE_CHECK_FAILED = -1;
	public const Status.ResponseStatus ERROR_INTERNAL = -2;
	public const Status.ResponseStatus ERROR_NOT_AUTHORIZED = -3;
	public const Status.ResponseStatus ERROR_VERSION_UPDATE_REQUIRED = -4;
	public const Status.ResponseStatus ERROR_TIMEOUT = -5;
}

// Namespace: 

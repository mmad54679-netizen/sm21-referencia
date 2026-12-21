// namespace: (global)
// kind: enum
// source: dump.cs lines 565293-565306

internal enum CommonErrorStatus.ResponseStatus // TypeDefIndex: 11321
{
	// Fields
	public int value__; // 0x0
	public const CommonErrorStatus.ResponseStatus VALID = 1;
	public const CommonErrorStatus.ResponseStatus VALID_BUT_STALE = 2;
	public const CommonErrorStatus.ResponseStatus ERROR_LICENSE_CHECK_FAILED = -1;
	public const CommonErrorStatus.ResponseStatus ERROR_INTERNAL = -2;
	public const CommonErrorStatus.ResponseStatus ERROR_NOT_AUTHORIZED = -3;
	public const CommonErrorStatus.ResponseStatus ERROR_VERSION_UPDATE_REQUIRED = -4;
	public const CommonErrorStatus.ResponseStatus ERROR_TIMEOUT = -5;
}

// Namespace: 

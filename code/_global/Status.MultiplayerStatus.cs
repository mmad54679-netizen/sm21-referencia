// namespace: (global)
// kind: enum
// source: dump.cs lines 567371-567389

internal enum Status.MultiplayerStatus // TypeDefIndex: 11409
{
	// Fields
	public int value__; // 0x0
	public const Status.MultiplayerStatus VALID = 1;
	public const Status.MultiplayerStatus VALID_BUT_STALE = 2;
	public const Status.MultiplayerStatus ERROR_INTERNAL = -2;
	public const Status.MultiplayerStatus ERROR_NOT_AUTHORIZED = -3;
	public const Status.MultiplayerStatus ERROR_VERSION_UPDATE_REQUIRED = -4;
	public const Status.MultiplayerStatus ERROR_TIMEOUT = -5;
	public const Status.MultiplayerStatus ERROR_MATCH_ALREADY_REMATCHED = -7;
	public const Status.MultiplayerStatus ERROR_INACTIVE_MATCH = -8;
	public const Status.MultiplayerStatus ERROR_INVALID_RESULTS = -9;
	public const Status.MultiplayerStatus ERROR_INVALID_MATCH = -10;
	public const Status.MultiplayerStatus ERROR_MATCH_OUT_OF_DATE = -11;
	public const Status.MultiplayerStatus ERROR_REAL_TIME_ROOM_NOT_JOINED = -17;
}

// Namespace: 

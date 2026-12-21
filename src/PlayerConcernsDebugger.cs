using UnityEngine;

public class PlayerConcernsDebugger : MonoBehaviour
{
	public PlayerConcernsDebugConfig LogConcernsBasic;

	public PlayerConcernsDebugConfig LogLeagueConcerns;

	public PlayerConcernsDebugConfig LogAllClubConcerns;

	private static PlayerConcernsDebugger _003CInstance_003Ek__BackingField;

	public static PlayerConcernsDebugger Instance
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	private static void RuntimeInit()
	{
		throw null;
	}

	public static void Log(IPlayerConcernDebug type, string msg)
	{
		throw null;
	}

	public bool IsLoggable(IPlayerConcernDebug type, short clubID)
	{
		throw null;
	}

	public bool IsLoggable(IPlayerConcernDebug type, int playerID)
	{
		throw null;
	}

	public bool IsLoggable(IPlayerConcernDebug type)
	{
		throw null;
	}

	private bool IsLoggable(PlayerConcernsDebugConfig config, IPlayerConcernDebug type)
	{
		throw null;
	}

	public PlayerConcernsDebugger()
	{
		throw null;
	}
}

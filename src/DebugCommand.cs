using System;

public class DebugCommand : DebugCommandBase
{
	private Action command;

	public DebugCommand(string id, string description, string format, Action command)
	{
		throw null;
	}

	public void Invoke()
	{
		throw null;
	}
}
public class DebugCommand<T> : DebugCommandBase
{
	private Action<T> command;

	public DebugCommand(string id, string description, string format, Action<T> command)
	{
		throw null;
	}

	public void Invoke(T value)
	{
		throw null;
	}
}

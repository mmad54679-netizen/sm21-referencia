public abstract class ConsoleCommand
{
	private string _003Ccommand_003Ek__BackingField;

	private string[] _003CAbstractedCommands_003Ek__BackingField;

	private string _003Chelp_003Ek__BackingField;

	private bool _003CdisplayInHelp_003Ek__BackingField;

	public string command
	{
		get
		{
			throw null;
		}
		protected set
		{
			throw null;
		}
	}

	public string[] AbstractedCommands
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

	public string help
	{
		get
		{
			throw null;
		}
		protected set
		{
			throw null;
		}
	}

	public bool displayInHelp
	{
		get
		{
			throw null;
		}
		protected set
		{
			throw null;
		}
	}

	public ConsoleCommand(string command, string help, bool displayinhelp, string[] AbstractedCommands)
	{
		throw null;
	}

	public virtual void ExecuteCommand(Console console, string[] args)
	{
		throw null;
	}

	public virtual void HelpCommand(Console console)
	{
		throw null;
	}
}

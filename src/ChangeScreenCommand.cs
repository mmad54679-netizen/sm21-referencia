public abstract class ChangeScreenCommand
{
	public abstract int GetScreenID();

	public abstract void Execute();

	protected ChangeScreenCommand()
	{
		throw null;
	}
}

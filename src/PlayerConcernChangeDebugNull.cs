public class PlayerConcernChangeDebugNull : PlayerConcernChangeDebug
{
	public PlayerConcernChangeDebugNull(int playerID, sbyte concernChange, sbyte concernValue)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	public override void WriteToSql()
	{
		throw null;
	}
}

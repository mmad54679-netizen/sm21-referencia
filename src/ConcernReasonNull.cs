public class ConcernReasonNull : ConcernReason
{
	public override string GetTextID(int level, int playerID)
	{
		throw null;
	}

	public ConcernReasonNull()
	{
		throw null;
	}
}

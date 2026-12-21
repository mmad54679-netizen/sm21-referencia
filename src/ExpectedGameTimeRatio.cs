public abstract class ExpectedGameTimeRatio
{
	private PlayerData _playerData;

	protected abstract float GetMinExpectedGameTimeRatio(ePlayerSquadStatus status);

	protected abstract float GetMaxExpectedGameTimeRatio(ePlayerSquadStatus status);

	public ExpectedGameTimeRatio(PlayerData playerData)
	{
		throw null;
	}

	public float CalculateMinExpectedGameTimeRatio(ePlayerSquadStatus status, bool useHiddenAttrs = true)
	{
		throw null;
	}

	public float CalculateMaxExpectedGameTimeRatio(ePlayerSquadStatus status, bool useHiddenAttrs = true)
	{
		throw null;
	}

	private float GetGameTimeRatioLeeway()
	{
		throw null;
	}
}

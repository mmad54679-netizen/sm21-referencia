public class OutfielderExpectedGameTimeRatio : ExpectedGameTimeRatio
{
	private const float KeyPlayerExpectedRatio = 0.8f;

	private const float FirstTeamPlayerExpectedRatio = 0.65f;

	private const float RotationPlayerExpectedRatio = 0.33f;

	private const float BackupPlayerExpectedRatio = 0.15f;

	private const float DefaultExpectedRatio = 0f;

	public OutfielderExpectedGameTimeRatio(PlayerData playerData)
	{
		throw null;
	}

	protected override float GetMinExpectedGameTimeRatio(ePlayerSquadStatus status)
	{
		throw null;
	}

	protected override float GetMaxExpectedGameTimeRatio(ePlayerSquadStatus status)
	{
		throw null;
	}
}

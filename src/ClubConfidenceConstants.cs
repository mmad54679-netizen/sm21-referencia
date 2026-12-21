public class ClubConfidenceConstants
{
	public enum ConfidenceHighlight
	{
		WonComp,
		GoodResults,
		MeetingExpectations,
		CompletedObjective,
		BadResults,
		NotMeetingExpectations,
		FailedObjective
	}

	public const int OppLowRatedWin = 0;

	public const int OppLowMidRatedWin = 1;

	public const int OppSameRatedWin = 2;

	public const int OppHighMidRatedWin = 3;

	public const int OppHighRatedWin = 4;

	public const int OppLowRatedDraw = -2;

	public const int OppLowMidRatedDraw = -1;

	public const int OppSameRatedDraw = 0;

	public const int OppHighMidRatedDraw = 1;

	public const int OppHighRatedDraw = 2;

	public const int OppLowRatedLoss = -4;

	public const int OppLowMidRatedLoss = -3;

	public const int OppSameRatedLoss = -2;

	public const int OppHighMidRatedLoss = -1;

	public const int OppHighRatedLoss = 0;

	public const int ObjectiveShortCompleteAmount = 5;

	public const int ObjectiveLongCompleteAmount = 10;

	public const int ObjectiveShortFailAmount = -5;

	public const int ObjectiveLongFailAmount = -10;

	public const int ContWin = 20;

	public const int DomesticCup = 10;

	public const int LeagueWin = 10;

	public ClubConfidenceConstants()
	{
		throw null;
	}
}

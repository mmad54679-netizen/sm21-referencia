using System;

public class GameLoopController
{
	private static GameLoopController _003CInstance_003Ek__BackingField;

	private bool stopLooping;

	private bool delayLooping;

	private ChangeScreenCommand changeScreenCommand;

	private ChangeScreenCommand delayScreenCommand;

	private DateTime lastMessageDate;

	public float DelayInSecs;

	public static GameLoopController Instance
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

	static GameLoopController()
	{
		throw null;
	}

	public bool IsPaused()
	{
		throw null;
	}

	public bool IsDelayed()
	{
		throw null;
	}

	public void SetIsDelayed(bool set)
	{
		throw null;
	}

	private void DelayeGameLoop(ChangeScreenCommand changeScreenCommand)
	{
		throw null;
	}

	private void PauseGameLoop(ChangeScreenCommand changeScreenCommand)
	{
		throw null;
	}

	public void PauseGameLoop(int screenID = -1)
	{
		throw null;
	}

	public void PauseGameLoopForContinentalDraw(ContinentalComp continentalComp)
	{
		throw null;
	}

	public void PauseGameLoopForSacking()
	{
		throw null;
	}

	public void PauseGameLoopForCupDraw(Cup cup)
	{
		throw null;
	}

	public void PauseGameLoopForMatchdayFixturesScreen()
	{
		throw null;
	}

	public void DelayGameLoopForMatchdayFixturesScreen()
	{
		throw null;
	}

	public void PauseGameLoopForMatchdayPreviewScreen()
	{
		throw null;
	}

	public void PauseGameLoopForMatchdayResultsScreen()
	{
		throw null;
	}

	public void DelayGameLoopForMatchdayResultsScreen()
	{
		throw null;
	}

	public void PauseGameLoopForMatchdaySquadNumberModal()
	{
		throw null;
	}

	public void PauseGameLoopForPreMatchBoostModal(MatchdayBoost matchdayBoost)
	{
		throw null;
	}

	public void PauseGameLoopEndOfSeason()
	{
		throw null;
	}

	private void OverrideNextScreenIfHigherPriority(ChangeScreenCommand nextScreenCommand)
	{
		throw null;
	}

	private int GetScreenPriority(int screenID)
	{
		throw null;
	}

	public void ShowInboxIfApplicable()
	{
		throw null;
	}

	public void ShowNextScreen()
	{
		throw null;
	}

	public void ShowDelayScreen()
	{
		throw null;
	}

	private bool NewUnreadMessageAvailable()
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public GameLoopController()
	{
		throw null;
	}
}

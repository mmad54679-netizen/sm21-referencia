using System.Collections.Generic;
using UnityEngine;

public class RandomEvent : MonoBehaviour
{
	private enum MatchOdds
	{
		evens,
		slightFavourites,
		strongFavourites
	}

	public enum QuestionType
	{
		LowBalance,
		Discipline,
		Cup,
		NextFixture,
		NewSigning,
		Goal,
		HighMorale
	}

	public static bool MEDIA_QUESTIONS_ON;

	public static bool MEDIA_QUESTION_SENT_TODAY;

	private const int CONST_MORALE_SLIGHTLY_INCREASED = 1;

	private const int CONST_MORALE_INCREASED = 2;

	private const int CONST_MORALE_GREATLY_INCREASED = 3;

	private const int CONST_MORALE_SLIGHTLY_DECREASED = -1;

	private const int CONST_MORALE_DECREASED = -2;

	private const int CONST_MORALE_GREATLY_DECREASED = -3;

	private const int CONST_ONE_PLAYER_AFFECTED = 1;

	private const int CONST_TWO_PLAYERS_AFFECTED = 2;

	private const int CONST_THREE_PLAYERS_AFFECTED = 3;

	private const int CONST_FOUR_PLAYERS_AFFECTED = 4;

	public static bool SendMediaQuestion(QuestionType type, Fixture fix, int one, int two, int three, int four)
	{
		throw null;
	}

	public static void isLowBalanceEvent()
	{
		throw null;
	}

	public static void isDisciplineEvent()
	{
		throw null;
	}

	public static void isPositiveReportEvent()
	{
		throw null;
	}

	public static void isCupDrawEvent(Fixture fix, int associd, int round, short managedclubid, short opponentclubid)
	{
		throw null;
	}

	public static void IsGoalsEvent(Fixture fixture)
	{
		throw null;
	}

	public static bool IsNextFixtureEvent(Fixture fixture)
	{
		throw null;
	}

	public static string[] IdToParams(string id)
	{
		throw null;
	}

	public static void ClearOldMessages()
	{
		throw null;
	}

	public static bool IsPreMatchMessage(Message message)
	{
		throw null;
	}

	public static void IsNewSigningEvent(int playerID, int clubIdFrom, int clubIdTo, float value)
	{
		throw null;
	}

	public static void AnswerQuestion(int selectResponse, string id, int messageType, int exInfo)
	{
		throw null;
	}

	public static void affectMoraleSingle(int playerID, int maxMoraleChange)
	{
		throw null;
	}

	public static void affectFavouriteTeammatesMorale(int maxAffected, int maxMoraleChange, int playerID, bool affectPlayer)
	{
		throw null;
	}

	public static void affectMorale(int maxAffected, int maxMoraleChange)
	{
		throw null;
	}

	private static void AdviseManagerOfPlayerConcerns(int moraleChange, List<int> affectedPlayers)
	{
		throw null;
	}

	private static void AdviseManagerOfPlayerConcerns(int moraleChange, List<int> affectedPlayers, int playerID)
	{
		throw null;
	}

	public RandomEvent()
	{
		throw null;
	}

	static RandomEvent()
	{
		throw null;
	}
}

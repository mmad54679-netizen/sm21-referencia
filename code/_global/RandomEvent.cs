// namespace: (global)
// kind: class
// source: dump.cs lines 523890-523966

public class RandomEvent : MonoBehaviour // TypeDefIndex: 10245
{
	// Fields
	public static bool MEDIA_QUESTIONS_ON; // 0x0
	public static bool MEDIA_QUESTION_SENT_TODAY; // 0x1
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

	// Methods

	// RVA: 0x1437344 Offset: 0x1437344 VA: 0x1437344
	public static bool SendMediaQuestion(RandomEvent.QuestionType type, Fixture fix, int one, int two, int three, int four) { }

	// RVA: 0x14374F8 Offset: 0x14374F8 VA: 0x14374F8
	public static void isLowBalanceEvent() { }

	// RVA: 0x14376F0 Offset: 0x14376F0 VA: 0x14376F0
	public static void isDisciplineEvent() { }

	// RVA: 0x14382B4 Offset: 0x14382B4 VA: 0x14382B4
	public static void isPositiveReportEvent() { }

	// RVA: 0x14377E0 Offset: 0x14377E0 VA: 0x14377E0
	public static void isCupDrawEvent(Fixture fix, int associd, int round, short managedclubid, short opponentclubid) { }

	// RVA: 0x1437F38 Offset: 0x1437F38 VA: 0x1437F38
	public static void IsGoalsEvent(Fixture fixture) { }

	// RVA: 0x1437A58 Offset: 0x1437A58 VA: 0x1437A58
	public static bool IsNextFixtureEvent(Fixture fixture) { }

	// RVA: 0x14384C8 Offset: 0x14384C8 VA: 0x14384C8
	public static string[] IdToParams(string id) { }

	// RVA: 0x14385C4 Offset: 0x14385C4 VA: 0x14385C4
	public static void ClearOldMessages() { }

	// RVA: 0x1438794 Offset: 0x1438794 VA: 0x1438794
	public static bool IsPreMatchMessage(Message message) { }

	// RVA: 0x1437ED4 Offset: 0x1437ED4 VA: 0x1437ED4
	public static void IsNewSigningEvent(int playerID, int clubIdFrom, int clubIdTo, float value) { }

	// RVA: 0x1438838 Offset: 0x1438838 VA: 0x1438838
	public static void AnswerQuestion(int selectResponse, string id, int messageType, int exInfo) { }

	// RVA: 0x1439A8C Offset: 0x1439A8C VA: 0x1439A8C
	public static void affectMoraleSingle(int playerID, int maxMoraleChange) { }

	// RVA: 0x1439BC4 Offset: 0x1439BC4 VA: 0x1439BC4
	public static void affectFavouriteTeammatesMorale(int maxAffected, int maxMoraleChange, int playerID, bool affectPlayer) { }

	// RVA: 0x1439EC8 Offset: 0x1439EC8 VA: 0x1439EC8
	public static void affectMorale(int maxAffected, int maxMoraleChange) { }

	// RVA: 0x143A2B8 Offset: 0x143A2B8 VA: 0x143A2B8
	private static void AdviseManagerOfPlayerConcerns(int moraleChange, List<int> affectedPlayers) { }

	// RVA: 0x143A180 Offset: 0x143A180 VA: 0x143A180
	private static void AdviseManagerOfPlayerConcerns(int moraleChange, List<int> affectedPlayers, int playerID) { }

	// RVA: 0x143A3D0 Offset: 0x143A3D0 VA: 0x143A3D0
	public void .ctor() { }

	// RVA: 0x143A3D8 Offset: 0x143A3D8 VA: 0x143A3D8
	private static void .cctor() { }
}

// Namespace: 

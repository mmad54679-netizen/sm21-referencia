// namespace: (global)
// kind: class
// source: dump.cs lines 450905-450986

public static class cDecisionConstants // TypeDefIndex: 8634
{
	// Fields
	public static readonly cDecisionResult EMPTY_RESULT; // 0x0
	public const int CONST_UNKNOWN_DECISION_INDEX = -1;
	public const float FORWARD_RUNS_MINIMUM_ENERGY = 0.4;
	public const float SCORE_MAX_FORMATION_RUN = 0;
	public const float SCORE_MAX_ATT_PEEL_AWAY = 90;
	public const float SCORE_MAX_ATT_BETWEEN_LINES = 90;
	public const float SCORE_MAX_ATT_SHOW_FOR_PASS = 50;
	public const float SCORE_MAX_ATT_SUPPORT_PLAYER = 50;
	public const float SCORE_MAX_ATT_MIDFIELD_RUN = 50;
	public const float SCORE_MAX_ATT_INTO_BOX = 70;
	public const string REASON_DEFAULT = "";
	public const string REASON_TACKLE_PLAYER_NOT_ON_PITCH = "Tackle involves a player that is no longer on the pitch";
	public const string REASON_TACKLE_RESTITUTION_LOW = "Restitution too low";
	public const string REASON_CONTROL_PREVIOUS_ACTION = "Previous action wasn\'t shoot, long ball, intercept or pass";
	public const string REASON_CONTROL_KEEPER_PASS = "Keeper passed to this player";
	public const string REASON_CONTROL_COMPOSED = "Too composed to control the ball";
	public const string REASON_CONTROL_GROUND = "No need to control the ball low to the ground";
	public const string REASON_CONTROL_GOALKEEPER_AIR = "Goalkeeper cannot control the ball in the air";
	public const string REASON_MARKING_POSITION_IGNORED = "Playing in a position not requiring to mark";
	public const string REASON_NOT_ENOUGH_ENERGY = "Not enough energy.";
	public const string REASON_FORWARD_RUN_CLOSE_TO_OFFSIDE = "This player is too far up the pitch to make a forward run";
	public const string REASON_FORWARD_RUN_OUT_OF_RANGE = "No opposition player close enough";
	public const string REASON_FAILED_DICE_ROLL = "Failed random chance dice roll";
	public const string REASON_MOVEMENT_ATTRIBUTE_REJECTED = "Failed a dice roll based on this players movement attribute";
	public const string REASON_PASS_OPTION_TOO_FAR_FROM_BALL = "This player is too far away from the ball to make themselves a pass option";
	public const string REASON_PASS_OPTION_TOO_CLOSE_TO_BALL = "This player is too close to the ball to make themselves a pass option";
	public const string REASON_PASS_OPTION_FREE_BALL = "No passing options during a free ball";
	public const string REASON_PASS_OPTION_TOO_FAR_FROM_FORMATION = "This player is too far away from formation, they need to get back first";
	public const string REASON_MIDFIELD_TOO_SPREAD = "The average position of your midfield players is too far away from the intended formation shape";
	public const string REASON_MIDFIELD_RUN_CHANCE_FAILED = "Failed dice roll for chance to run";
	public const string REASON_MIDFIELD_RUN_OUT_OF_POSITION = "Player is too far out of position to run";
	public const string REASON_MIDFIELD_RUN_IN_BOX = "Player can\'t make a midfield run in the box";
	public const string REASON_BOX_RUN_FORWARDS_ONLY = "Only midifield and forward players can make runs into the box";
	public const string REASON_BOX_RUN_DEEP_ROLE = "This players role isn\'t appropriate for making runs into the box";
	public const string REASON_BOX_RUN_BALL_NOT_WIDE = "The ball is not in a crossing position";
	public const string REASON_BOX_RUN_PLAYER_OFFSIDE = "Player must get onside first before making a run into the box";
	public const string REASON_BOX_RUN_NOT_ENOUGH_IN_ROW = "Not safe for any players from this formation row to get into the box";
	public const string REASON_BOX_RUN_MAX_PLAYERS_REACHED = "Maximum number of players from my formation row are making runs";
	public const string REASON_BOX_RUN_OPPOSITION_NOT_DROPPED = "The opposition team has not dropped back into their box yet, running into the box will make you offside";
	public const string REASON_SUPPORT_ALREADY_CLOSE_PLAYERS = "The player with the ball has neaby support";
	public const string REASON_SUPPORT_TEAMMATES_TOO_FAR = "All players are too far from the player with ball";
	public const string REASON_SUPPORT_PLAYER_NOT_CLOSEST = "This player is not the best distance or position";
	public const string REASON_NO_BETTER_OPTION_THAN_DEFAULT = "The best index for run was the same as the default point";
	public const string REASON_FK_FWD_PASS_DENIED = "No passes allowed beyond 5m into the opposition half, further than this, it failed a 20% dice roll";
	public const string REASON_NO_FWD_PASSES_ALLOWED = "Opposition team can\'t pass (debugLetBotPass value set to false)";
	public const string REASON_LONG_BALL_TOO_HIGH = "Ball is too high off the ground to attempt a long ball";
	public const string REASON_NO_BEST_PASS_OPTION = "No good options for forward pass";
	public const string SCORE_SPACE = "Space score";
	public const string SCORE_ATTACK_STYLE = "Attack Style";
	public const string SCORE_TARGET_MAN = "Target Man Mod";
	public const string SCORE_PLAYMAKER = "Playmaker Mod";
	public const string SCORE_MIDFIELD = "Midfield Mod";
	public const string SCORE_DIFFERENCE = "Difference Score";
	public const string SCORE_DISTANCE = "Distance Score";
	public const string SCORE_VELOCITY = "Velocity towards goal score";
	public const string SCORE_DIST_GOAL = "Distance from goal score";
	public const string SCORE_PASS_STYLE = "Passing Style";
	public const string SCORE_CROWDED_BOX = "Crowded Box";
	public const string SCORE_NORMAL_CLEAR = "NORMAL clear, starting weight";
	public const string SCORE_SUPPORT = "Supporting target player";
	public const string SCORE_ATT_MINDED = "Attack Minded";
	public const string SCORE_BOX_ZONE = "Box goldilocks zone";

	// Methods

	// RVA: 0x14AF7C8 Offset: 0x14AF7C8 VA: 0x14AF7C8
	public static string GetOnBallDecisionName(eOnBallDecisions decision) { }

	// RVA: 0x14AF95C Offset: 0x14AF95C VA: 0x14AF95C
	public static string GetAttackingDecisionName(eAttackingDecisions decision) { }

	// RVA: 0x14AFAB4 Offset: 0x14AFAB4 VA: 0x14AFAB4
	public static string GetDefendingDecisionName(eDefensiveDecisions decision) { }

	// RVA: 0x14AFBB0 Offset: 0x14AFBB0 VA: 0x14AFBB0
	private static void .cctor() { }
}

// Namespace: 

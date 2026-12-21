using System;
using System.Collections.Generic;

public class Messages
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<Message, bool> _003C_003E9__4_0;

		public static Func<PromiseResponseOption, ResponseEffectID> _003C_003E9__13_0;

		public static Func<int, byte> _003C_003E9__49_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CGetNumUnreadInboxMessages_003Eb__4_0(Message x)
		{
			throw null;
		}

		internal ResponseEffectID _003CSetUpConcernsMessage_003Eb__13_0(PromiseResponseOption x)
		{
			throw null;
		}

		internal byte _003CTransferKeyPoints_003Eb__49_0(int x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public Message message;

		public _003C_003Ec__DisplayClass13_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_1
	{
		public int i;

		public _003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass13_1()
		{
			throw null;
		}

		internal bool _003CSetUpConcernsMessage_003Eb__1(PromiseResponseOption x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public string messageName;

		public _003C_003Ec__DisplayClass18_0()
		{
			throw null;
		}

		internal bool _003CReturnTemplate_003Eb__0(MessageTemplate i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public DateTime returnDate;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal bool _003CGetInjuryFixtures_003Eb__0(ClubScheduleInfo x)
		{
			throw null;
		}
	}

	public static List<MessageTemplate> MessageTemplates;

	public string sponsorName;

	public static Dictionary<string, List<string>> Newspapers;

	public static List<string> chineseNewspapers;

	public static void CleanupInbox()
	{
		throw null;
	}

	public static void RefreshMessages()
	{
		throw null;
	}

	public static int GetNumUnreadInboxMessages()
	{
		throw null;
	}

	public static Message Add(int msgType, object[] variableArgumentPlaceholder)
	{
		throw null;
	}

	public static Message GetNewestMessage()
	{
		throw null;
	}

	public static Message GetNewestWorldNews()
	{
		throw null;
	}

	public static Message SetupMessage(MessageTemplate template, Dictionary<string, string> replacements)
	{
		throw null;
	}

	public static void SetUpReplacementDictionary(MatchMessage match, Dictionary<string, string> replacements, MessageTemplate template = null)
	{
		throw null;
	}

	public static void SetUpReplacementDictionary(PlayerMessage player, Dictionary<string, string> replacements)
	{
		throw null;
	}

	public static void SetUpReplacementDictionary(ClubMessage club, Dictionary<string, string> replacements)
	{
		throw null;
	}

	public static string ConfigureChallengeStartMessage(string text)
	{
		throw null;
	}

	public static void SetUpConcernsMessage(Message message)
	{
		throw null;
	}

	private static string SetUpConcernsPlaceholders(string text, float value)
	{
		throw null;
	}

	public static string GetSeasonObjectiveMessage(OverallObjective objective)
	{
		throw null;
	}

	public static Message AddMessage(Message msg)
	{
		throw null;
	}

	public static MessageTemplate GetTemplate(MessageID ID)
	{
		throw null;
	}

	public static MessageTemplate ReturnTemplate(string messageName)
	{
		throw null;
	}

	public static int ChoseCupRoundMessageIndex(Cup messageCup)
	{
		throw null;
	}

	public static List<PlayerMessage> CreatePlayerList(List<int> IDs)
	{
		throw null;
	}

	public static List<PlayerMessage> CreatePlayerList(List<Transfer> IDs)
	{
		throw null;
	}

	public static List<MatchMessage> CreateMatchList(List<FirstFixtureDetails> fixtures)
	{
		throw null;
	}

	public static List<MatchMessage> CreateMatchList(List<Fixture> fixtures)
	{
		throw null;
	}

	public static int ChoseBidRejectionReason(eBidStatus reason)
	{
		throw null;
	}

	public static int ChoseCupRoundMessage(Cup cup)
	{
		throw null;
	}

	public static void SetupSponsorContent(Dictionary<string, string> replacements, int SpecificSponsorID = -1)
	{
		throw null;
	}

	public static void DeleteAtIndex(int index)
	{
		throw null;
	}

	public static void DeleteAllMessages()
	{
		throw null;
	}

	public static string GetParamsAsString(object[] Mparams)
	{
		throw null;
	}

	public static void DeleteMessage(int index, bool refreshInboxScreen = false)
	{
		throw null;
	}

	public static void DeleteLoanBidReceivedForPlayer(int playerid, short clubidfrom)
	{
		throw null;
	}

	public static void DeleteTransferBidRecievedForPlayer(int playerId, short clubIdFrom)
	{
		throw null;
	}

	public static void DeleteOffersReceivedForPlayer(int playerID)
	{
		throw null;
	}

	public static void DeleteMessagesForWithdrawnBid(int playerId)
	{
		throw null;
	}

	public static void DeleteContractMessagesForPlayer(int playerID)
	{
		throw null;
	}

	public static void DeleteOldConcernsMessages()
	{
		throw null;
	}

	public static string SetupMatchResultText(Fixture fix)
	{
		throw null;
	}

	public static int RandomIndex(int maximRange = 100)
	{
		throw null;
	}

	public static bool CheckIfValidCountry(int continentID, int countryID)
	{
		throw null;
	}

	public static string GetRandomManagerQuote(MessageID templateID)
	{
		throw null;
	}

	public static string RandomNegativePlayerReport(int playerID)
	{
		throw null;
	}

	public static string RandomPositivePlayerReport(int playerID)
	{
		throw null;
	}

	public static void SelectConcernResponse(Message message)
	{
		throw null;
	}

	public static bool IsFullMatch(MessageID ID)
	{
		throw null;
	}

	public static List<FirstFixtureDetails> GetInjuryFixtures(int playerID)
	{
		throw null;
	}

	public static string FormatDayDate(int day)
	{
		throw null;
	}

	public static string TransferKeyPoints(int playerID)
	{
		throw null;
	}

	public Messages()
	{
		throw null;
	}

	static Messages()
	{
		throw null;
	}
}

// namespace: (global)
// kind: class
// source: dump.cs lines 508609-508766

public class Messages // TypeDefIndex: 9870
{
	// Fields
	public static List<MessageTemplate> MessageTemplates; // 0x0
	public string sponsorName; // 0x10
	public static Dictionary<string, List<string>> Newspapers; // 0x8
	public static List<string> chineseNewspapers; // 0x10

	// Methods

	// RVA: 0x16686A8 Offset: 0x16686A8 VA: 0x16686A8
	public static void CleanupInbox() { }

	// RVA: 0x1668860 Offset: 0x1668860 VA: 0x1668860
	public static void RefreshMessages() { }

	// RVA: 0x1668994 Offset: 0x1668994 VA: 0x1668994
	public static int GetNumUnreadInboxMessages() { }

	// RVA: 0x1668AE8 Offset: 0x1668AE8 VA: 0x1668AE8
	public static Message Add(int msgType, object[] variableArgumentPlaceholder) { }

	// RVA: 0x1668AF0 Offset: 0x1668AF0 VA: 0x1668AF0
	public static Message GetNewestMessage() { }

	// RVA: 0x1668B88 Offset: 0x1668B88 VA: 0x1668B88
	public static Message GetNewestWorldNews() { }

	// RVA: 0x164D608 Offset: 0x164D608 VA: 0x164D608
	public static Message SetupMessage(MessageTemplate template, Dictionary<string, string> replacements) { }

	// RVA: 0x1650E64 Offset: 0x1650E64 VA: 0x1650E64
	public static void SetUpReplacementDictionary(MatchMessage match, Dictionary<string, string> replacements, MessageTemplate template) { }

	// RVA: 0x164E7E4 Offset: 0x164E7E4 VA: 0x164E7E4
	public static void SetUpReplacementDictionary(PlayerMessage player, Dictionary<string, string> replacements) { }

	// RVA: 0x164F97C Offset: 0x164F97C VA: 0x164F97C
	public static void SetUpReplacementDictionary(ClubMessage club, Dictionary<string, string> replacements) { }

	// RVA: 0x16696F8 Offset: 0x16696F8 VA: 0x16696F8
	public static string ConfigureChallengeStartMessage(string text) { }

	// RVA: 0x164F3B8 Offset: 0x164F3B8 VA: 0x164F3B8
	public static void SetUpConcernsMessage(Message message) { }

	// RVA: 0x166A498 Offset: 0x166A498 VA: 0x166A498
	private static string SetUpConcernsPlaceholders(string text, float value) { }

	// RVA: 0x166A230 Offset: 0x166A230 VA: 0x166A230
	public static string GetSeasonObjectiveMessage(OverallObjective objective) { }

	// RVA: 0x164E38C Offset: 0x164E38C VA: 0x164E38C
	public static Message AddMessage(Message msg) { }

	// RVA: 0x16526CC Offset: 0x16526CC VA: 0x16526CC
	public static MessageTemplate GetTemplate(MessageID ID) { }

	// RVA: 0x166A774 Offset: 0x166A774 VA: 0x166A774
	public static MessageTemplate ReturnTemplate(string messageName) { }

	// RVA: 0x165442C Offset: 0x165442C VA: 0x165442C
	public static int ChoseCupRoundMessageIndex(Cup messageCup) { }

	// RVA: 0x1652C58 Offset: 0x1652C58 VA: 0x1652C58
	public static List<PlayerMessage> CreatePlayerList(List<int> IDs) { }

	// RVA: 0x1656110 Offset: 0x1656110 VA: 0x1656110
	public static List<PlayerMessage> CreatePlayerList(List<Transfer> IDs) { }

	// RVA: 0x1655170 Offset: 0x1655170 VA: 0x1655170
	public static List<MatchMessage> CreateMatchList(List<FirstFixtureDetails> fixtures) { }

	// RVA: 0x166A860 Offset: 0x166A860 VA: 0x166A860
	public static List<MatchMessage> CreateMatchList(List<Fixture> fixtures) { }

	// RVA: 0x166A9A4 Offset: 0x166A9A4 VA: 0x166A9A4
	public static int ChoseBidRejectionReason(eBidStatus reason) { }

	// RVA: 0x166AA0C Offset: 0x166AA0C VA: 0x166AA0C
	public static int ChoseCupRoundMessage(Cup cup) { }

	// RVA: 0x166929C Offset: 0x166929C VA: 0x166929C
	public static void SetupSponsorContent(Dictionary<string, string> replacements, int SpecificSponsorID = -1) { }

	// RVA: 0x166AA3C Offset: 0x166AA3C VA: 0x166AA3C
	public static void DeleteAtIndex(int index) { }

	// RVA: 0x166AAD4 Offset: 0x166AAD4 VA: 0x166AAD4
	public static void DeleteAllMessages() { }

	// RVA: 0x166AB94 Offset: 0x166AB94 VA: 0x166AB94
	public static string GetParamsAsString(object[] Mparams) { }

	// RVA: 0x166ACA8 Offset: 0x166ACA8 VA: 0x166ACA8
	public static void DeleteMessage(int index, bool refreshInboxScreen = False) { }

	// RVA: 0x166ADF8 Offset: 0x166ADF8 VA: 0x166ADF8
	public static void DeleteLoanBidReceivedForPlayer(int playerid, short clubidfrom) { }

	// RVA: 0x166AF30 Offset: 0x166AF30 VA: 0x166AF30
	public static void DeleteTransferBidRecievedForPlayer(int playerId, short clubIdFrom) { }

	// RVA: 0x166B068 Offset: 0x166B068 VA: 0x166B068
	public static void DeleteOffersReceivedForPlayer(int playerID) { }

	// RVA: 0x166B198 Offset: 0x166B198 VA: 0x166B198
	public static void DeleteMessagesForWithdrawnBid(int playerId) { }

	// RVA: 0x166B2DC Offset: 0x166B2DC VA: 0x166B2DC
	public static void DeleteContractMessagesForPlayer(int playerID) { }

	// RVA: 0x166B420 Offset: 0x166B420 VA: 0x166B420
	public static void DeleteOldConcernsMessages() { }

	// RVA: 0x166B5E0 Offset: 0x166B5E0 VA: 0x166B5E0
	public static string SetupMatchResultText(Fixture fix) { }

	// RVA: 0x166BB38 Offset: 0x166BB38 VA: 0x166BB38
	public static int RandomIndex(int maximRange = 100) { }

	// RVA: 0x1654650 Offset: 0x1654650 VA: 0x1654650
	public static bool CheckIfValidCountry(int continentID, int countryID) { }

	// RVA: 0x1668DAC Offset: 0x1668DAC VA: 0x1668DAC
	public static string GetRandomManagerQuote(MessageID templateID) { }

	// RVA: 0x1669478 Offset: 0x1669478 VA: 0x1669478
	public static string RandomNegativePlayerReport(int playerID) { }

	// RVA: 0x16695B8 Offset: 0x16695B8 VA: 0x16695B8
	public static string RandomPositivePlayerReport(int playerID) { }

	// RVA: 0x166BB88 Offset: 0x166BB88 VA: 0x166BB88
	public static void SelectConcernResponse(Message message) { }

	// RVA: 0x1668C20 Offset: 0x1668C20 VA: 0x1668C20
	public static bool IsFullMatch(MessageID ID) { }

	// RVA: 0x1656D5C Offset: 0x1656D5C VA: 0x1656D5C
	public static List<FirstFixtureDetails> GetInjuryFixtures(int playerID) { }

	// RVA: 0x166A370 Offset: 0x166A370 VA: 0x166A370
	public static string FormatDayDate(int day) { }

	// RVA: 0x1669BE0 Offset: 0x1669BE0 VA: 0x1669BE0
	public static string TransferKeyPoints(int playerID) { }

	// RVA: 0x166BC7C Offset: 0x166BC7C VA: 0x166BC7C
	public void .ctor() { }

	// RVA: 0x166BCD4 Offset: 0x166BCD4 VA: 0x166BCD4
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A468 Offset: 0xE3A468 VA: 0xE3A468
[Serializable]

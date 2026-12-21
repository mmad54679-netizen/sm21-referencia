// namespace: (global)
// kind: class
// source: dump.cs lines 419261-420524

public class ES2Writer : IDisposable // TypeDefIndex: 7769
{
	// Fields
	public ES2Settings settings; // 0x10
	[EditorBrowsableAttribute] // RVA: 0xE2BEBC Offset: 0xE2BEBC VA: 0xE2BEBC
	public ES2Stream stream; // 0x18
	[EditorBrowsableAttribute] // RVA: 0xE2BED0 Offset: 0xE2BED0 VA: 0xE2BED0
	public HashSet<string> tagsToDelete; // 0x20
	[EditorBrowsableAttribute] // RVA: 0xE2BEE4 Offset: 0xE2BEE4 VA: 0xE2BEE4
	public BinaryWriter writer; // 0x28
	[EditorBrowsableAttribute] // RVA: 0xE2BEF8 Offset: 0xE2BEF8 VA: 0xE2BEF8
	private long lengthPosition; // 0x30

	// Methods

	// RVA: 0x1EA0C54 Offset: 0x1EA0C54 VA: 0x1EA0C54
	public void WriteRaw(byte[] param) { }

	// RVA: -1 Offset: -1
	public void Write<T>(T param, bool alloc = True) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19317BC Offset: 0x19317BC VA: 0x19317BC
	|-ES2Writer.Write<AchievementsTracker>
	|-ES2Writer.Write<CareerEntryList>
	|-ES2Writer.Write<ChallengeLimitation>
	|-ES2Writer.Write<ClubConfidence>
	|-ES2Writer.Write<ClubMessage>
	|-ES2Writer.Write<ClubObjectivesList>
	|-ES2Writer.Write<ConcernsTriggerClubResults>
	|-ES2Writer.Write<ConcernsTriggerClubStatus>
	|-ES2Writer.Write<ConcernsTriggerColourCode>
	|-ES2Writer.Write<ConcernsTriggerContractWage>
	|-ES2Writer.Write<ConcernsTriggerGameTime>
	|-ES2Writer.Write<ConcernsTriggerPlayerForm>
	|-ES2Writer.Write<ConcernsTriggerSquadStatus>
	|-ES2Writer.Write<ContractInfo>
	|-ES2Writer.Write<Cup>
	|-ES2Writer.Write<FacilityManager>
	|-ES2Writer.Write<FacilityUnlock>
	|-ES2Writer.Write<FirstFixtureDetails>
	|-ES2Writer.Write<Fixture>
	|-ES2Writer.Write<FixtureSetList>
	|-ES2Writer.Write<GameDaysElapsedShort>
	|-ES2Writer.Write<JobApplicationManager>
	|-ES2Writer.Write<LeagueEconomy>
	|-ES2Writer.Write<MainChallenge>
	|-ES2Writer.Write<ManagedClubProfile>
	|-ES2Writer.Write<MatchMessage>
	|-ES2Writer.Write<MessageCup>
	|-ES2Writer.Write<MessageFixture>
	|-ES2Writer.Write<PlayerConcernClubResults>
	|-ES2Writer.Write<PlayerConcernClubStatus>
	|-ES2Writer.Write<PlayerConcernColourCode>
	|-ES2Writer.Write<PlayerConcernContractWage>
	|-ES2Writer.Write<PlayerConcernGameTime>
	|-ES2Writer.Write<PlayerConcernPlayerForm>
	|-ES2Writer.Write<PlayerConcernPlayerFormExtra>
	|-ES2Writer.Write<PlayerConcernSquadStatus>
	|-ES2Writer.Write<PlayerConcernSquadStatusExtra>
	|-ES2Writer.Write<PlayerConcernsManagedClub>
	|-ES2Writer.Write<PlayerConcernsManager>
	|-ES2Writer.Write<PlayerConcernsPromiseManager>
	|-ES2Writer.Write<PlayerConcernsScheduler>
	|-ES2Writer.Write<PlayerHiddenAttributes>
	|-ES2Writer.Write<PlayerMessage>
	|-ES2Writer.Write<PlayerRespawnProfile>
	|-ES2Writer.Write<PlayerTeamCohesion>
	|-ES2Writer.Write<Schedule>
	|-ES2Writer.Write<ScoutSearch>
	|-ES2Writer.Write<Season>
	|-ES2Writer.Write<Sponsor>
	|-ES2Writer.Write<object>
	|-ES2Writer.Write<string>
	|-ES2Writer.Write<TacticAction>
	|-ES2Writer.Write<TacticInfo>
	|-ES2Writer.Write<TasklistManager>
	|-ES2Writer.Write<TrainingManager>
	|-ES2Writer.Write<TrainingReportSummary>
	|-ES2Writer.Write<Transfers>
	|-ES2Writer.Write<Component>
	|-ES2Writer.Write<Mesh>
	|-ES2Writer.Write<Sprite>
	|-ES2Writer.Write<Texture2D>
	|-ES2Writer.Write<UsersChallenge>
	|-ES2Writer.Write<YouthManager>
	|-ES2Writer.Write<cInstructions>
	|-ES2Writer.Write<cTactics>
	|
	|-RVA: 0x192F2AC Offset: 0x192F2AC VA: 0x192F2AC
	|-ES2Writer.Write<AwardType>
	|-ES2Writer.Write<ChallengeLimitations>
	|-ES2Writer.Write<ChallengeOptional>
	|-ES2Writer.Write<ChallengeOptionalModifier>
	|-ES2Writer.Write<ChallengeSubType>
	|-ES2Writer.Write<ChallengeType>
	|-ES2Writer.Write<ClubObjectiveLength>
	|-ES2Writer.Write<ClubObjectiveSubType>
	|-ES2Writer.Write<ClubObjectiveType>
	|-ES2Writer.Write<ConcernReasonType>
	|-ES2Writer.Write<ContinentalCompStatus>
	|-ES2Writer.Write<ContinentalWinnersQualifyStatus>
	|-ES2Writer.Write<CupTypeID>
	|-ES2Writer.Write<MessageButtonType>
	|-ES2Writer.Write<MessageID>
	|-ES2Writer.Write<MessageSubType>
	|-ES2Writer.Write<PlayerPromise.PlayerPromiseStatus>
	|-ES2Writer.Write<ResponseEffectID>
	|-ES2Writer.Write<Sponsor.PaymentType>
	|-ES2Writer.Write<Int32Enum>
	|-ES2Writer.Write<TaskType>
	|-ES2Writer.Write<Training.TrainingSession>
	|-ES2Writer.Write<Trophy.TrophyType>
	|-ES2Writer.Write<eBidStatus>
	|-ES2Writer.Write<ePlayerSquadStatus>
	|-ES2Writer.Write<ePlayerStatus>
	|
	|-RVA: 0x19299A0 Offset: 0x19299A0 VA: 0x19299A0
	|-ES2Writer.Write<bool>
	|
	|-RVA: 0x192AC54 Offset: 0x192AC54 VA: 0x192AC54
	|-ES2Writer.Write<byte>
	|
	|-RVA: 0x192B498 Offset: 0x192B498 VA: 0x192B498
	|-ES2Writer.Write<DateTime>
	|
	|-RVA: 0x192B784 Offset: 0x192B784 VA: 0x192B784
	|-ES2Writer.Write<double>
	|
	|-RVA: 0x192CA48 Offset: 0x192CA48 VA: 0x192CA48
	|-ES2Writer.Write<short>
	|
	|-RVA: 0x192E730 Offset: 0x192E730 VA: 0x192E730
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x192F578 Offset: 0x192F578 VA: 0x192F578
	|-ES2Writer.Write<long>
	|
	|-RVA: 0x1932FA0 Offset: 0x1932FA0 VA: 0x1932FA0
	|-ES2Writer.Write<sbyte>
	|
	|-RVA: 0x1880A20 Offset: 0x1880A20 VA: 0x1880A20
	|-ES2Writer.Write<float>
	|
	|-RVA: 0x1880F2C Offset: 0x1880F2C VA: 0x1880F2C
	|-ES2Writer.Write<ushort>
	|
	|-RVA: 0x1881464 Offset: 0x1881464 VA: 0x1881464
	|-ES2Writer.Write<Bounds>
	|
	|-RVA: 0x18819D0 Offset: 0x18819D0 VA: 0x18819D0
	|-ES2Writer.Write<Color>
	|
	|-RVA: 0x1881F30 Offset: 0x1881F30 VA: 0x1881F30
	|-ES2Writer.Write<GradientColorKey>
	|
	|-RVA: 0x18826D8 Offset: 0x18826D8 VA: 0x18826D8
	|-ES2Writer.Write<Quaternion>
	|
	|-RVA: 0x1882B84 Offset: 0x1882B84 VA: 0x1882B84
	|-ES2Writer.Write<Rect>
	|
	|-RVA: 0x1882EAC Offset: 0x1882EAC VA: 0x1882EAC
	|-ES2Writer.Write<Vector2>
	|
	|-RVA: 0x1883400 Offset: 0x1883400 VA: 0x1883400
	|-ES2Writer.Write<Vector3>
	|
	|-RVA: 0x1883AE4 Offset: 0x1883AE4 VA: 0x1883AE4
	|-ES2Writer.Write<Vector4>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(T[] param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193261C Offset: 0x193261C VA: 0x193261C
	|-ES2Writer.Write<FormationPosData>
	|-ES2Writer.Write<ManagedClub>
	|-ES2Writer.Write<MatchBanHistory>
	|-ES2Writer.Write<StadiumPiece>
	|-ES2Writer.Write<object>
	|-ES2Writer.Write<string>
	|-ES2Writer.Write<Team>
	|-ES2Writer.Write<Transform>
	|
	|-RVA: 0x1929AA8 Offset: 0x1929AA8 VA: 0x1929AA8
	|-ES2Writer.Write<bool>
	|
	|-RVA: 0x192AD58 Offset: 0x192AD58 VA: 0x192AD58
	|-ES2Writer.Write<byte>
	|
	|-RVA: 0x192B88C Offset: 0x192B88C VA: 0x192B88C
	|-ES2Writer.Write<double>
	|
	|-RVA: 0x192CB4C Offset: 0x192CB4C VA: 0x192CB4C
	|-ES2Writer.Write<short>
	|
	|-RVA: 0x192EB8C Offset: 0x192EB8C VA: 0x192EB8C
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x19330A4 Offset: 0x19330A4 VA: 0x19330A4
	|-ES2Writer.Write<sbyte>
	|
	|-RVA: 0x1880B2C Offset: 0x1880B2C VA: 0x1880B2C
	|-ES2Writer.Write<float>
	|
	|-RVA: 0x1881030 Offset: 0x1881030 VA: 0x1881030
	|-ES2Writer.Write<BoneWeight>
	|
	|-RVA: 0x1881590 Offset: 0x1881590 VA: 0x1881590
	|-ES2Writer.Write<Color32>
	|
	|-RVA: 0x1881B00 Offset: 0x1881B00 VA: 0x1881B00
	|-ES2Writer.Write<GradientAlphaKey>
	|
	|-RVA: 0x188205C Offset: 0x188205C VA: 0x188205C
	|-ES2Writer.Write<GradientColorKey>
	|
	|-RVA: 0x188228C Offset: 0x188228C VA: 0x188228C
	|-ES2Writer.Write<Matrix4x4>
	|
	|-RVA: 0x1882FB8 Offset: 0x1882FB8 VA: 0x1882FB8
	|-ES2Writer.Write<Vector2>
	|
	|-RVA: 0x1883698 Offset: 0x1883698 VA: 0x1883698
	|-ES2Writer.Write<Vector3>
	|
	|-RVA: 0x1883C14 Offset: 0x1883C14 VA: 0x1883C14
	|-ES2Writer.Write<Vector4>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(T[,] param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192E834 Offset: 0x192E834 VA: 0x192E834
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x193207C Offset: 0x193207C VA: 0x193207C
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(T[,,] param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931A70 Offset: 0x1931A70 VA: 0x1931A70
	|-ES2Writer.Write<PlayerNationalityProfile>
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928F20 Offset: 0x1928F20 VA: 0x1928F20
	|-ES2Writer.Write<CompStatsInfo, CompetitionStatsContainer>
	|-ES2Writer.Write<CompStatsInfo, object>
	|
	|-RVA: 0x1929CCC Offset: 0x1929CCC VA: 0x1929CCC
	|-ES2Writer.Write<byte, bool>
	|
	|-RVA: 0x192A044 Offset: 0x192A044 VA: 0x192A044
	|-ES2Writer.Write<byte, byte>
	|
	|-RVA: 0x192A3B8 Offset: 0x192A3B8 VA: 0x192A3B8
	|-ES2Writer.Write<byte, object>
	|-ES2Writer.Write<byte, string>
	|
	|-RVA: 0x192C1AC Offset: 0x192C1AC VA: 0x192C1AC
	|-ES2Writer.Write<short, CareerEntry>
	|-ES2Writer.Write<short, Club>
	|-ES2Writer.Write<short, ListInt>
	|-ES2Writer.Write<short, PlayerSquad>
	|-ES2Writer.Write<short, StatContainer>
	|-ES2Writer.Write<short, object>
	|-ES2Writer.Write<short, TrophyList>
	|
	|-RVA: 0x192BAB0 Offset: 0x192BAB0 VA: 0x192BAB0
	|-ES2Writer.Write<short, double>
	|
	|-RVA: 0x192BE38 Offset: 0x192BE38 VA: 0x192BE38
	|-ES2Writer.Write<short, short>
	|
	|-RVA: 0x192DB30 Offset: 0x192DB30 VA: 0x192DB30
	|-ES2Writer.Write<int, ArrayInt>
	|-ES2Writer.Write<int, Association>
	|-ES2Writer.Write<int, AssociationSeasonLogList>
	|-ES2Writer.Write<int, AwardsContainer>
	|-ES2Writer.Write<int, CoachReport>
	|-ES2Writer.Write<int, ContinentalComp>
	|-ES2Writer.Write<int, CountryData>
	|-ES2Writer.Write<int, CupData>
	|-ES2Writer.Write<int, CustomFormation>
	|-ES2Writer.Write<int, LeagueData>
	|-ES2Writer.Write<int, LeagueFinances>
	|-ES2Writer.Write<int, ManagedAttributesList>
	|-ES2Writer.Write<int, ManagedRatingList>
	|-ES2Writer.Write<int, ManagerData>
	|-ES2Writer.Write<int, MatchBanHistoryArray>
	|-ES2Writer.Write<int, PlayerCareerStats>
	|-ES2Writer.Write<int, PlayerData>
	|-ES2Writer.Write<int, PlayerShortlist>
	|-ES2Writer.Write<int, PlayerStatusInfo>
	|-ES2Writer.Write<int, PlayerTrainingAttributeReportList>
	|-ES2Writer.Write<int, Scout>
	|-ES2Writer.Write<int, ScoutedAttributesPlayer>
	|-ES2Writer.Write<int, StadiumData>
	|-ES2Writer.Write<int, Staff>
	|-ES2Writer.Write<int, object>
	|-ES2Writer.Write<int, TrainingPlayer>
	|-ES2Writer.Write<int, YouthPredictedRatings>
	|
	|-RVA: 0x192CD70 Offset: 0x192CD70 VA: 0x192CD70
	|-ES2Writer.Write<int, DateTime>
	|
	|-RVA: 0x192D0F0 Offset: 0x192D0F0 VA: 0x192D0F0
	|-ES2Writer.Write<int, double>
	|
	|-RVA: 0x192D478 Offset: 0x192D478 VA: 0x192D478
	|-ES2Writer.Write<int, short>
	|
	|-RVA: 0x192D7D4 Offset: 0x192D7D4 VA: 0x192D7D4
	|-ES2Writer.Write<int, int>
	|
	|-RVA: 0x192DEB0 Offset: 0x192DEB0 VA: 0x192DEB0
	|-ES2Writer.Write<int, float>
	|
	|-RVA: 0x192F67C Offset: 0x192F67C VA: 0x192F67C
	|-ES2Writer.Write<object, short>
	|-ES2Writer.Write<string, short>
	|
	|-RVA: 0x192F9F8 Offset: 0x192F9F8 VA: 0x192F9F8
	|-ES2Writer.Write<object, object>
	|-ES2Writer.Write<string, CareerEntryList>
	|-ES2Writer.Write<string, SeasonHistory>
	|-ES2Writer.Write<string, SeasonStatsContainer>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(List<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193066C Offset: 0x193066C VA: 0x193066C
	|-ES2Writer.Write<BalanceSheet>
	|-ES2Writer.Write<CareerEntry>
	|-ES2Writer.Write<ChosenLeague>
	|-ES2Writer.Write<ClubObjectivesData>
	|-ES2Writer.Write<ClubRating>
	|-ES2Writer.Write<ConcernsQueueJob>
	|-ES2Writer.Write<ContinentalCompAssocInfo>
	|-ES2Writer.Write<ContinentalRound>
	|-ES2Writer.Write<ContinentalSeasonLogDictionary>
	|-ES2Writer.Write<Cup>
	|-ES2Writer.Write<CupGroup>
	|-ES2Writer.Write<DebugConfidenceData>
	|-ES2Writer.Write<EngineQuick_TmStats>
	|-ES2Writer.Write<FacilityUnlock>
	|-ES2Writer.Write<Fixture>
	|-ES2Writer.Write<FixtureSet>
	|-ES2Writer.Write<FormationPosData>
	|-ES2Writer.Write<LoanBid>
	|-ES2Writer.Write<Manager>
	|-ES2Writer.Write<ManagerTraitLevel>
	|-ES2Writer.Write<MatchMessage>
	|-ES2Writer.Write<Message>
	|-ES2Writer.Write<MessageResponse>
	|-ES2Writer.Write<OptionalChallenge>
	|-ES2Writer.Write<PendingTransfer>
	|-ES2Writer.Write<PlayerMessage>
	|-ES2Writer.Write<PlayerPromise>
	|-ES2Writer.Write<PlayerTrainingAttributeReport>
	|-ES2Writer.Write<PromiseResponseOption>
	|-ES2Writer.Write<PromotionLog>
	|-ES2Writer.Write<ScheduledMessage>
	|-ES2Writer.Write<ScoutSearch>
	|-ES2Writer.Write<ScoutSearchPlayer>
	|-ES2Writer.Write<SeasonLog>
	|-ES2Writer.Write<Sponsor>
	|-ES2Writer.Write<object>
	|-ES2Writer.Write<string>
	|-ES2Writer.Write<TasklistTask>
	|-ES2Writer.Write<TrainingPlayerChanges>
	|-ES2Writer.Write<TransferBid>
	|-ES2Writer.Write<Trophy>
	|-ES2Writer.Write<Turn>
	|-ES2Writer.Write<UsersManagerTraits>
	|
	|-RVA: 0x1928BF8 Offset: 0x1928BF8 VA: 0x1928BF8
	|-ES2Writer.Write<ButtonInfo>
	|
	|-RVA: 0x192EDB0 Offset: 0x192EDB0 VA: 0x192EDB0
	|-ES2Writer.Write<ClubConfidenceConstants.ConfidenceHighlight>
	|-ES2Writer.Write<Int32Enum>
	|-ES2Writer.Write<Training.TrainingSession>
	|
	|-RVA: 0x1929478 Offset: 0x1929478 VA: 0x1929478
	|-ES2Writer.Write<CupTeamsInfo>
	|
	|-RVA: 0x192A738 Offset: 0x192A738 VA: 0x192A738
	|-ES2Writer.Write<byte>
	|
	|-RVA: 0x192AF7C Offset: 0x192AF7C VA: 0x192AF7C
	|-ES2Writer.Write<DateTime>
	|
	|-RVA: 0x192C52C Offset: 0x192C52C VA: 0x192C52C
	|-ES2Writer.Write<short>
	|
	|-RVA: 0x192E214 Offset: 0x192E214 VA: 0x192E214
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x1932A84 Offset: 0x1932A84 VA: 0x1932A84
	|-ES2Writer.Write<sbyte>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(HashSet<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19300D4 Offset: 0x19300D4 VA: 0x19300D4
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(Queue<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1930C04 Offset: 0x1930C04 VA: 0x1930C04
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(Stack<T> param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19311B0 Offset: 0x19311B0 VA: 0x19311B0
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34814 Offset: 0xE34814 VA: 0xE34814
	// RVA: -1 Offset: -1
	public void Write<T>(T param, ES2Type type, bool alloc = True) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192929C Offset: 0x192929C VA: 0x192929C
	|-ES2Writer.Write<CompStatsInfo>
	|
	|-RVA: 0x19297C0 Offset: 0x19297C0 VA: 0x19297C0
	|-ES2Writer.Write<bool>
	|
	|-RVA: 0x192AA78 Offset: 0x192AA78 VA: 0x192AA78
	|-ES2Writer.Write<byte>
	|
	|-RVA: 0x192B2BC Offset: 0x192B2BC VA: 0x192B2BC
	|-ES2Writer.Write<DateTime>
	|
	|-RVA: 0x192B59C Offset: 0x192B59C VA: 0x192B59C
	|-ES2Writer.Write<double>
	|
	|-RVA: 0x192C86C Offset: 0x192C86C VA: 0x192C86C
	|-ES2Writer.Write<short>
	|
	|-RVA: 0x192E554 Offset: 0x192E554 VA: 0x192E554
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x192F0F0 Offset: 0x192F0F0 VA: 0x192F0F0
	|-ES2Writer.Write<Int32Enum>
	|
	|-RVA: 0x192F39C Offset: 0x192F39C VA: 0x192F39C
	|-ES2Writer.Write<long>
	|
	|-RVA: 0x1931664 Offset: 0x1931664 VA: 0x1931664
	|-ES2Writer.Write<object>
	|
	|-RVA: 0x1932DC4 Offset: 0x1932DC4 VA: 0x1932DC4
	|-ES2Writer.Write<sbyte>
	|
	|-RVA: 0x19332C8 Offset: 0x19332C8 VA: 0x19332C8
	|-ES2Writer.Write<float>
	|
	|-RVA: 0x1880D50 Offset: 0x1880D50 VA: 0x1880D50
	|-ES2Writer.Write<ushort>
	|
	|-RVA: 0x1881258 Offset: 0x1881258 VA: 0x1881258
	|-ES2Writer.Write<Bounds>
	|
	|-RVA: 0x18817B4 Offset: 0x18817B4 VA: 0x18817B4
	|-ES2Writer.Write<Color>
	|
	|-RVA: 0x1881D24 Offset: 0x1881D24 VA: 0x1881D24
	|-ES2Writer.Write<GradientColorKey>
	|
	|-RVA: 0x18824BC Offset: 0x18824BC VA: 0x18824BC
	|-ES2Writer.Write<Quaternion>
	|
	|-RVA: 0x1882968 Offset: 0x1882968 VA: 0x1882968
	|-ES2Writer.Write<Rect>
	|
	|-RVA: 0x1882CB4 Offset: 0x1882CB4 VA: 0x1882CB4
	|-ES2Writer.Write<Vector2>
	|
	|-RVA: 0x18831DC Offset: 0x18831DC VA: 0x18831DC
	|-ES2Writer.Write<Vector3>
	|
	|-RVA: 0x18838C8 Offset: 0x18838C8 VA: 0x18838C8
	|-ES2Writer.Write<Vector4>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34828 Offset: 0xE34828 VA: 0xE34828
	// RVA: -1 Offset: -1
	public void Write<T>(T[] param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1929B70 Offset: 0x1929B70 VA: 0x1929B70
	|-ES2Writer.Write<bool>
	|
	|-RVA: 0x192AE20 Offset: 0x192AE20 VA: 0x192AE20
	|-ES2Writer.Write<byte>
	|
	|-RVA: 0x192B954 Offset: 0x192B954 VA: 0x192B954
	|-ES2Writer.Write<double>
	|
	|-RVA: 0x192CC14 Offset: 0x192CC14 VA: 0x192CC14
	|-ES2Writer.Write<short>
	|
	|-RVA: 0x192EC54 Offset: 0x192EC54 VA: 0x192EC54
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x19326E4 Offset: 0x19326E4 VA: 0x19326E4
	|-ES2Writer.Write<object>
	|
	|-RVA: 0x193316C Offset: 0x193316C VA: 0x193316C
	|-ES2Writer.Write<sbyte>
	|
	|-RVA: 0x1880BF4 Offset: 0x1880BF4 VA: 0x1880BF4
	|-ES2Writer.Write<float>
	|
	|-RVA: 0x18810F8 Offset: 0x18810F8 VA: 0x18810F8
	|-ES2Writer.Write<BoneWeight>
	|
	|-RVA: 0x1881658 Offset: 0x1881658 VA: 0x1881658
	|-ES2Writer.Write<Color32>
	|
	|-RVA: 0x1881BC8 Offset: 0x1881BC8 VA: 0x1881BC8
	|-ES2Writer.Write<GradientAlphaKey>
	|
	|-RVA: 0x1882124 Offset: 0x1882124 VA: 0x1882124
	|-ES2Writer.Write<GradientColorKey>
	|
	|-RVA: 0x1882354 Offset: 0x1882354 VA: 0x1882354
	|-ES2Writer.Write<Matrix4x4>
	|
	|-RVA: 0x1883080 Offset: 0x1883080 VA: 0x1883080
	|-ES2Writer.Write<Vector2>
	|
	|-RVA: 0x1883760 Offset: 0x1883760 VA: 0x1883760
	|-ES2Writer.Write<Vector3>
	|
	|-RVA: 0x1883CDC Offset: 0x1883CDC VA: 0x1883CDC
	|-ES2Writer.Write<Vector4>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE3483C Offset: 0xE3483C VA: 0xE3483C
	// RVA: -1 Offset: -1
	public void Write<T>(T[,] param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192E8FC Offset: 0x192E8FC VA: 0x192E8FC
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x1932144 Offset: 0x1932144 VA: 0x1932144
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34850 Offset: 0xE34850 VA: 0xE34850
	// RVA: -1 Offset: -1
	public void Write<T>(T[,,] param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931B38 Offset: 0x1931B38 VA: 0x1931B38
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34864 Offset: 0xE34864 VA: 0xE34864
	// RVA: -1 Offset: -1
	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param, ES2Type keyType, ES2Type valueType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192901C Offset: 0x192901C VA: 0x192901C
	|-ES2Writer.Write<CompStatsInfo, object>
	|
	|-RVA: 0x1929DC8 Offset: 0x1929DC8 VA: 0x1929DC8
	|-ES2Writer.Write<byte, bool>
	|
	|-RVA: 0x192A140 Offset: 0x192A140 VA: 0x192A140
	|-ES2Writer.Write<byte, byte>
	|
	|-RVA: 0x192A4B4 Offset: 0x192A4B4 VA: 0x192A4B4
	|-ES2Writer.Write<byte, object>
	|
	|-RVA: 0x192BBAC Offset: 0x192BBAC VA: 0x192BBAC
	|-ES2Writer.Write<short, double>
	|
	|-RVA: 0x192BF34 Offset: 0x192BF34 VA: 0x192BF34
	|-ES2Writer.Write<short, short>
	|
	|-RVA: 0x192C2A8 Offset: 0x192C2A8 VA: 0x192C2A8
	|-ES2Writer.Write<short, object>
	|
	|-RVA: 0x192CE6C Offset: 0x192CE6C VA: 0x192CE6C
	|-ES2Writer.Write<int, DateTime>
	|
	|-RVA: 0x192D1EC Offset: 0x192D1EC VA: 0x192D1EC
	|-ES2Writer.Write<int, double>
	|
	|-RVA: 0x192D574 Offset: 0x192D574 VA: 0x192D574
	|-ES2Writer.Write<int, short>
	|
	|-RVA: 0x192D8D0 Offset: 0x192D8D0 VA: 0x192D8D0
	|-ES2Writer.Write<int, int>
	|
	|-RVA: 0x192DC2C Offset: 0x192DC2C VA: 0x192DC2C
	|-ES2Writer.Write<int, object>
	|
	|-RVA: 0x192DFAC Offset: 0x192DFAC VA: 0x192DFAC
	|-ES2Writer.Write<int, float>
	|
	|-RVA: 0x192F778 Offset: 0x192F778 VA: 0x192F778
	|-ES2Writer.Write<object, short>
	|
	|-RVA: 0x192FAF4 Offset: 0x192FAF4 VA: 0x192FAF4
	|-ES2Writer.Write<object, object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34878 Offset: 0xE34878 VA: 0xE34878
	// RVA: -1 Offset: -1
	public void Write<T>(List<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1928CD0 Offset: 0x1928CD0 VA: 0x1928CD0
	|-ES2Writer.Write<ButtonInfo>
	|
	|-RVA: 0x1929550 Offset: 0x1929550 VA: 0x1929550
	|-ES2Writer.Write<CupTeamsInfo>
	|
	|-RVA: 0x192A810 Offset: 0x192A810 VA: 0x192A810
	|-ES2Writer.Write<byte>
	|
	|-RVA: 0x192B054 Offset: 0x192B054 VA: 0x192B054
	|-ES2Writer.Write<DateTime>
	|
	|-RVA: 0x192C604 Offset: 0x192C604 VA: 0x192C604
	|-ES2Writer.Write<short>
	|
	|-RVA: 0x192E2EC Offset: 0x192E2EC VA: 0x192E2EC
	|-ES2Writer.Write<int>
	|
	|-RVA: 0x192EE88 Offset: 0x192EE88 VA: 0x192EE88
	|-ES2Writer.Write<Int32Enum>
	|
	|-RVA: 0x1930744 Offset: 0x1930744 VA: 0x1930744
	|-ES2Writer.Write<object>
	|
	|-RVA: 0x1932B5C Offset: 0x1932B5C VA: 0x1932B5C
	|-ES2Writer.Write<sbyte>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE3488C Offset: 0xE3488C VA: 0xE3488C
	// RVA: -1 Offset: -1
	public void Write<T>(HashSet<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19301AC Offset: 0x19301AC VA: 0x19301AC
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE348A0 Offset: 0xE348A0 VA: 0xE348A0
	// RVA: -1 Offset: -1
	public void Write<T>(Queue<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1930CDC Offset: 0x1930CDC VA: 0x1930CDC
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE348B4 Offset: 0xE348B4 VA: 0xE348B4
	// RVA: -1 Offset: -1
	public void Write<T>(Stack<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931288 Offset: 0x1931288 VA: 0x1931288
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE348C8 Offset: 0xE348C8 VA: 0xE348C8
	// RVA: 0x1EA0CBC Offset: 0x1EA0CBC VA: 0x1EA0CBC
	public void WriteSystemArray(Array param, ES2Type type) { }

	[EditorBrowsableAttribute] // RVA: 0xE348DC Offset: 0xE348DC VA: 0xE348DC
	// RVA: 0x1EA111C Offset: 0x1EA111C VA: 0x1EA111C
	public void WriteICollection(ICollection param, ES2Type type) { }

	[EditorBrowsableAttribute] // RVA: 0xE348F0 Offset: 0xE348F0 VA: 0xE348F0
	// RVA: 0x1EA15F0 Offset: 0x1EA15F0 VA: 0x1EA15F0
	public void WriteIDictionary(IDictionary param, ES2Type keyType, ES2Type valueType) { }

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(T param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1884190 Offset: 0x1884190 VA: 0x1884190
	|-ES2Writer.WriteEncrypted<CompStatsInfo>
	|
	|-RVA: 0x18844E4 Offset: 0x18844E4 VA: 0x18844E4
	|-ES2Writer.WriteEncrypted<bool>
	|
	|-RVA: 0x1884EF0 Offset: 0x1884EF0 VA: 0x1884EF0
	|-ES2Writer.WriteEncrypted<byte>
	|
	|-RVA: 0x18853EC Offset: 0x18853EC VA: 0x18853EC
	|-ES2Writer.WriteEncrypted<DateTime>
	|
	|-RVA: 0x1885598 Offset: 0x1885598 VA: 0x1885598
	|-ES2Writer.WriteEncrypted<double>
	|
	|-RVA: 0x1885FA4 Offset: 0x1885FA4 VA: 0x1885FA4
	|-ES2Writer.WriteEncrypted<short>
	|
	|-RVA: 0x1886EC0 Offset: 0x1886EC0 VA: 0x1886EC0
	|-ES2Writer.WriteEncrypted<int>
	|
	|-RVA: 0x1887564 Offset: 0x1887564 VA: 0x1887564
	|-ES2Writer.WriteEncrypted<Int32Enum>
	|
	|-RVA: 0x1887710 Offset: 0x1887710 VA: 0x1887710
	|-ES2Writer.WriteEncrypted<long>
	|
	|-RVA: 0x18882BC Offset: 0x18882BC VA: 0x18882BC
	|-ES2Writer.WriteEncrypted<object>
	|
	|-RVA: 0x1888B08 Offset: 0x1888B08 VA: 0x1888B08
	|-ES2Writer.WriteEncrypted<sbyte>
	|
	|-RVA: 0x1888E5C Offset: 0x1888E5C VA: 0x1888E5C
	|-ES2Writer.WriteEncrypted<float>
	|
	|-RVA: 0x18891B0 Offset: 0x18891B0 VA: 0x18891B0
	|-ES2Writer.WriteEncrypted<ushort>
	|
	|-RVA: 0x1889504 Offset: 0x1889504 VA: 0x1889504
	|-ES2Writer.WriteEncrypted<Bounds>
	|
	|-RVA: 0x1889884 Offset: 0x1889884 VA: 0x1889884
	|-ES2Writer.WriteEncrypted<Color>
	|
	|-RVA: 0x1889BF8 Offset: 0x1889BF8 VA: 0x1889BF8
	|-ES2Writer.WriteEncrypted<GradientColorKey>
	|
	|-RVA: 0x188A120 Offset: 0x188A120 VA: 0x188A120
	|-ES2Writer.WriteEncrypted<Quaternion>
	|
	|-RVA: 0x188A2EC Offset: 0x188A2EC VA: 0x188A2EC
	|-ES2Writer.WriteEncrypted<Rect>
	|
	|-RVA: 0x188A4B8 Offset: 0x188A4B8 VA: 0x188A4B8
	|-ES2Writer.WriteEncrypted<Vector2>
	|
	|-RVA: 0x188A814 Offset: 0x188A814 VA: 0x188A814
	|-ES2Writer.WriteEncrypted<Vector3>
	|
	|-RVA: 0x188AB80 Offset: 0x188AB80 VA: 0x188AB80
	|-ES2Writer.WriteEncrypted<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(T[] param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1884690 Offset: 0x1884690 VA: 0x1884690
	|-ES2Writer.WriteEncrypted<bool>
	|
	|-RVA: 0x188509C Offset: 0x188509C VA: 0x188509C
	|-ES2Writer.WriteEncrypted<byte>
	|
	|-RVA: 0x1885744 Offset: 0x1885744 VA: 0x1885744
	|-ES2Writer.WriteEncrypted<double>
	|
	|-RVA: 0x1886150 Offset: 0x1886150 VA: 0x1886150
	|-ES2Writer.WriteEncrypted<short>
	|
	|-RVA: 0x1887214 Offset: 0x1887214 VA: 0x1887214
	|-ES2Writer.WriteEncrypted<int>
	|
	|-RVA: 0x18887B8 Offset: 0x18887B8 VA: 0x18887B8
	|-ES2Writer.WriteEncrypted<object>
	|
	|-RVA: 0x1888CB4 Offset: 0x1888CB4 VA: 0x1888CB4
	|-ES2Writer.WriteEncrypted<sbyte>
	|
	|-RVA: 0x1889008 Offset: 0x1889008 VA: 0x1889008
	|-ES2Writer.WriteEncrypted<float>
	|
	|-RVA: 0x188935C Offset: 0x188935C VA: 0x188935C
	|-ES2Writer.WriteEncrypted<BoneWeight>
	|
	|-RVA: 0x18896DC Offset: 0x18896DC VA: 0x18896DC
	|-ES2Writer.WriteEncrypted<Color32>
	|
	|-RVA: 0x1889A50 Offset: 0x1889A50 VA: 0x1889A50
	|-ES2Writer.WriteEncrypted<GradientAlphaKey>
	|
	|-RVA: 0x1889DD0 Offset: 0x1889DD0 VA: 0x1889DD0
	|-ES2Writer.WriteEncrypted<GradientColorKey>
	|
	|-RVA: 0x1889F78 Offset: 0x1889F78 VA: 0x1889F78
	|-ES2Writer.WriteEncrypted<Matrix4x4>
	|
	|-RVA: 0x188A66C Offset: 0x188A66C VA: 0x188A66C
	|-ES2Writer.WriteEncrypted<Vector2>
	|
	|-RVA: 0x188A9D8 Offset: 0x188A9D8 VA: 0x188A9D8
	|-ES2Writer.WriteEncrypted<Vector3>
	|
	|-RVA: 0x188AD4C Offset: 0x188AD4C VA: 0x188AD4C
	|-ES2Writer.WriteEncrypted<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(T[,] param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188706C Offset: 0x188706C VA: 0x188706C
	|-ES2Writer.WriteEncrypted<int>
	|
	|-RVA: 0x1888610 Offset: 0x1888610 VA: 0x1888610
	|-ES2Writer.WriteEncrypted<object>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(T[,,] param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1888468 Offset: 0x1888468 VA: 0x1888468
	|-ES2Writer.WriteEncrypted<object>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<TKey, TValue>(Dictionary<TKey, TValue> param, ES2Type keyType, ES2Type valueType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1883FE0 Offset: 0x1883FE0 VA: 0x1883FE0
	|-ES2Writer.WriteEncrypted<CompStatsInfo, object>
	|
	|-RVA: 0x1884838 Offset: 0x1884838 VA: 0x1884838
	|-ES2Writer.WriteEncrypted<byte, bool>
	|
	|-RVA: 0x18849E8 Offset: 0x18849E8 VA: 0x18849E8
	|-ES2Writer.WriteEncrypted<byte, byte>
	|
	|-RVA: 0x1884B98 Offset: 0x1884B98 VA: 0x1884B98
	|-ES2Writer.WriteEncrypted<byte, object>
	|
	|-RVA: 0x18858EC Offset: 0x18858EC VA: 0x18858EC
	|-ES2Writer.WriteEncrypted<short, double>
	|
	|-RVA: 0x1885A9C Offset: 0x1885A9C VA: 0x1885A9C
	|-ES2Writer.WriteEncrypted<short, short>
	|
	|-RVA: 0x1885C4C Offset: 0x1885C4C VA: 0x1885C4C
	|-ES2Writer.WriteEncrypted<short, object>
	|
	|-RVA: 0x18862F8 Offset: 0x18862F8 VA: 0x18862F8
	|-ES2Writer.WriteEncrypted<int, DateTime>
	|
	|-RVA: 0x18864A8 Offset: 0x18864A8 VA: 0x18864A8
	|-ES2Writer.WriteEncrypted<int, double>
	|
	|-RVA: 0x1886658 Offset: 0x1886658 VA: 0x1886658
	|-ES2Writer.WriteEncrypted<int, short>
	|
	|-RVA: 0x1886808 Offset: 0x1886808 VA: 0x1886808
	|-ES2Writer.WriteEncrypted<int, int>
	|
	|-RVA: 0x18869B8 Offset: 0x18869B8 VA: 0x18869B8
	|-ES2Writer.WriteEncrypted<int, object>
	|
	|-RVA: 0x1886B68 Offset: 0x1886B68 VA: 0x1886B68
	|-ES2Writer.WriteEncrypted<int, float>
	|
	|-RVA: 0x18878BC Offset: 0x18878BC VA: 0x18878BC
	|-ES2Writer.WriteEncrypted<object, short>
	|
	|-RVA: 0x1887A6C Offset: 0x1887A6C VA: 0x1887A6C
	|-ES2Writer.WriteEncrypted<object, object>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(List<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1883E38 Offset: 0x1883E38 VA: 0x1883E38
	|-ES2Writer.WriteEncrypted<ButtonInfo>
	|
	|-RVA: 0x188433C Offset: 0x188433C VA: 0x188433C
	|-ES2Writer.WriteEncrypted<CupTeamsInfo>
	|
	|-RVA: 0x1884D48 Offset: 0x1884D48 VA: 0x1884D48
	|-ES2Writer.WriteEncrypted<byte>
	|
	|-RVA: 0x1885244 Offset: 0x1885244 VA: 0x1885244
	|-ES2Writer.WriteEncrypted<DateTime>
	|
	|-RVA: 0x1885DFC Offset: 0x1885DFC VA: 0x1885DFC
	|-ES2Writer.WriteEncrypted<short>
	|
	|-RVA: 0x1886D18 Offset: 0x1886D18 VA: 0x1886D18
	|-ES2Writer.WriteEncrypted<int>
	|
	|-RVA: 0x18873BC Offset: 0x18873BC VA: 0x18873BC
	|-ES2Writer.WriteEncrypted<Int32Enum>
	|
	|-RVA: 0x1887DC4 Offset: 0x1887DC4 VA: 0x1887DC4
	|-ES2Writer.WriteEncrypted<object>
	|
	|-RVA: 0x1888960 Offset: 0x1888960 VA: 0x1888960
	|-ES2Writer.WriteEncrypted<sbyte>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(HashSet<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1887C1C Offset: 0x1887C1C VA: 0x1887C1C
	|-ES2Writer.WriteEncrypted<object>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(Queue<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1887F6C Offset: 0x1887F6C VA: 0x1887F6C
	|-ES2Writer.WriteEncrypted<object>
	*/

	// RVA: -1 Offset: -1
	private void WriteEncrypted<T>(Stack<T> param, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1888114 Offset: 0x1888114 VA: 0x1888114
	|-ES2Writer.WriteEncrypted<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34904 Offset: 0xE34904 VA: 0xE34904
	// RVA: 0x1EA0F9C Offset: 0x1EA0F9C VA: 0x1EA0F9C
	private void WriteEncryptedSystemArray(Array param, ES2Type type) { }

	[EditorBrowsableAttribute] // RVA: 0xE34918 Offset: 0xE34918 VA: 0xE34918
	// RVA: 0x1EA1470 Offset: 0x1EA1470 VA: 0x1EA1470
	private void WriteEncryptedICollection(ICollection param, ES2Type type) { }

	[EditorBrowsableAttribute] // RVA: 0xE3492C Offset: 0xE3492C VA: 0xE3492C
	// RVA: 0x1EA19C4 Offset: 0x1EA19C4 VA: 0x1EA19C4
	private void WriteEncryptedIDictionary(IDictionary param, ES2Type keyType, ES2Type valueType) { }

	[EditorBrowsableAttribute] // RVA: 0xE34940 Offset: 0xE34940 VA: 0xE34940
	// RVA: 0x1EA1D44 Offset: 0x1EA1D44 VA: 0x1EA1D44
	public void WriteHeader(ES2Keys.Key collectionType, ES2Type valueType, ES2Type keyType) { }

	[EditorBrowsableAttribute] // RVA: 0xE34954 Offset: 0xE34954 VA: 0xE34954
	// RVA: 0x1EA1D6C Offset: 0x1EA1D6C VA: 0x1EA1D6C
	public void WriteHeader(string tag, ES2Keys.Key collectionType, ES2Type valueType, ES2Type keyType) { }

	[EditorBrowsableAttribute] // RVA: 0xE34968 Offset: 0xE34968 VA: 0xE34968
	// RVA: 0x1EA1F54 Offset: 0x1EA1F54 VA: 0x1EA1F54
	public void WriteLength() { }

	[EditorBrowsableAttribute] // RVA: 0xE3497C Offset: 0xE3497C VA: 0xE3497C
	// RVA: 0x1EA2018 Offset: 0x1EA2018 VA: 0x1EA2018
	public void WriteTerminator() { }

	[EditorBrowsableAttribute] // RVA: 0xE34990 Offset: 0xE34990 VA: 0xE34990
	// RVA: 0x1EA1B54 Offset: 0x1EA1B54 VA: 0x1EA1B54
	public ES2Writer CreateEncryptedWriter() { }

	[EditorBrowsableAttribute] // RVA: 0xE349A4 Offset: 0xE349A4 VA: 0xE349A4
	// RVA: 0x1EA1BF4 Offset: 0x1EA1BF4 VA: 0x1EA1BF4
	public byte[] GetEncryptedBytes(string password) { }

	// RVA: 0x1EA2344 Offset: 0x1EA2344 VA: 0x1EA2344 Slot: 4
	public void Dispose() { }

	[EditorBrowsableAttribute] // RVA: 0xE349B8 Offset: 0xE349B8 VA: 0xE349B8
	// RVA: 0x1EA2350 Offset: 0x1EA2350 VA: 0x1EA2350
	public bool Rename(string newTag) { }

	// RVA: -1 Offset: -1
	public void Write<T>(T param, string tag, bool alloc = True) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931954 Offset: 0x1931954 VA: 0x1931954
	|-ES2Writer.Write<ES2AutoSaveManager>
	|-ES2Writer.Write<object>
	|
	|-RVA: 0x1882808 Offset: 0x1882808 VA: 0x1882808
	|-ES2Writer.Write<Quaternion>
	|
	|-RVA: 0x1883530 Offset: 0x1883530 VA: 0x1883530
	|-ES2Writer.Write<Vector3>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(T[] param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19327FC Offset: 0x19327FC VA: 0x19327FC
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(T[,] param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1932394 Offset: 0x1932394 VA: 0x1932394
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(T[,,] param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931DF4 Offset: 0x1931DF4 VA: 0x1931DF4
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192FD74 Offset: 0x192FD74 VA: 0x192FD74
	|-ES2Writer.Write<object, object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(List<T> param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1930974 Offset: 0x1930974 VA: 0x1930974
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(HashSet<T> param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19303DC Offset: 0x19303DC VA: 0x19303DC
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(Queue<T> param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1930F20 Offset: 0x1930F20 VA: 0x1930F20
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void Write<T>(Stack<T> param, string tag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19313D4 Offset: 0x19313D4 VA: 0x19313D4
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE349CC Offset: 0xE349CC VA: 0xE349CC
	// RVA: -1 Offset: -1
	public void Write<T>(T param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931880 Offset: 0x1931880 VA: 0x1931880
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE349E0 Offset: 0xE349E0 VA: 0xE349E0
	// RVA: -1 Offset: -1
	public void Write<T>(T[] param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19329B4 Offset: 0x19329B4 VA: 0x19329B4
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE349F4 Offset: 0xE349F4 VA: 0xE349F4
	// RVA: -1 Offset: -1
	public void Write<T>(T[,] param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193254C Offset: 0x193254C VA: 0x193254C
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34A08 Offset: 0xE34A08 VA: 0xE34A08
	// RVA: -1 Offset: -1
	public void Write<T>(T[,,] param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931FAC Offset: 0x1931FAC VA: 0x1931FAC
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34A1C Offset: 0xE34A1C VA: 0xE34A1C
	// RVA: -1 Offset: -1
	public void Write<TKey, TValue>(Dictionary<TKey, TValue> param, string tag, ES2Type keyType, ES2Type valueType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x192FFF4 Offset: 0x192FFF4 VA: 0x192FFF4
	|-ES2Writer.Write<object, object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34A30 Offset: 0xE34A30 VA: 0xE34A30
	// RVA: -1 Offset: -1
	public void Write<T>(List<T> param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1930B34 Offset: 0x1930B34 VA: 0x1930B34
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34A44 Offset: 0xE34A44 VA: 0xE34A44
	// RVA: -1 Offset: -1
	public void Write<T>(HashSet<T> param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193059C Offset: 0x193059C VA: 0x193059C
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34A58 Offset: 0xE34A58 VA: 0xE34A58
	// RVA: -1 Offset: -1
	public void Write<T>(Queue<T> param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x19310E0 Offset: 0x19310E0 VA: 0x19310E0
	|-ES2Writer.Write<object>
	*/

	[EditorBrowsableAttribute] // RVA: 0xE34A6C Offset: 0xE34A6C VA: 0xE34A6C
	// RVA: -1 Offset: -1
	public void Write<T>(Stack<T> param, string tag, ES2Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1931594 Offset: 0x1931594 VA: 0x1931594
	|-ES2Writer.Write<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<T>(T property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188B084 Offset: 0x188B084 VA: 0x188B084
	|-ES2Writer.WriteProperty<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<T>(T[] property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188B1B4 Offset: 0x188B1B4 VA: 0x188B1B4
	|-ES2Writer.WriteProperty<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<T>(T[,] property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188B150 Offset: 0x188B150 VA: 0x188B150
	|-ES2Writer.WriteProperty<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<T>(T[,,] property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188B0EC Offset: 0x188B0EC VA: 0x188B0EC
	|-ES2Writer.WriteProperty<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<T>(List<T> property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188AF58 Offset: 0x188AF58 VA: 0x188AF58
	|-ES2Writer.WriteProperty<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<T>(Queue<T> property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188AFBC Offset: 0x188AFBC VA: 0x188AFBC
	|-ES2Writer.WriteProperty<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<T>(Stack<T> property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188B020 Offset: 0x188B020 VA: 0x188B020
	|-ES2Writer.WriteProperty<object>
	*/

	// RVA: -1 Offset: -1
	public void WriteProperty<TKey, TValue>(Dictionary<TKey, TValue> property) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188AEF4 Offset: 0x188AEF4 VA: 0x188AEF4
	|-ES2Writer.WriteProperty<object, object>
	*/

	// RVA: 0x1EA2498 Offset: 0x1EA2498 VA: 0x1EA2498
	public int WritePropertyPrefix() { }

	// RVA: 0x1EA24F0 Offset: 0x1EA24F0 VA: 0x1EA24F0
	public void WritePropertyLength(int startPosition) { }

	// RVA: 0x1EA2574 Offset: 0x1EA2574 VA: 0x1EA2574
	public void Save() { }

	// RVA: 0x1EA257C Offset: 0x1EA257C VA: 0x1EA257C
	public void Save(bool checkForOverwrite) { }

	[EditorBrowsableAttribute] // RVA: 0xE34A80 Offset: 0xE34A80 VA: 0xE34A80
	// RVA: 0x1EA26F0 Offset: 0x1EA26F0 VA: 0x1EA26F0
	public void Save(byte[] bytes) { }

	[EditorBrowsableAttribute] // RVA: 0xE34A94 Offset: 0xE34A94 VA: 0xE34A94
	// RVA: 0x1EA284C Offset: 0x1EA284C VA: 0x1EA284C
	public bool Rename(string oldTag, string newTag) { }

	// RVA: 0x1EA2978 Offset: 0x1EA2978 VA: 0x1EA2978
	public void Delete(string tag) { }

	[EditorBrowsableAttribute] // RVA: 0xE34AA8 Offset: 0xE34AA8 VA: 0xE34AA8
	// RVA: 0x1EA25D0 Offset: 0x1EA25D0 VA: 0x1EA25D0
	public bool Delete() { }

	// RVA: 0x1EA2724 Offset: 0x1EA2724 VA: 0x1EA2724
	private bool Delete(byte[] bytes) { }

	// RVA: 0x1EA29E0 Offset: 0x1EA29E0 VA: 0x1EA29E0
	public static ES2Writer Create(string identifier) { }

	// RVA: 0x1EA2AA4 Offset: 0x1EA2AA4 VA: 0x1EA2AA4
	public static ES2Writer Create(string identifier, ES2Settings settings) { }

	// RVA: 0x1EA2A44 Offset: 0x1EA2A44 VA: 0x1EA2A44
	public static ES2Writer Create(ES2Settings settings) { }

	// RVA: 0x1EA203C Offset: 0x1EA203C VA: 0x1EA203C
	public void .ctor(ES2Settings settings) { }
}

// Namespace: 

// namespace: (global)
// kind: class
// source: dump.cs lines 472799-473697

public class Club // TypeDefIndex: 9213
{
	// Fields
	public const int TopClubAverageRating = 93;
	public const byte MIN_NUM_GOALKEEPERS = 2;
	public const byte MIN_NUM_DEFENDERS = 5;
	public const byte MIN_NUM_MIDFIELDERS = 5;
	public const byte MIN_NUM_FORWARDS = 4;
	[CompilerGeneratedAttribute] // RVA: 0xE3F860 Offset: 0xE3F860 VA: 0xE3F860
	private short <ClubDataID>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE3F870 Offset: 0xE3F870 VA: 0xE3F870
	private string <Name>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE3F880 Offset: 0xE3F880 VA: 0xE3F880
	private short <CountryDataID>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE3F890 Offset: 0xE3F890 VA: 0xE3F890
	private short <AssociationID>k__BackingField; // 0x22
	[CompilerGeneratedAttribute] // RVA: 0xE3F8A0 Offset: 0xE3F8A0 VA: 0xE3F8A0
	private short <LeagueID>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE3F8B0 Offset: 0xE3F8B0 VA: 0xE3F8B0
	private short <StadiumDataID>k__BackingField; // 0x26
	[CompilerGeneratedAttribute] // RVA: 0xE3F8C0 Offset: 0xE3F8C0 VA: 0xE3F8C0
	private RGYBCode <RGYBCode>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE3F8D0 Offset: 0xE3F8D0 VA: 0xE3F8D0
	private int <ManagerID>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE3F8E0 Offset: 0xE3F8E0 VA: 0xE3F8E0
	private short <YearFounded>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE3F8F0 Offset: 0xE3F8F0 VA: 0xE3F8F0
	private string <HomeColour1>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE3F900 Offset: 0xE3F900 VA: 0xE3F900
	private string <HomeColour2>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE3F910 Offset: 0xE3F910 VA: 0xE3F910
	private string <AwayColour1>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE3F920 Offset: 0xE3F920 VA: 0xE3F920
	private string <AwayColour2>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE3F930 Offset: 0xE3F930 VA: 0xE3F930
	private string <LogoFilename>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE3F940 Offset: 0xE3F940 VA: 0xE3F940
	private short <KitID>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE3F950 Offset: 0xE3F950 VA: 0xE3F950
	private short <AwayKitID>k__BackingField; // 0x62
	[CompilerGeneratedAttribute] // RVA: 0xE3F960 Offset: 0xE3F960 VA: 0xE3F960
	private string <KitDesignFilename>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE3F970 Offset: 0xE3F970 VA: 0xE3F970
	private string <KitDesignAwayFilename>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE3F980 Offset: 0xE3F980 VA: 0xE3F980
	private string <HomeShortsColour1>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE3F990 Offset: 0xE3F990 VA: 0xE3F990
	private string <HomeShortsColour2>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE3F9A0 Offset: 0xE3F9A0 VA: 0xE3F9A0
	private string <AwayShortsColour1>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE3F9B0 Offset: 0xE3F9B0 VA: 0xE3F9B0
	private string <AwayShortsColour2>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE3F9C0 Offset: 0xE3F9C0 VA: 0xE3F9C0
	private byte <ShortsID>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE3F9D0 Offset: 0xE3F9D0 VA: 0xE3F9D0
	private byte <AwayShortsID>k__BackingField; // 0x99
	[CompilerGeneratedAttribute] // RVA: 0xE3F9E0 Offset: 0xE3F9E0 VA: 0xE3F9E0
	private byte <Reputation>k__BackingField; // 0x9A
	[CompilerGeneratedAttribute] // RVA: 0xE3F9F0 Offset: 0xE3F9F0 VA: 0xE3F9F0
	private int <OrigFanbase>k__BackingField; // 0x9C
	[CompilerGeneratedAttribute] // RVA: 0xE3FA00 Offset: 0xE3FA00 VA: 0xE3FA00
	private int <CurrentFanbase>k__BackingField; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE3FA10 Offset: 0xE3FA10 VA: 0xE3FA10
	private string <ShortName>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE3FA20 Offset: 0xE3FA20 VA: 0xE3FA20
	private string <MediumName>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE3FA30 Offset: 0xE3FA30 VA: 0xE3FA30
	private List<short> <Rivals>k__BackingField; // 0xB8
	[CompilerGeneratedAttribute] // RVA: 0xE3FA40 Offset: 0xE3FA40 VA: 0xE3FA40
	private List<short> <BitterRivals>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE3FA50 Offset: 0xE3FA50 VA: 0xE3FA50
	private bool <RichOwners>k__BackingField; // 0xC8
	[CompilerGeneratedAttribute] // RVA: 0xE3FA60 Offset: 0xE3FA60 VA: 0xE3FA60
	private byte <TeamFormation>k__BackingField; // 0xC9
	[CompilerGeneratedAttribute] // RVA: 0xE3FA70 Offset: 0xE3FA70 VA: 0xE3FA70
	private byte <TacklingStyle>k__BackingField; // 0xCA
	[CompilerGeneratedAttribute] // RVA: 0xE3FA80 Offset: 0xE3FA80 VA: 0xE3FA80
	private byte <Mentality>k__BackingField; // 0xCB
	[CompilerGeneratedAttribute] // RVA: 0xE3FA90 Offset: 0xE3FA90 VA: 0xE3FA90
	private byte <PassingStyleID>k__BackingField; // 0xCC
	[CompilerGeneratedAttribute] // RVA: 0xE3FAA0 Offset: 0xE3FAA0 VA: 0xE3FAA0
	private byte <AttackingStyle>k__BackingField; // 0xCD
	[CompilerGeneratedAttribute] // RVA: 0xE3FAB0 Offset: 0xE3FAB0 VA: 0xE3FAB0
	private byte <TempoID>k__BackingField; // 0xCE
	[CompilerGeneratedAttribute] // RVA: 0xE3FAC0 Offset: 0xE3FAC0 VA: 0xE3FAC0
	private byte <PressingID>k__BackingField; // 0xCF
	[CompilerGeneratedAttribute] // RVA: 0xE3FAD0 Offset: 0xE3FAD0 VA: 0xE3FAD0
	private short <Captain>k__BackingField; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE3FAE0 Offset: 0xE3FAE0 VA: 0xE3FAE0
	private short <ViceCaptain>k__BackingField; // 0xD2
	[CompilerGeneratedAttribute] // RVA: 0xE3FAF0 Offset: 0xE3FAF0 VA: 0xE3FAF0
	private byte <CoEfficient>k__BackingField; // 0xD4
	[CompilerGeneratedAttribute] // RVA: 0xE3FB00 Offset: 0xE3FB00 VA: 0xE3FB00
	private byte <winTally>k__BackingField; // 0xD5
	[CompilerGeneratedAttribute] // RVA: 0xE3FB10 Offset: 0xE3FB10 VA: 0xE3FB10
	private byte <unbeatenTally>k__BackingField; // 0xD6
	[CompilerGeneratedAttribute] // RVA: 0xE3FB20 Offset: 0xE3FB20 VA: 0xE3FB20
	private byte <cleanSheetsTally>k__BackingField; // 0xD7
	[CompilerGeneratedAttribute] // RVA: 0xE3FB30 Offset: 0xE3FB30 VA: 0xE3FB30
	private List<byte> <AvailableSquadNo>k__BackingField; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE3FB40 Offset: 0xE3FB40 VA: 0xE3FB40
	private byte <OrigAverageRating>k__BackingField; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xE3FB50 Offset: 0xE3FB50 VA: 0xE3FB50
	private List<short> <TopPlayers>k__BackingField; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xE3FB60 Offset: 0xE3FB60 VA: 0xE3FB60
	private DateTime <LastTransferOutDate>k__BackingField; // 0xF0
	[CompilerGeneratedAttribute] // RVA: 0xE3FB70 Offset: 0xE3FB70 VA: 0xE3FB70
	private DateTime <LastTransferInDate>k__BackingField; // 0xF8
	[CompilerGeneratedAttribute] // RVA: 0xE3FB80 Offset: 0xE3FB80 VA: 0xE3FB80
	private byte <transferTier>k__BackingField; // 0x100
	[CompilerGeneratedAttribute] // RVA: 0xE3FB90 Offset: 0xE3FB90 VA: 0xE3FB90
	private List<int> <transferlist>k__BackingField; // 0x108
	[CompilerGeneratedAttribute] // RVA: 0xE3FBA0 Offset: 0xE3FBA0 VA: 0xE3FBA0
	private readonly TransferProfile <profile>k__BackingField; // 0x110
	[CompilerGeneratedAttribute] // RVA: 0xE3FBB0 Offset: 0xE3FBB0 VA: 0xE3FBB0
	private TransferTransactionsManager <transferTransactionsManager>k__BackingField; // 0x118

	// Properties
	public short ClubDataID { get; set; }
	public string Name { get; set; }
	public short CountryDataID { get; set; }
	public short AssociationID { get; set; }
	public short LeagueID { get; set; }
	public short StadiumDataID { get; set; }
	public RGYBCode RGYBCode { get; set; }
	public int ManagerID { get; set; }
	public short YearFounded { get; set; }
	public string HomeColour1 { get; set; }
	public string HomeColour2 { get; set; }
	public string AwayColour1 { get; set; }
	public string AwayColour2 { get; set; }
	public string LogoFilename { get; set; }
	public short KitID { get; set; }
	public short AwayKitID { get; set; }
	public string KitDesignFilename { get; set; }
	public string KitDesignAwayFilename { get; set; }
	public string HomeShortsColour1 { get; set; }
	public string HomeShortsColour2 { get; set; }
	public string AwayShortsColour1 { get; set; }
	public string AwayShortsColour2 { get; set; }
	public byte ShortsID { get; set; }
	public byte AwayShortsID { get; set; }
	public byte Reputation { get; set; }
	public int OrigFanbase { get; set; }
	public int CurrentFanbase { get; set; }
	public string ShortName { get; set; }
	public string MediumName { get; set; }
	public List<short> Rivals { get; set; }
	public List<short> BitterRivals { get; set; }
	public bool RichOwners { get; set; }
	public byte TeamFormation { get; set; }
	public byte TacklingStyle { get; set; }
	public byte Mentality { get; set; }
	public byte PassingStyleID { get; set; }
	public byte AttackingStyle { get; set; }
	public byte TempoID { get; set; }
	public byte PressingID { get; set; }
	public short Captain { get; set; }
	public short ViceCaptain { get; set; }
	public byte CoEfficient { get; set; }
	public byte winTally { get; set; }
	public byte unbeatenTally { get; set; }
	public byte cleanSheetsTally { get; set; }
	public List<byte> AvailableSquadNo { get; set; }
	public byte OrigAverageRating { get; set; }
	public List<short> TopPlayers { get; set; }
	public DateTime LastTransferOutDate { get; set; }
	public DateTime LastTransferInDate { get; set; }
	public byte transferTier { get; set; }
	public List<int> transferlist { get; set; }
	public TransferProfile profile { get; }
	public TransferTransactionsManager transferTransactionsManager { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4FB60 Offset: 0xE4FB60 VA: 0xE4FB60
	// RVA: 0x147AC74 Offset: 0x147AC74 VA: 0x147AC74
	public short get_ClubDataID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FB70 Offset: 0xE4FB70 VA: 0xE4FB70
	// RVA: 0x147AC7C Offset: 0x147AC7C VA: 0x147AC7C
	public void set_ClubDataID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FB80 Offset: 0xE4FB80 VA: 0xE4FB80
	// RVA: 0x147AC84 Offset: 0x147AC84 VA: 0x147AC84
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FB90 Offset: 0xE4FB90 VA: 0xE4FB90
	// RVA: 0x147AC8C Offset: 0x147AC8C VA: 0x147AC8C
	public void set_Name(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FBA0 Offset: 0xE4FBA0 VA: 0xE4FBA0
	// RVA: 0x147AC94 Offset: 0x147AC94 VA: 0x147AC94
	public short get_CountryDataID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FBB0 Offset: 0xE4FBB0 VA: 0xE4FBB0
	// RVA: 0x147AC9C Offset: 0x147AC9C VA: 0x147AC9C
	public void set_CountryDataID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FBC0 Offset: 0xE4FBC0 VA: 0xE4FBC0
	// RVA: 0x147ACA4 Offset: 0x147ACA4 VA: 0x147ACA4
	public short get_AssociationID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FBD0 Offset: 0xE4FBD0 VA: 0xE4FBD0
	// RVA: 0x147ACAC Offset: 0x147ACAC VA: 0x147ACAC
	public void set_AssociationID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FBE0 Offset: 0xE4FBE0 VA: 0xE4FBE0
	// RVA: 0x147ACB4 Offset: 0x147ACB4 VA: 0x147ACB4
	public short get_LeagueID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FBF0 Offset: 0xE4FBF0 VA: 0xE4FBF0
	// RVA: 0x147ACBC Offset: 0x147ACBC VA: 0x147ACBC
	public void set_LeagueID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC00 Offset: 0xE4FC00 VA: 0xE4FC00
	// RVA: 0x147ACC4 Offset: 0x147ACC4 VA: 0x147ACC4
	public short get_StadiumDataID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC10 Offset: 0xE4FC10 VA: 0xE4FC10
	// RVA: 0x147ACCC Offset: 0x147ACCC VA: 0x147ACCC
	public void set_StadiumDataID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC20 Offset: 0xE4FC20 VA: 0xE4FC20
	// RVA: 0x147ACD4 Offset: 0x147ACD4 VA: 0x147ACD4
	public RGYBCode get_RGYBCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC30 Offset: 0xE4FC30 VA: 0xE4FC30
	// RVA: 0x147ACDC Offset: 0x147ACDC VA: 0x147ACDC
	public void set_RGYBCode(RGYBCode value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC40 Offset: 0xE4FC40 VA: 0xE4FC40
	// RVA: 0x147ACE4 Offset: 0x147ACE4 VA: 0x147ACE4
	public int get_ManagerID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC50 Offset: 0xE4FC50 VA: 0xE4FC50
	// RVA: 0x147ACEC Offset: 0x147ACEC VA: 0x147ACEC
	public void set_ManagerID(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC60 Offset: 0xE4FC60 VA: 0xE4FC60
	// RVA: 0x147ACF4 Offset: 0x147ACF4 VA: 0x147ACF4
	public short get_YearFounded() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC70 Offset: 0xE4FC70 VA: 0xE4FC70
	// RVA: 0x147ACFC Offset: 0x147ACFC VA: 0x147ACFC
	public void set_YearFounded(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC80 Offset: 0xE4FC80 VA: 0xE4FC80
	// RVA: 0x147AD04 Offset: 0x147AD04 VA: 0x147AD04
	public string get_HomeColour1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FC90 Offset: 0xE4FC90 VA: 0xE4FC90
	// RVA: 0x147AD0C Offset: 0x147AD0C VA: 0x147AD0C
	public void set_HomeColour1(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FCA0 Offset: 0xE4FCA0 VA: 0xE4FCA0
	// RVA: 0x147AD14 Offset: 0x147AD14 VA: 0x147AD14
	public string get_HomeColour2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FCB0 Offset: 0xE4FCB0 VA: 0xE4FCB0
	// RVA: 0x147AD1C Offset: 0x147AD1C VA: 0x147AD1C
	public void set_HomeColour2(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FCC0 Offset: 0xE4FCC0 VA: 0xE4FCC0
	// RVA: 0x147AD24 Offset: 0x147AD24 VA: 0x147AD24
	public string get_AwayColour1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FCD0 Offset: 0xE4FCD0 VA: 0xE4FCD0
	// RVA: 0x147AD2C Offset: 0x147AD2C VA: 0x147AD2C
	public void set_AwayColour1(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FCE0 Offset: 0xE4FCE0 VA: 0xE4FCE0
	// RVA: 0x147AD34 Offset: 0x147AD34 VA: 0x147AD34
	public string get_AwayColour2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FCF0 Offset: 0xE4FCF0 VA: 0xE4FCF0
	// RVA: 0x147AD3C Offset: 0x147AD3C VA: 0x147AD3C
	public void set_AwayColour2(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD00 Offset: 0xE4FD00 VA: 0xE4FD00
	// RVA: 0x147AD44 Offset: 0x147AD44 VA: 0x147AD44
	public string get_LogoFilename() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD10 Offset: 0xE4FD10 VA: 0xE4FD10
	// RVA: 0x147AD4C Offset: 0x147AD4C VA: 0x147AD4C
	public void set_LogoFilename(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD20 Offset: 0xE4FD20 VA: 0xE4FD20
	// RVA: 0x147AD54 Offset: 0x147AD54 VA: 0x147AD54
	public short get_KitID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD30 Offset: 0xE4FD30 VA: 0xE4FD30
	// RVA: 0x147AD5C Offset: 0x147AD5C VA: 0x147AD5C
	public void set_KitID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD40 Offset: 0xE4FD40 VA: 0xE4FD40
	// RVA: 0x147AD64 Offset: 0x147AD64 VA: 0x147AD64
	public short get_AwayKitID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD50 Offset: 0xE4FD50 VA: 0xE4FD50
	// RVA: 0x147AD6C Offset: 0x147AD6C VA: 0x147AD6C
	public void set_AwayKitID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD60 Offset: 0xE4FD60 VA: 0xE4FD60
	// RVA: 0x147AD74 Offset: 0x147AD74 VA: 0x147AD74
	public string get_KitDesignFilename() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD70 Offset: 0xE4FD70 VA: 0xE4FD70
	// RVA: 0x147AD7C Offset: 0x147AD7C VA: 0x147AD7C
	public void set_KitDesignFilename(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD80 Offset: 0xE4FD80 VA: 0xE4FD80
	// RVA: 0x147AD84 Offset: 0x147AD84 VA: 0x147AD84
	public string get_KitDesignAwayFilename() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FD90 Offset: 0xE4FD90 VA: 0xE4FD90
	// RVA: 0x147AD8C Offset: 0x147AD8C VA: 0x147AD8C
	public void set_KitDesignAwayFilename(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FDA0 Offset: 0xE4FDA0 VA: 0xE4FDA0
	// RVA: 0x147AD94 Offset: 0x147AD94 VA: 0x147AD94
	public string get_HomeShortsColour1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FDB0 Offset: 0xE4FDB0 VA: 0xE4FDB0
	// RVA: 0x147AD9C Offset: 0x147AD9C VA: 0x147AD9C
	public void set_HomeShortsColour1(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FDC0 Offset: 0xE4FDC0 VA: 0xE4FDC0
	// RVA: 0x147ADA4 Offset: 0x147ADA4 VA: 0x147ADA4
	public string get_HomeShortsColour2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FDD0 Offset: 0xE4FDD0 VA: 0xE4FDD0
	// RVA: 0x147ADAC Offset: 0x147ADAC VA: 0x147ADAC
	public void set_HomeShortsColour2(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FDE0 Offset: 0xE4FDE0 VA: 0xE4FDE0
	// RVA: 0x147ADB4 Offset: 0x147ADB4 VA: 0x147ADB4
	public string get_AwayShortsColour1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FDF0 Offset: 0xE4FDF0 VA: 0xE4FDF0
	// RVA: 0x147ADBC Offset: 0x147ADBC VA: 0x147ADBC
	public void set_AwayShortsColour1(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE00 Offset: 0xE4FE00 VA: 0xE4FE00
	// RVA: 0x147ADC4 Offset: 0x147ADC4 VA: 0x147ADC4
	public string get_AwayShortsColour2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE10 Offset: 0xE4FE10 VA: 0xE4FE10
	// RVA: 0x147ADCC Offset: 0x147ADCC VA: 0x147ADCC
	public void set_AwayShortsColour2(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE20 Offset: 0xE4FE20 VA: 0xE4FE20
	// RVA: 0x147ADD4 Offset: 0x147ADD4 VA: 0x147ADD4
	public byte get_ShortsID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE30 Offset: 0xE4FE30 VA: 0xE4FE30
	// RVA: 0x147ADDC Offset: 0x147ADDC VA: 0x147ADDC
	public void set_ShortsID(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE40 Offset: 0xE4FE40 VA: 0xE4FE40
	// RVA: 0x147ADE4 Offset: 0x147ADE4 VA: 0x147ADE4
	public byte get_AwayShortsID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE50 Offset: 0xE4FE50 VA: 0xE4FE50
	// RVA: 0x147ADEC Offset: 0x147ADEC VA: 0x147ADEC
	public void set_AwayShortsID(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE60 Offset: 0xE4FE60 VA: 0xE4FE60
	// RVA: 0x147ADF4 Offset: 0x147ADF4 VA: 0x147ADF4
	public byte get_Reputation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE70 Offset: 0xE4FE70 VA: 0xE4FE70
	// RVA: 0x147ADFC Offset: 0x147ADFC VA: 0x147ADFC
	public void set_Reputation(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE80 Offset: 0xE4FE80 VA: 0xE4FE80
	// RVA: 0x147AE04 Offset: 0x147AE04 VA: 0x147AE04
	public int get_OrigFanbase() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FE90 Offset: 0xE4FE90 VA: 0xE4FE90
	// RVA: 0x147AE0C Offset: 0x147AE0C VA: 0x147AE0C
	public void set_OrigFanbase(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FEA0 Offset: 0xE4FEA0 VA: 0xE4FEA0
	// RVA: 0x147AE14 Offset: 0x147AE14 VA: 0x147AE14
	public int get_CurrentFanbase() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FEB0 Offset: 0xE4FEB0 VA: 0xE4FEB0
	// RVA: 0x147AE1C Offset: 0x147AE1C VA: 0x147AE1C
	public void set_CurrentFanbase(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FEC0 Offset: 0xE4FEC0 VA: 0xE4FEC0
	// RVA: 0x147AE24 Offset: 0x147AE24 VA: 0x147AE24
	public string get_ShortName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FED0 Offset: 0xE4FED0 VA: 0xE4FED0
	// RVA: 0x147AE2C Offset: 0x147AE2C VA: 0x147AE2C
	public void set_ShortName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FEE0 Offset: 0xE4FEE0 VA: 0xE4FEE0
	// RVA: 0x147AE34 Offset: 0x147AE34 VA: 0x147AE34
	public string get_MediumName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FEF0 Offset: 0xE4FEF0 VA: 0xE4FEF0
	// RVA: 0x147AE3C Offset: 0x147AE3C VA: 0x147AE3C
	public void set_MediumName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF00 Offset: 0xE4FF00 VA: 0xE4FF00
	// RVA: 0x147AE44 Offset: 0x147AE44 VA: 0x147AE44
	public List<short> get_Rivals() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF10 Offset: 0xE4FF10 VA: 0xE4FF10
	// RVA: 0x147AE4C Offset: 0x147AE4C VA: 0x147AE4C
	public void set_Rivals(List<short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF20 Offset: 0xE4FF20 VA: 0xE4FF20
	// RVA: 0x147AE54 Offset: 0x147AE54 VA: 0x147AE54
	public List<short> get_BitterRivals() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF30 Offset: 0xE4FF30 VA: 0xE4FF30
	// RVA: 0x147AE5C Offset: 0x147AE5C VA: 0x147AE5C
	public void set_BitterRivals(List<short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF40 Offset: 0xE4FF40 VA: 0xE4FF40
	// RVA: 0x147AE64 Offset: 0x147AE64 VA: 0x147AE64
	public bool get_RichOwners() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF50 Offset: 0xE4FF50 VA: 0xE4FF50
	// RVA: 0x147AE6C Offset: 0x147AE6C VA: 0x147AE6C
	public void set_RichOwners(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF60 Offset: 0xE4FF60 VA: 0xE4FF60
	// RVA: 0x147AE78 Offset: 0x147AE78 VA: 0x147AE78
	public byte get_TeamFormation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF70 Offset: 0xE4FF70 VA: 0xE4FF70
	// RVA: 0x147AE80 Offset: 0x147AE80 VA: 0x147AE80
	public void set_TeamFormation(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF80 Offset: 0xE4FF80 VA: 0xE4FF80
	// RVA: 0x147AE88 Offset: 0x147AE88 VA: 0x147AE88
	public byte get_TacklingStyle() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FF90 Offset: 0xE4FF90 VA: 0xE4FF90
	// RVA: 0x147AE90 Offset: 0x147AE90 VA: 0x147AE90
	public void set_TacklingStyle(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FFA0 Offset: 0xE4FFA0 VA: 0xE4FFA0
	// RVA: 0x147AE98 Offset: 0x147AE98 VA: 0x147AE98
	public byte get_Mentality() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FFB0 Offset: 0xE4FFB0 VA: 0xE4FFB0
	// RVA: 0x147AEA0 Offset: 0x147AEA0 VA: 0x147AEA0
	public void set_Mentality(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FFC0 Offset: 0xE4FFC0 VA: 0xE4FFC0
	// RVA: 0x147AEA8 Offset: 0x147AEA8 VA: 0x147AEA8
	public byte get_PassingStyleID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FFD0 Offset: 0xE4FFD0 VA: 0xE4FFD0
	// RVA: 0x147AEB0 Offset: 0x147AEB0 VA: 0x147AEB0
	public void set_PassingStyleID(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FFE0 Offset: 0xE4FFE0 VA: 0xE4FFE0
	// RVA: 0x147AEB8 Offset: 0x147AEB8 VA: 0x147AEB8
	public byte get_AttackingStyle() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4FFF0 Offset: 0xE4FFF0 VA: 0xE4FFF0
	// RVA: 0x147AEC0 Offset: 0x147AEC0 VA: 0x147AEC0
	public void set_AttackingStyle(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50000 Offset: 0xE50000 VA: 0xE50000
	// RVA: 0x147AEC8 Offset: 0x147AEC8 VA: 0x147AEC8
	public byte get_TempoID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50010 Offset: 0xE50010 VA: 0xE50010
	// RVA: 0x147AED0 Offset: 0x147AED0 VA: 0x147AED0
	public void set_TempoID(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50020 Offset: 0xE50020 VA: 0xE50020
	// RVA: 0x147AED8 Offset: 0x147AED8 VA: 0x147AED8
	public byte get_PressingID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50030 Offset: 0xE50030 VA: 0xE50030
	// RVA: 0x147AEE0 Offset: 0x147AEE0 VA: 0x147AEE0
	public void set_PressingID(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50040 Offset: 0xE50040 VA: 0xE50040
	// RVA: 0x147AEE8 Offset: 0x147AEE8 VA: 0x147AEE8
	public short get_Captain() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50050 Offset: 0xE50050 VA: 0xE50050
	// RVA: 0x147AEF0 Offset: 0x147AEF0 VA: 0x147AEF0
	public void set_Captain(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50060 Offset: 0xE50060 VA: 0xE50060
	// RVA: 0x147AEF8 Offset: 0x147AEF8 VA: 0x147AEF8
	public short get_ViceCaptain() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50070 Offset: 0xE50070 VA: 0xE50070
	// RVA: 0x147AF00 Offset: 0x147AF00 VA: 0x147AF00
	public void set_ViceCaptain(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50080 Offset: 0xE50080 VA: 0xE50080
	// RVA: 0x147AF08 Offset: 0x147AF08 VA: 0x147AF08
	public byte get_CoEfficient() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50090 Offset: 0xE50090 VA: 0xE50090
	// RVA: 0x147AF10 Offset: 0x147AF10 VA: 0x147AF10
	public void set_CoEfficient(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE500A0 Offset: 0xE500A0 VA: 0xE500A0
	// RVA: 0x147AF18 Offset: 0x147AF18 VA: 0x147AF18
	public byte get_winTally() { }

	[CompilerGeneratedAttribute] // RVA: 0xE500B0 Offset: 0xE500B0 VA: 0xE500B0
	// RVA: 0x147AF20 Offset: 0x147AF20 VA: 0x147AF20
	public void set_winTally(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE500C0 Offset: 0xE500C0 VA: 0xE500C0
	// RVA: 0x147AF28 Offset: 0x147AF28 VA: 0x147AF28
	public byte get_unbeatenTally() { }

	[CompilerGeneratedAttribute] // RVA: 0xE500D0 Offset: 0xE500D0 VA: 0xE500D0
	// RVA: 0x147AF30 Offset: 0x147AF30 VA: 0x147AF30
	public void set_unbeatenTally(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE500E0 Offset: 0xE500E0 VA: 0xE500E0
	// RVA: 0x147AF38 Offset: 0x147AF38 VA: 0x147AF38
	public byte get_cleanSheetsTally() { }

	[CompilerGeneratedAttribute] // RVA: 0xE500F0 Offset: 0xE500F0 VA: 0xE500F0
	// RVA: 0x147AF40 Offset: 0x147AF40 VA: 0x147AF40
	public void set_cleanSheetsTally(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50100 Offset: 0xE50100 VA: 0xE50100
	// RVA: 0x147AF48 Offset: 0x147AF48 VA: 0x147AF48
	public List<byte> get_AvailableSquadNo() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50110 Offset: 0xE50110 VA: 0xE50110
	// RVA: 0x147AF50 Offset: 0x147AF50 VA: 0x147AF50
	public void set_AvailableSquadNo(List<byte> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50120 Offset: 0xE50120 VA: 0xE50120
	// RVA: 0x147AF58 Offset: 0x147AF58 VA: 0x147AF58
	public byte get_OrigAverageRating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50130 Offset: 0xE50130 VA: 0xE50130
	// RVA: 0x147AF60 Offset: 0x147AF60 VA: 0x147AF60
	public void set_OrigAverageRating(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50140 Offset: 0xE50140 VA: 0xE50140
	// RVA: 0x147AF68 Offset: 0x147AF68 VA: 0x147AF68
	public List<short> get_TopPlayers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50150 Offset: 0xE50150 VA: 0xE50150
	// RVA: 0x147AF70 Offset: 0x147AF70 VA: 0x147AF70
	public void set_TopPlayers(List<short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50160 Offset: 0xE50160 VA: 0xE50160
	// RVA: 0x147AF78 Offset: 0x147AF78 VA: 0x147AF78
	public DateTime get_LastTransferOutDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50170 Offset: 0xE50170 VA: 0xE50170
	// RVA: 0x147AF80 Offset: 0x147AF80 VA: 0x147AF80
	public void set_LastTransferOutDate(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50180 Offset: 0xE50180 VA: 0xE50180
	// RVA: 0x147AF88 Offset: 0x147AF88 VA: 0x147AF88
	public DateTime get_LastTransferInDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50190 Offset: 0xE50190 VA: 0xE50190
	// RVA: 0x147AF90 Offset: 0x147AF90 VA: 0x147AF90
	public void set_LastTransferInDate(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE501A0 Offset: 0xE501A0 VA: 0xE501A0
	// RVA: 0x147AF98 Offset: 0x147AF98 VA: 0x147AF98
	public byte get_transferTier() { }

	[CompilerGeneratedAttribute] // RVA: 0xE501B0 Offset: 0xE501B0 VA: 0xE501B0
	// RVA: 0x147AFA0 Offset: 0x147AFA0 VA: 0x147AFA0
	public void set_transferTier(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE501C0 Offset: 0xE501C0 VA: 0xE501C0
	// RVA: 0x147AFA8 Offset: 0x147AFA8 VA: 0x147AFA8
	public List<int> get_transferlist() { }

	[CompilerGeneratedAttribute] // RVA: 0xE501D0 Offset: 0xE501D0 VA: 0xE501D0
	// RVA: 0x147AFB0 Offset: 0x147AFB0 VA: 0x147AFB0
	public void set_transferlist(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE501E0 Offset: 0xE501E0 VA: 0xE501E0
	// RVA: 0x147AFB8 Offset: 0x147AFB8 VA: 0x147AFB8
	public TransferProfile get_profile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE501F0 Offset: 0xE501F0 VA: 0xE501F0
	// RVA: 0x147AFC0 Offset: 0x147AFC0 VA: 0x147AFC0
	public TransferTransactionsManager get_transferTransactionsManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50200 Offset: 0xE50200 VA: 0xE50200
	// RVA: 0x147AFC8 Offset: 0x147AFC8 VA: 0x147AFC8
	public void set_transferTransactionsManager(TransferTransactionsManager value) { }

	// RVA: 0x147AFD0 Offset: 0x147AFD0 VA: 0x147AFD0
	public void .ctor() { }

	// RVA: 0x147B104 Offset: 0x147B104 VA: 0x147B104
	public void .ctor(string file, List<int> FieldsInFile) { }

	// RVA: 0x147C168 Offset: 0x147C168 VA: 0x147C168
	public static bool isClubActive(short clubId) { }

	// RVA: 0x147C330 Offset: 0x147C330 VA: 0x147C330
	public void removePlayerFromClubTransferList(int playerId, bool isManagedClub) { }

	// RVA: 0x147C424 Offset: 0x147C424 VA: 0x147C424
	public static void RetirePlayer(int playerId, short clubId, bool refreshClub = True) { }

	// RVA: 0x147C114 Offset: 0x147C114 VA: 0x147C114
	private void AssignValidFormationID() { }

	// RVA: 0x147C544 Offset: 0x147C544 VA: 0x147C544
	internal static bool WillBuyPlayers(short clubId, DateTime oneWeekAgo) { }

	// RVA: 0x147C680 Offset: 0x147C680 VA: 0x147C680
	public static byte GetCoefficient(short clubid) { }

	// RVA: 0x147C768 Offset: 0x147C768 VA: 0x147C768
	public static bool GetRichOwners(short clubid) { }

	// RVA: 0x147C858 Offset: 0x147C858 VA: 0x147C858
	public void LoadNamePack(string nameString, string shortNameString, string fileUrlString) { }

	// RVA: 0x147C868 Offset: 0x147C868 VA: 0x147C868
	public void LoadNamePack(string[] fields) { }

	// RVA: 0x147C93C Offset: 0x147C93C VA: 0x147C93C
	public static void InitRGYBCodes() { }

	// RVA: 0x147CA78 Offset: 0x147CA78 VA: 0x147CA78
	public static RGYBCode GetRGYBCode(short clubID) { }

	// RVA: 0x147CB10 Offset: 0x147CB10 VA: 0x147CB10
	public static List<int> GetStaff(int clubid) { }

	// RVA: 0x147CB18 Offset: 0x147CB18 VA: 0x147CB18
	public static List<int> GetStaff(int clubid, int stafftype) { }

	// RVA: 0x147D128 Offset: 0x147D128 VA: 0x147D128
	public static int GetWages(short clubID) { }

	// RVA: 0x147D46C Offset: 0x147D46C VA: 0x147D46C
	public static List<Club.PlayedFixtureDetails> GetPlayedFixtures(short clubid, DateTime startdate, DateTime enddate) { }

	// RVA: 0x147D734 Offset: 0x147D734 VA: 0x147D734
	public static Dictionary<int, string> GetAllPlayersForm(short clubid) { }

	// RVA: 0x147DB90 Offset: 0x147DB90 VA: 0x147DB90
	public static List<byte> GetAvailableSquadNo(short clubid) { }

	// RVA: 0x147DC78 Offset: 0x147DC78 VA: 0x147DC78
	public static void SetSquadNoAvailablity(short clubid, byte squadNo, bool available) { }

	// RVA: 0x147DD40 Offset: 0x147DD40 VA: 0x147DD40
	public void SetSquadNoAvailability(byte squadNo, bool available) { }

	// RVA: 0x147DDE8 Offset: 0x147DDE8 VA: 0x147DDE8
	public static List<int> GetUnassignedPlayers(short clubid) { }

	// RVA: 0x147DF08 Offset: 0x147DF08 VA: 0x147DF08
	public static int GetAverageWages(short clubid) { }

	// RVA: 0x147E080 Offset: 0x147E080 VA: 0x147E080
	public static int GetAverageAge(short clubid) { }

	// RVA: 0x147E2D0 Offset: 0x147E2D0 VA: 0x147E2D0
	public static int GetYouthPlayedMinutes(short clubid, string seasonID) { }

	// RVA: 0x147E44C Offset: 0x147E44C VA: 0x147E44C
	public static int GetFanbaseSize(short clubid) { }

	// RVA: 0x147E55C Offset: 0x147E55C VA: 0x147E55C
	public static void RecalcFanbaseSize(short clubid) { }

	// RVA: 0x147EDF0 Offset: 0x147EDF0 VA: 0x147EDF0
	public static Club.MaxValueData GetMaxValuePlayer(short clubid) { }

	// RVA: 0x147EF30 Offset: 0x147EF30 VA: 0x147EF30
	public static List<int> GetLoanedOutPlayers(short clubId) { }

	// RVA: 0x147EFD0 Offset: 0x147EFD0 VA: 0x147EFD0
	public static int GetTopScorer(short clubId) { }

	// RVA: 0x147F160 Offset: 0x147F160 VA: 0x147F160
	public static int GetPlayerWages(short clubid) { }

	// RVA: 0x147F248 Offset: 0x147F248 VA: 0x147F248
	public static byte GetPredictedLeaguePos(short clubid) { }

	// RVA: 0x147F458 Offset: 0x147F458 VA: 0x147F458
	public static byte GetAveragePotenial(short clubid) { }

	// RVA: 0x147ED00 Offset: 0x147ED00 VA: 0x147ED00
	public static byte GetAverageRatingOrig(short clubid) { }

	// RVA: 0x147E99C Offset: 0x147E99C VA: 0x147E99C
	public static byte GetAverageRating(short clubid, bool forceAccuratePlayerRating = False) { }

	// RVA: 0x147F8B8 Offset: 0x147F8B8 VA: 0x147F8B8
	public static float GetAverageRatingPrecise(short clubid) { }

	// RVA: 0x147FA74 Offset: 0x147FA74 VA: 0x147FA74
	public static byte GetTopFifteenTeamRating(short clubid, int chosenPlayers = 15) { }

	// RVA: 0x147FCC0 Offset: 0x147FCC0 VA: 0x147FCC0
	public static bool CheckMaxFirstTeam(short clubID) { }

	// RVA: 0x147FDB4 Offset: 0x147FDB4 VA: 0x147FDB4
	public static bool CheckMinFirstTeam(short clubID) { }

	// RVA: 0x147FEA8 Offset: 0x147FEA8 VA: 0x147FEA8
	public static Club.ClubMinMaxRating GetPlayersMaxMinRating(short clubid, int idxfrom, int idxto) { }

	// RVA: 0x14801C8 Offset: 0x14801C8 VA: 0x14801C8
	public static int GetAttendance(short clubID) { }

	// RVA: 0x14802DC Offset: 0x14802DC VA: 0x14802DC
	public bool WillSellPlayers(short clubId) { }

	// RVA: 0x147E214 Offset: 0x147E214 VA: 0x147E214
	public static int GetNumPlayers(short ID) { }

	// RVA: 0x1480380 Offset: 0x1480380 VA: 0x1480380
	public static string GetLink(short ID) { }

	// RVA: 0x1480424 Offset: 0x1480424 VA: 0x1480424
	public static string GetLogoFilename(short ID) { }

	// RVA: 0x148041C Offset: 0x148041C VA: 0x148041C
	public static string GetName(short ID) { }

	// RVA: 0x1480514 Offset: 0x1480514 VA: 0x1480514
	public static string GetName(short ID, bool appendClubID) { }

	// RVA: 0x148081C Offset: 0x148081C VA: 0x148081C
	public static string GetShortName(short ID) { }

	// RVA: 0x14809D4 Offset: 0x14809D4 VA: 0x14809D4
	public static string GetMediumName(short ID) { }

	// RVA: 0x1480B44 Offset: 0x1480B44 VA: 0x1480B44
	public static short GetClubDataID(short ID) { }

	// RVA: 0x147E8B4 Offset: 0x147E8B4 VA: 0x147E8B4
	public static int GetStadiumDataID(short ID) { }

	// RVA: 0x1480C2C Offset: 0x1480C2C VA: 0x1480C2C
	public static short GetReputation(short ID) { }

	// RVA: 0x1480D14 Offset: 0x1480D14 VA: 0x1480D14
	public static short GetClubsLeagueNumTeams(short ID) { }

	// RVA: 0x147D26C Offset: 0x147D26C VA: 0x147D26C
	public static PlayerSquad GetPlayers(short clubid) { }

	// RVA: 0x1480D2C Offset: 0x1480D2C VA: 0x1480D2C
	public static List<int> GetPlayersInclLoanedOut(short clubid) { }

	// RVA: 0x1480EB0 Offset: 0x1480EB0 VA: 0x1480EB0
	public static List<int> GetPlayersByPosition(short clubid, int requiredPosition, bool preferedPos = False) { }

	// RVA: 0x1481094 Offset: 0x1481094 VA: 0x1481094
	public static List<int> GetPlayersByDescription(short clubid, byte requiredDesc) { }

	// RVA: 0x1481284 Offset: 0x1481284 VA: 0x1481284
	public static List<int> GetTopPlayers(short clubid, short numTopPlayers = 11) { }

	// RVA: 0x14815A8 Offset: 0x14815A8 VA: 0x14815A8
	public static int GetTopPlayer(short clubid) { }

	// RVA: 0x14816BC Offset: 0x14816BC VA: 0x14816BC
	public static bool AreSimilarRatedTeams(short clubid1, short clubid2) { }

	// RVA: 0x1481764 Offset: 0x1481764 VA: 0x1481764
	public static bool IsKeyGame(short clubid1, short clubid2) { }

	// RVA: 0x1481D14 Offset: 0x1481D14 VA: 0x1481D14
	public static bool AreRivals(short clubid1, short clubid2) { }

	// RVA: 0x1481E44 Offset: 0x1481E44 VA: 0x1481E44
	public static bool AreBitterRivals(short clubid1, short clubid2) { }

	// RVA: 0x1481F90 Offset: 0x1481F90 VA: 0x1481F90
	public static short GetCountryDataID(short clubID) { }

	// RVA: 0x147C240 Offset: 0x147C240 VA: 0x147C240
	public static short GetAssociationID(short clubID) { }

	// RVA: 0x1482078 Offset: 0x1482078 VA: 0x1482078
	public static Nullable<short> GetContinentID(short clubID) { }

	// RVA: 0x1482470 Offset: 0x1482470 VA: 0x1482470
	public static byte GetDivision(short clubID) { }

	// RVA: 0x1481954 Offset: 0x1481954 VA: 0x1481954
	public static byte GetPredictedLeaguePosition(short clubId) { }

	// RVA: 0x1482574 Offset: 0x1482574 VA: 0x1482574
	public static int GetClubPerformanceInLeague(short clubId) { }

	// RVA: 0x1481808 Offset: 0x1481808 VA: 0x1481808
	public static short GetNumberOfLeagueGamesPlayed(int clubId) { }

	// RVA: 0x14825CC Offset: 0x14825CC VA: 0x14825CC
	public static bool IsTeamPlayingWell(short ClubId) { }

	// RVA: 0x1482654 Offset: 0x1482654 VA: 0x1482654
	public static int GetCurrentInjuryCount(short clubId) { }

	// RVA: 0x147E7CC Offset: 0x147E7CC VA: 0x147E7CC
	public static int GetLeagueDataId(short clubID) { }

	// RVA: 0x1482740 Offset: 0x1482740 VA: 0x1482740
	public static int GetManagerID(int clubID) { }

	// RVA: 0x148292C Offset: 0x148292C VA: 0x148292C
	public static short GetNumberOfGamesPlayedThisSeason(short clubid) { }

	// RVA: 0x1482A88 Offset: 0x1482A88 VA: 0x1482A88
	public static byte GetClubDifficulty(short clubid, int leagueid) { }

	// RVA: 0x148304C Offset: 0x148304C VA: 0x148304C
	public static short GetExpectedCupPosition(short clubid, Cup cup) { }

	// RVA: 0x1483520 Offset: 0x1483520 VA: 0x1483520
	public static int GetTakeoverPrice(short clubid) { }

	// RVA: 0x1483690 Offset: 0x1483690 VA: 0x1483690
	public static double GetSeasonProfits(short clubid, bool viewIncome = False) { }

	// RVA: 0x148445C Offset: 0x148445C VA: 0x148445C
	public static short GetFinancialDifficulty(short clubid) { }

	// RVA: 0x1484904 Offset: 0x1484904 VA: 0x1484904
	public static int GetSizeOfClub(short clubid) { }

	// RVA: 0x1484BD0 Offset: 0x1484BD0 VA: 0x1484BD0
	public static double GetSquadValue(short clubid) { }

	// RVA: 0x1484CB8 Offset: 0x1484CB8 VA: 0x1484CB8
	public static float GetAverageSquadValue(short clubID) { }

	// RVA: 0x1484DDC Offset: 0x1484DDC VA: 0x1484DDC
	public static List<int> GetTop5Earners(short clubid) { }

	// RVA: 0x148390C Offset: 0x148390C VA: 0x148390C
	public static List<ClubScheduleInfo> GetSchedule(short clubid) { }

	// RVA: 0x148517C Offset: 0x148517C VA: 0x148517C
	public static List<ClubScheduleInfo> GetLastNumberOfPlayedFixtures(short clubID, int numFixtures) { }

	// RVA: 0x14852F4 Offset: 0x14852F4 VA: 0x14852F4
	public static bool DidWinLastMatch(short clubId) { }

	// RVA: 0x1485438 Offset: 0x1485438 VA: 0x1485438
	public static int GetTotalPointsFromLastGames(List<ClubScheduleInfo> clubsSchedule, short clubID) { }

	// RVA: 0x14856C4 Offset: 0x14856C4 VA: 0x14856C4
	public static List<ClubScheduleInfo> GetFixturesInRange(short clubID, DateTime dateFrom, DateTime dateTo) { }

	// RVA: 0x14857AC Offset: 0x14857AC VA: 0x14857AC
	public static List<Fixture> GetFullFixturesInRange(short clubID, DateTime dateFrom, DateTime dateTo) { }

	// RVA: 0x1485930 Offset: 0x1485930 VA: 0x1485930
	public static void populateTransferList(short clubid) { }

	// RVA: 0x1485B68 Offset: 0x1485B68 VA: 0x1485B68
	public static int numberOfPlayersrequiredForPosition(short clubid, int position) { }

	// RVA: 0x1485C30 Offset: 0x1485C30 VA: 0x1485C30
	public static void EnsureSquadAdequatePosition(short clubId, int playerPos) { }

	// RVA: 0x1485D4C Offset: 0x1485D4C VA: 0x1485D4C
	internal static void PostMatch(short clubID, Matchday.MatchResult result) { }

	// RVA: 0x1485E3C Offset: 0x1485E3C VA: 0x1485E3C
	public static void SquadHealthCheck(short clubId, Fixture fixture) { }

	// RVA: 0x14862CC Offset: 0x14862CC VA: 0x14862CC
	public static ClubKitStyle GetKitStyle(short kitID, short clubID) { }

	// RVA: 0x1486464 Offset: 0x1486464 VA: 0x1486464
	public static Color GetHomePrimaryColour(short clubid) { }

	// RVA: 0x1486590 Offset: 0x1486590 VA: 0x1486590
	internal void InitLeagueData(LeagueData leagueData) { }
}

// Namespace: 

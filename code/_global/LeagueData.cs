// namespace: (global)
// kind: class
// source: dump.cs lines 476237-476676

public class LeagueData // TypeDefIndex: 9279
{
	// Fields
	private const int BundesligaLeagueID = 39;
	private const int Bundesliga2LeagueID = 40;
	[CompilerGeneratedAttribute] // RVA: 0xE40230 Offset: 0xE40230 VA: 0xE40230
	private short <LeagueID>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE40240 Offset: 0xE40240 VA: 0xE40240
	private string <Name>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE40250 Offset: 0xE40250 VA: 0xE40250
	private string <PhotoFilename>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE40260 Offset: 0xE40260 VA: 0xE40260
	private short <BaseImgURLType>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE40270 Offset: 0xE40270 VA: 0xE40270
	private short <AssociationID>k__BackingField; // 0x2A
	[CompilerGeneratedAttribute] // RVA: 0xE40280 Offset: 0xE40280 VA: 0xE40280
	private byte <Division>k__BackingField; // 0x2C
	[CompilerGeneratedAttribute] // RVA: 0xE40290 Offset: 0xE40290 VA: 0xE40290
	private byte <NumPromoted>k__BackingField; // 0x2D
	[CompilerGeneratedAttribute] // RVA: 0xE402A0 Offset: 0xE402A0 VA: 0xE402A0
	private byte <NumRelegated>k__BackingField; // 0x2E
	[CompilerGeneratedAttribute] // RVA: 0xE402B0 Offset: 0xE402B0 VA: 0xE402B0
	private byte <NumPlayoffPromoted>k__BackingField; // 0x2F
	[CompilerGeneratedAttribute] // RVA: 0xE402C0 Offset: 0xE402C0 VA: 0xE402C0
	private byte <NumPlayoffRelegated>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE402D0 Offset: 0xE402D0 VA: 0xE402D0
	private byte <NumRounds>k__BackingField; // 0x31
	[CompilerGeneratedAttribute] // RVA: 0xE402E0 Offset: 0xE402E0 VA: 0xE402E0
	private byte <NumTeams>k__BackingField; // 0x32
	[CompilerGeneratedAttribute] // RVA: 0xE402F0 Offset: 0xE402F0 VA: 0xE402F0
	private byte <TransferTier>k__BackingField; // 0x33
	[CompilerGeneratedAttribute] // RVA: 0xE40300 Offset: 0xE40300 VA: 0xE40300
	private byte <SeasonOneStart>k__BackingField; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xE40310 Offset: 0xE40310 VA: 0xE40310
	private byte <SeasonOneEnd>k__BackingField; // 0x35
	[CompilerGeneratedAttribute] // RVA: 0xE40320 Offset: 0xE40320 VA: 0xE40320
	private byte <SeasonOneBreak>k__BackingField; // 0x36
	[CompilerGeneratedAttribute] // RVA: 0xE40330 Offset: 0xE40330 VA: 0xE40330
	private byte <SeasonOneBreakLength>k__BackingField; // 0x37
	[CompilerGeneratedAttribute] // RVA: 0xE40340 Offset: 0xE40340 VA: 0xE40340
	private byte <SeasonTwoStart>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE40350 Offset: 0xE40350 VA: 0xE40350
	private byte <SeasonTwoEnd>k__BackingField; // 0x39
	[CompilerGeneratedAttribute] // RVA: 0xE40360 Offset: 0xE40360 VA: 0xE40360
	private byte <SeasonTwoBreak>k__BackingField; // 0x3A
	[CompilerGeneratedAttribute] // RVA: 0xE40370 Offset: 0xE40370 VA: 0xE40370
	private byte <SeasonTwoBreakLength>k__BackingField; // 0x3B
	[CompilerGeneratedAttribute] // RVA: 0xE40380 Offset: 0xE40380 VA: 0xE40380
	private short <BeginTransferMonth>k__BackingField; // 0x3C
	[CompilerGeneratedAttribute] // RVA: 0xE40390 Offset: 0xE40390 VA: 0xE40390
	private short <BeginTransferDay>k__BackingField; // 0x3E
	[CompilerGeneratedAttribute] // RVA: 0xE403A0 Offset: 0xE403A0 VA: 0xE403A0
	private short <EndTransferMonth>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE403B0 Offset: 0xE403B0 VA: 0xE403B0
	private short <EndTransferDay>k__BackingField; // 0x42
	[CompilerGeneratedAttribute] // RVA: 0xE403C0 Offset: 0xE403C0 VA: 0xE403C0
	private byte <TopTierContAuto>k__BackingField; // 0x44
	[CompilerGeneratedAttribute] // RVA: 0xE403D0 Offset: 0xE403D0 VA: 0xE403D0
	private byte <TopTierContQual>k__BackingField; // 0x45
	[CompilerGeneratedAttribute] // RVA: 0xE403E0 Offset: 0xE403E0 VA: 0xE403E0
	private byte <SecTierContAuto>k__BackingField; // 0x46
	[CompilerGeneratedAttribute] // RVA: 0xE403F0 Offset: 0xE403F0 VA: 0xE403F0
	private byte <SecTierContQual>k__BackingField; // 0x47
	public List<KeyValuePair<int, DateTime>> GameTimes; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE40400 Offset: 0xE40400 VA: 0xE40400
	private List<short> <ClubIDs>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE40410 Offset: 0xE40410 VA: 0xE40410
	private Dictionary<short, short> <Honours>k__BackingField; // 0x58
	public static Dictionary<short, IntValueCache> LeagueRatingCache; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE40420 Offset: 0xE40420 VA: 0xE40420
	private readonly List<short> <internationalTransferLeaguePartners>k__BackingField; // 0x60
	public byte OrigAverageRating; // 0x68

	// Properties
	public short LeagueID { get; set; }
	public string Name { get; set; }
	public string PhotoFilename { get; set; }
	public short BaseImgURLType { get; set; }
	public short AssociationID { get; set; }
	public byte Division { get; set; }
	public byte NumPromoted { get; set; }
	public byte NumRelegated { get; set; }
	public byte NumPlayoffPromoted { get; set; }
	public byte NumPlayoffRelegated { get; set; }
	public byte NumRounds { get; set; }
	public byte NumTeams { get; set; }
	public byte TransferTier { get; set; }
	public byte SeasonOneStart { get; set; }
	public byte SeasonOneEnd { get; set; }
	public byte SeasonOneBreak { get; set; }
	public byte SeasonOneBreakLength { get; set; }
	public byte SeasonTwoStart { get; set; }
	public byte SeasonTwoEnd { get; set; }
	public byte SeasonTwoBreak { get; set; }
	public byte SeasonTwoBreakLength { get; set; }
	public short BeginTransferMonth { get; set; }
	public short BeginTransferDay { get; set; }
	public short EndTransferMonth { get; set; }
	public short EndTransferDay { get; set; }
	public byte TopTierContAuto { get; set; }
	public byte TopTierContQual { get; set; }
	public byte SecTierContAuto { get; set; }
	public byte SecTierContQual { get; set; }
	public List<short> ClubIDs { get; set; }
	public Dictionary<short, short> Honours { get; set; }
	public List<short> internationalTransferLeaguePartners { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE505E0 Offset: 0xE505E0 VA: 0xE505E0
	// RVA: 0x168B324 Offset: 0x168B324 VA: 0x168B324
	public short get_LeagueID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE505F0 Offset: 0xE505F0 VA: 0xE505F0
	// RVA: 0x168B32C Offset: 0x168B32C VA: 0x168B32C
	public void set_LeagueID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50600 Offset: 0xE50600 VA: 0xE50600
	// RVA: 0x168B334 Offset: 0x168B334 VA: 0x168B334
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50610 Offset: 0xE50610 VA: 0xE50610
	// RVA: 0x168B33C Offset: 0x168B33C VA: 0x168B33C
	public void set_Name(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50620 Offset: 0xE50620 VA: 0xE50620
	// RVA: 0x168B344 Offset: 0x168B344 VA: 0x168B344
	public string get_PhotoFilename() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50630 Offset: 0xE50630 VA: 0xE50630
	// RVA: 0x168B34C Offset: 0x168B34C VA: 0x168B34C
	public void set_PhotoFilename(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50640 Offset: 0xE50640 VA: 0xE50640
	// RVA: 0x168B354 Offset: 0x168B354 VA: 0x168B354
	public short get_BaseImgURLType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50650 Offset: 0xE50650 VA: 0xE50650
	// RVA: 0x168B35C Offset: 0x168B35C VA: 0x168B35C
	public void set_BaseImgURLType(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50660 Offset: 0xE50660 VA: 0xE50660
	// RVA: 0x168B364 Offset: 0x168B364 VA: 0x168B364
	public short get_AssociationID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50670 Offset: 0xE50670 VA: 0xE50670
	// RVA: 0x168B36C Offset: 0x168B36C VA: 0x168B36C
	public void set_AssociationID(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50680 Offset: 0xE50680 VA: 0xE50680
	// RVA: 0x168B374 Offset: 0x168B374 VA: 0x168B374
	public byte get_Division() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50690 Offset: 0xE50690 VA: 0xE50690
	// RVA: 0x168B37C Offset: 0x168B37C VA: 0x168B37C
	public void set_Division(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE506A0 Offset: 0xE506A0 VA: 0xE506A0
	// RVA: 0x168B384 Offset: 0x168B384 VA: 0x168B384
	public byte get_NumPromoted() { }

	[CompilerGeneratedAttribute] // RVA: 0xE506B0 Offset: 0xE506B0 VA: 0xE506B0
	// RVA: 0x168B38C Offset: 0x168B38C VA: 0x168B38C
	public void set_NumPromoted(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE506C0 Offset: 0xE506C0 VA: 0xE506C0
	// RVA: 0x168B394 Offset: 0x168B394 VA: 0x168B394
	public byte get_NumRelegated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE506D0 Offset: 0xE506D0 VA: 0xE506D0
	// RVA: 0x168B39C Offset: 0x168B39C VA: 0x168B39C
	public void set_NumRelegated(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE506E0 Offset: 0xE506E0 VA: 0xE506E0
	// RVA: 0x168B3A4 Offset: 0x168B3A4 VA: 0x168B3A4
	public byte get_NumPlayoffPromoted() { }

	[CompilerGeneratedAttribute] // RVA: 0xE506F0 Offset: 0xE506F0 VA: 0xE506F0
	// RVA: 0x168B3AC Offset: 0x168B3AC VA: 0x168B3AC
	public void set_NumPlayoffPromoted(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50700 Offset: 0xE50700 VA: 0xE50700
	// RVA: 0x168B3B4 Offset: 0x168B3B4 VA: 0x168B3B4
	public byte get_NumPlayoffRelegated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50710 Offset: 0xE50710 VA: 0xE50710
	// RVA: 0x168B3BC Offset: 0x168B3BC VA: 0x168B3BC
	public void set_NumPlayoffRelegated(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50720 Offset: 0xE50720 VA: 0xE50720
	// RVA: 0x168B3C4 Offset: 0x168B3C4 VA: 0x168B3C4
	public byte get_NumRounds() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50730 Offset: 0xE50730 VA: 0xE50730
	// RVA: 0x168B3CC Offset: 0x168B3CC VA: 0x168B3CC
	public void set_NumRounds(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50740 Offset: 0xE50740 VA: 0xE50740
	// RVA: 0x168B3D4 Offset: 0x168B3D4 VA: 0x168B3D4
	public byte get_NumTeams() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50750 Offset: 0xE50750 VA: 0xE50750
	// RVA: 0x168B3DC Offset: 0x168B3DC VA: 0x168B3DC
	public void set_NumTeams(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50760 Offset: 0xE50760 VA: 0xE50760
	// RVA: 0x168B3E4 Offset: 0x168B3E4 VA: 0x168B3E4
	public byte get_TransferTier() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50770 Offset: 0xE50770 VA: 0xE50770
	// RVA: 0x168B3EC Offset: 0x168B3EC VA: 0x168B3EC
	public void set_TransferTier(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50780 Offset: 0xE50780 VA: 0xE50780
	// RVA: 0x168B3F4 Offset: 0x168B3F4 VA: 0x168B3F4
	public byte get_SeasonOneStart() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50790 Offset: 0xE50790 VA: 0xE50790
	// RVA: 0x168B3FC Offset: 0x168B3FC VA: 0x168B3FC
	public void set_SeasonOneStart(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE507A0 Offset: 0xE507A0 VA: 0xE507A0
	// RVA: 0x168B404 Offset: 0x168B404 VA: 0x168B404
	public byte get_SeasonOneEnd() { }

	[CompilerGeneratedAttribute] // RVA: 0xE507B0 Offset: 0xE507B0 VA: 0xE507B0
	// RVA: 0x168B40C Offset: 0x168B40C VA: 0x168B40C
	public void set_SeasonOneEnd(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE507C0 Offset: 0xE507C0 VA: 0xE507C0
	// RVA: 0x168B414 Offset: 0x168B414 VA: 0x168B414
	public byte get_SeasonOneBreak() { }

	[CompilerGeneratedAttribute] // RVA: 0xE507D0 Offset: 0xE507D0 VA: 0xE507D0
	// RVA: 0x168B41C Offset: 0x168B41C VA: 0x168B41C
	public void set_SeasonOneBreak(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE507E0 Offset: 0xE507E0 VA: 0xE507E0
	// RVA: 0x168B424 Offset: 0x168B424 VA: 0x168B424
	public byte get_SeasonOneBreakLength() { }

	[CompilerGeneratedAttribute] // RVA: 0xE507F0 Offset: 0xE507F0 VA: 0xE507F0
	// RVA: 0x168B42C Offset: 0x168B42C VA: 0x168B42C
	public void set_SeasonOneBreakLength(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50800 Offset: 0xE50800 VA: 0xE50800
	// RVA: 0x168B434 Offset: 0x168B434 VA: 0x168B434
	public byte get_SeasonTwoStart() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50810 Offset: 0xE50810 VA: 0xE50810
	// RVA: 0x168B43C Offset: 0x168B43C VA: 0x168B43C
	public void set_SeasonTwoStart(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50820 Offset: 0xE50820 VA: 0xE50820
	// RVA: 0x168B444 Offset: 0x168B444 VA: 0x168B444
	public byte get_SeasonTwoEnd() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50830 Offset: 0xE50830 VA: 0xE50830
	// RVA: 0x168B44C Offset: 0x168B44C VA: 0x168B44C
	public void set_SeasonTwoEnd(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50840 Offset: 0xE50840 VA: 0xE50840
	// RVA: 0x168B454 Offset: 0x168B454 VA: 0x168B454
	public byte get_SeasonTwoBreak() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50850 Offset: 0xE50850 VA: 0xE50850
	// RVA: 0x168B45C Offset: 0x168B45C VA: 0x168B45C
	public void set_SeasonTwoBreak(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50860 Offset: 0xE50860 VA: 0xE50860
	// RVA: 0x168B464 Offset: 0x168B464 VA: 0x168B464
	public byte get_SeasonTwoBreakLength() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50870 Offset: 0xE50870 VA: 0xE50870
	// RVA: 0x168B46C Offset: 0x168B46C VA: 0x168B46C
	public void set_SeasonTwoBreakLength(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50880 Offset: 0xE50880 VA: 0xE50880
	// RVA: 0x168B474 Offset: 0x168B474 VA: 0x168B474
	public short get_BeginTransferMonth() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50890 Offset: 0xE50890 VA: 0xE50890
	// RVA: 0x168B47C Offset: 0x168B47C VA: 0x168B47C
	public void set_BeginTransferMonth(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE508A0 Offset: 0xE508A0 VA: 0xE508A0
	// RVA: 0x168B484 Offset: 0x168B484 VA: 0x168B484
	public short get_BeginTransferDay() { }

	[CompilerGeneratedAttribute] // RVA: 0xE508B0 Offset: 0xE508B0 VA: 0xE508B0
	// RVA: 0x168B48C Offset: 0x168B48C VA: 0x168B48C
	public void set_BeginTransferDay(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE508C0 Offset: 0xE508C0 VA: 0xE508C0
	// RVA: 0x168B494 Offset: 0x168B494 VA: 0x168B494
	public short get_EndTransferMonth() { }

	[CompilerGeneratedAttribute] // RVA: 0xE508D0 Offset: 0xE508D0 VA: 0xE508D0
	// RVA: 0x168B49C Offset: 0x168B49C VA: 0x168B49C
	public void set_EndTransferMonth(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE508E0 Offset: 0xE508E0 VA: 0xE508E0
	// RVA: 0x168B4A4 Offset: 0x168B4A4 VA: 0x168B4A4
	public short get_EndTransferDay() { }

	[CompilerGeneratedAttribute] // RVA: 0xE508F0 Offset: 0xE508F0 VA: 0xE508F0
	// RVA: 0x168B4AC Offset: 0x168B4AC VA: 0x168B4AC
	public void set_EndTransferDay(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50900 Offset: 0xE50900 VA: 0xE50900
	// RVA: 0x168B4B4 Offset: 0x168B4B4 VA: 0x168B4B4
	public byte get_TopTierContAuto() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50910 Offset: 0xE50910 VA: 0xE50910
	// RVA: 0x168B4BC Offset: 0x168B4BC VA: 0x168B4BC
	public void set_TopTierContAuto(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50920 Offset: 0xE50920 VA: 0xE50920
	// RVA: 0x168B4C4 Offset: 0x168B4C4 VA: 0x168B4C4
	public byte get_TopTierContQual() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50930 Offset: 0xE50930 VA: 0xE50930
	// RVA: 0x168B4CC Offset: 0x168B4CC VA: 0x168B4CC
	public void set_TopTierContQual(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50940 Offset: 0xE50940 VA: 0xE50940
	// RVA: 0x168B4D4 Offset: 0x168B4D4 VA: 0x168B4D4
	public byte get_SecTierContAuto() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50950 Offset: 0xE50950 VA: 0xE50950
	// RVA: 0x168B4DC Offset: 0x168B4DC VA: 0x168B4DC
	public void set_SecTierContAuto(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50960 Offset: 0xE50960 VA: 0xE50960
	// RVA: 0x168B4E4 Offset: 0x168B4E4 VA: 0x168B4E4
	public byte get_SecTierContQual() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50970 Offset: 0xE50970 VA: 0xE50970
	// RVA: 0x168B4EC Offset: 0x168B4EC VA: 0x168B4EC
	public void set_SecTierContQual(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE50980 Offset: 0xE50980 VA: 0xE50980
	// RVA: 0x168B4F4 Offset: 0x168B4F4 VA: 0x168B4F4
	public List<short> get_ClubIDs() { }

	[CompilerGeneratedAttribute] // RVA: 0xE50990 Offset: 0xE50990 VA: 0xE50990
	// RVA: 0x168B4FC Offset: 0x168B4FC VA: 0x168B4FC
	public void set_ClubIDs(List<short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE509A0 Offset: 0xE509A0 VA: 0xE509A0
	// RVA: 0x168B504 Offset: 0x168B504 VA: 0x168B504
	public Dictionary<short, short> get_Honours() { }

	[CompilerGeneratedAttribute] // RVA: 0xE509B0 Offset: 0xE509B0 VA: 0xE509B0
	// RVA: 0x168B50C Offset: 0x168B50C VA: 0x168B50C
	public void set_Honours(Dictionary<short, short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE509C0 Offset: 0xE509C0 VA: 0xE509C0
	// RVA: 0x168B514 Offset: 0x168B514 VA: 0x168B514
	public List<short> get_internationalTransferLeaguePartners() { }

	// RVA: 0x168B51C Offset: 0x168B51C VA: 0x168B51C
	public void .ctor() { }

	// RVA: 0x168B608 Offset: 0x168B608 VA: 0x168B608
	public void .ctor(string file, List<int> FieldsInFile, List<short> clubIDs, List<short> honours) { }

	// RVA: 0x168C470 Offset: 0x168C470 VA: 0x168C470
	public void .ctor(string[] fields, short[] clubIDs, short[] honours) { }

	// RVA: 0x168CD2C Offset: 0x168CD2C VA: 0x168CD2C
	public static string GetLink(int ID) { }

	// RVA: 0x168CE1C Offset: 0x168CE1C VA: 0x168CE1C
	public static string GetName(int id) { }

	// RVA: 0x168CF88 Offset: 0x168CF88 VA: 0x168CF88
	public static string GetLogoFilename(int id) { }

	// RVA: 0x168D0F4 Offset: 0x168D0F4 VA: 0x168D0F4
	public static void Init(int id) { }

	// RVA: 0x168D544 Offset: 0x168D544 VA: 0x168D544
	public static int GetRatingOrig(int id) { }

	// RVA: 0x168D1BC Offset: 0x168D1BC VA: 0x168D1BC
	public static int GetRating(int id) { }

	// RVA: 0x168D5DC Offset: 0x168D5DC VA: 0x168D5DC
	public static int GetRatingQuick(short id) { }

	// RVA: 0x168D83C Offset: 0x168D83C VA: 0x168D83C
	public static int GetTopLeagueRating() { }

	// RVA: 0x168D9A4 Offset: 0x168D9A4 VA: 0x168D9A4
	public static int GetTopLeagueRatingQuick() { }

	// RVA: 0x168DB0C Offset: 0x168DB0C VA: 0x168DB0C
	public void LoadNamePack(string nameString, string photoURLString) { }

	// RVA: 0x168DB14 Offset: 0x168DB14 VA: 0x168DB14
	public static bool IsLeagueForDFLLicense(int leagueID) { }

	// RVA: 0x168DB24 Offset: 0x168DB24 VA: 0x168DB24
	public static List<short> GetTopRatedClubsForLeague(int leagueId, int count) { }

	// RVA: 0x168DDA4 Offset: 0x168DDA4 VA: 0x168DDA4
	public static LeagueData GetLeague(int division, int associd, bool inclUnplayable = False) { }

	// RVA: 0x168E0CC Offset: 0x168E0CC VA: 0x168E0CC
	public static LeagueData GetLeague(int leagueId) { }

	// RVA: 0x168E184 Offset: 0x168E184 VA: 0x168E184
	public static short GetDivision(int leagueID) { }

	// RVA: 0x168E244 Offset: 0x168E244 VA: 0x168E244
	public static int GetAssocID(int leagueID) { }

	// RVA: 0x168E338 Offset: 0x168E338 VA: 0x168E338
	public static LeagueData GetLeagueData(int leagueId) { }

	// RVA: 0x168E440 Offset: 0x168E440 VA: 0x168E440
	public static List<LeagueData> GetAllPlayableAndUnplayableLeagueData() { }

	// RVA: 0x168E688 Offset: 0x168E688 VA: 0x168E688
	public static string GetLastWinnerClubName(int leagueID) { }

	// RVA: 0x168E738 Offset: 0x168E738 VA: 0x168E738
	public static int GetLastWinnerClubID(int leagueID) { }

	// RVA: 0x168E7E4 Offset: 0x168E7E4 VA: 0x168E7E4
	public bool IsLeagueValidTransferPartner(short leagueId) { }

	// RVA: 0x168E904 Offset: 0x168E904 VA: 0x168E904
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39CE8 Offset: 0xE39CE8 VA: 0xE39CE8
[Serializable]

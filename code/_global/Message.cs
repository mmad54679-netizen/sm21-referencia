// namespace: (global)
// kind: class
// source: dump.cs lines 507989-508053

public class Message // TypeDefIndex: 9857
{
	// Fields
	public DateTime Date; // 0x10
	public MessageID TemplateID; // 0x18
	public int Type; // 0x1C
	public MessageSubType SubType; // 0x20
	public string title; // 0x28
	public string Text; // 0x30
	public bool Read; // 0x38
	public bool HasResponses; // 0x39
	public List<MessageResponse> MessageResponses; // 0x40
	public ResponseEffectID HighlightedResponse; // 0x48
	public ResponseEffectID SelectedResponse; // 0x4C
	public string SponsorName; // 0x50
	public int SponsorID; // 0x58
	public List<ButtonInfo> ButtonTypes; // 0x60
	public bool IsFullMatch; // 0x68
	public int MessageID; // 0x6C
	public PlayerMessage Player; // 0x70
	public List<PlayerMessage> Players; // 0x78
	public ClubMessage Club; // 0x80
	public MatchMessage Match; // 0x88
	public List<MatchMessage> Matches; // 0x90

	// Methods

	// RVA: 0x136A63C Offset: 0x136A63C VA: 0x136A63C
	public void SetClub(ClubMessage club) { }

	// RVA: 0x136A644 Offset: 0x136A644 VA: 0x136A644
	public ClubMessage GetClub() { }

	// RVA: 0x136A64C Offset: 0x136A64C VA: 0x136A64C
	public void SetPlayer(PlayerMessage player) { }

	// RVA: 0x136A654 Offset: 0x136A654 VA: 0x136A654
	public PlayerMessage GetPlayer() { }

	// RVA: 0x136A65C Offset: 0x136A65C VA: 0x136A65C
	public void SetPlayers(List<PlayerMessage> players) { }

	// RVA: 0x136A664 Offset: 0x136A664 VA: 0x136A664
	public List<PlayerMessage> GetPlayers() { }

	// RVA: 0x136A66C Offset: 0x136A66C VA: 0x136A66C
	public void SetMatch(MatchMessage match) { }

	// RVA: 0x136A674 Offset: 0x136A674 VA: 0x136A674
	public MatchMessage GetMatch() { }

	// RVA: 0x136A67C Offset: 0x136A67C VA: 0x136A67C
	public void SetMatches(List<MatchMessage> matches) { }

	// RVA: 0x136A684 Offset: 0x136A684 VA: 0x136A684
	public List<MatchMessage> GetMatches() { }

	// RVA: 0x136A68C Offset: 0x136A68C VA: 0x136A68C
	public void RemoveInvalidResponses(List<ResponseEffectID> validResponses) { }

	// RVA: 0x136A778 Offset: 0x136A778 VA: 0x136A778
	public void .ctor() { }
}

// Namespace: 

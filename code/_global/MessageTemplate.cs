// namespace: (global)
// kind: class
// source: dump.cs lines 507881-507907

public class MessageTemplate // TypeDefIndex: 9851
{
	// Fields
	public string TemplateID; // 0x10
	public int Type; // 0x18
	public MessageSubType SubType; // 0x1C
	public List<TextStringDictionary> TitleStrings; // 0x20
	public List<TextStringDictionary> TextStrings; // 0x28
	public bool HasResponses; // 0x30
	public List<MessageResponse> Responses; // 0x38
	public bool HasSponsor; // 0x40
	public int SponsorID; // 0x44
	public List<ButtonInfo> ButtonTypes; // 0x48
	public int StringToUse; // 0x50

	// Methods

	// RVA: 0x1668100 Offset: 0x1668100 VA: 0x1668100
	public MessageTemplate DeepCopy() { }

	// RVA: 0x1668490 Offset: 0x1668490 VA: 0x1668490
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A458 Offset: 0xE3A458 VA: 0xE3A458
[Serializable]

// namespace: System.Configuration
// kind: class
// source: dump.cs lines 170277-170295

public abstract class ConfigurationSection : ConfigurationElement // TypeDefIndex: 1608
{
	// Methods

	// RVA: 0x2BD08D4 Offset: 0x2BD08D4 VA: 0x2BD08D4 Slot: 8
	protected internal virtual void DeserializeSection(XmlReader reader) { }

	// RVA: 0x2BD0914 Offset: 0x2BD0914 VA: 0x2BD0914 Slot: 5
	protected internal override bool IsModified() { }

	// RVA: 0x2BD0954 Offset: 0x2BD0954 VA: 0x2BD0954 Slot: 7
	protected internal override void ResetModified() { }

	// RVA: 0x2BD0994 Offset: 0x2BD0994 VA: 0x2BD0994 Slot: 9
	protected internal virtual string SerializeSection(ConfigurationElement parentElement, string name, ConfigurationSaveMode saveMode) { }
}

// Namespace: System.Configuration
[DefaultMemberAttribute] // RVA: 0xD9CD98 Offset: 0xD9CD98 VA: 0xD9CD98

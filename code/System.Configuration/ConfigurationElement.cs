// namespace: System.Configuration
// kind: class
// source: dump.cs lines 170296-170317

public abstract class ConfigurationElement // TypeDefIndex: 1609
{
	// Properties
	protected internal virtual ConfigurationPropertyCollection Properties { get; }

	// Methods

	// RVA: 0x2BD07D4 Offset: 0x2BD07D4 VA: 0x2BD07D4 Slot: 4
	protected internal virtual ConfigurationPropertyCollection get_Properties() { }

	// RVA: 0x2BD0814 Offset: 0x2BD0814 VA: 0x2BD0814 Slot: 5
	protected internal virtual bool IsModified() { }

	// RVA: 0x2BD0854 Offset: 0x2BD0854 VA: 0x2BD0854 Slot: 6
	protected internal virtual void Reset(ConfigurationElement parentElement) { }

	// RVA: 0x2BD0894 Offset: 0x2BD0894 VA: 0x2BD0894 Slot: 7
	protected internal virtual void ResetModified() { }
}

// Namespace: System.Configuration
[DebuggerDisplayAttribute] // RVA: 0xD9CDD0 Offset: 0xD9CDD0 VA: 0xD9CDD0

// namespace: (global)
// kind: class
// source: dump.cs lines 441059-441121

public abstract class ConsoleCommand // TypeDefIndex: 8407
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE3D9F0 Offset: 0xE3D9F0 VA: 0xE3D9F0
	private string <command>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE3DA00 Offset: 0xE3DA00 VA: 0xE3DA00
	private string[] <AbstractedCommands>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE3DA10 Offset: 0xE3DA10 VA: 0xE3DA10
	private string <help>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE3DA20 Offset: 0xE3DA20 VA: 0xE3DA20
	private bool <displayInHelp>k__BackingField; // 0x28

	// Properties
	public string command { get; set; }
	public string[] AbstractedCommands { get; set; }
	public string help { get; set; }
	public bool displayInHelp { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE4C3B4 Offset: 0xE4C3B4 VA: 0xE4C3B4
	// RVA: 0x11FD084 Offset: 0x11FD084 VA: 0x11FD084
	public string get_command() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C3C4 Offset: 0xE4C3C4 VA: 0xE4C3C4
	// RVA: 0x11FD08C Offset: 0x11FD08C VA: 0x11FD08C
	protected void set_command(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C3D4 Offset: 0xE4C3D4 VA: 0xE4C3D4
	// RVA: 0x11FD094 Offset: 0x11FD094 VA: 0x11FD094
	public string[] get_AbstractedCommands() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C3E4 Offset: 0xE4C3E4 VA: 0xE4C3E4
	// RVA: 0x11FD09C Offset: 0x11FD09C VA: 0x11FD09C
	private void set_AbstractedCommands(string[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C3F4 Offset: 0xE4C3F4 VA: 0xE4C3F4
	// RVA: 0x11FD0A4 Offset: 0x11FD0A4 VA: 0x11FD0A4
	public string get_help() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C404 Offset: 0xE4C404 VA: 0xE4C404
	// RVA: 0x11FD0AC Offset: 0x11FD0AC VA: 0x11FD0AC
	protected void set_help(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C414 Offset: 0xE4C414 VA: 0xE4C414
	// RVA: 0x11FD0B4 Offset: 0x11FD0B4 VA: 0x11FD0B4
	public bool get_displayInHelp() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C424 Offset: 0xE4C424 VA: 0xE4C424
	// RVA: 0x11FD0BC Offset: 0x11FD0BC VA: 0x11FD0BC
	protected void set_displayInHelp(bool value) { }

	// RVA: 0x11FD0C8 Offset: 0x11FD0C8 VA: 0x11FD0C8
	public void .ctor(string command, string help, bool displayinhelp, string[] AbstractedCommands) { }

	// RVA: 0x11FD11C Offset: 0x11FD11C VA: 0x11FD11C Slot: 4
	public virtual void ExecuteCommand(Console console, string[] args) { }

	// RVA: 0x11FD1BC Offset: 0x11FD1BC VA: 0x11FD1BC Slot: 5
	public virtual void HelpCommand(Console console) { }
}

// Namespace: 

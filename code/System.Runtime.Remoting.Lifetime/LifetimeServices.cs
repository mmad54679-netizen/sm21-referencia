// namespace: System.Runtime.Remoting.Lifetime
// kind: class
// source: dump.cs lines 91956-92005

public sealed class LifetimeServices // TypeDefIndex: 1211
{
	// Fields
	private static TimeSpan _leaseManagerPollTime; // 0x0
	private static TimeSpan _leaseTime; // 0x8
	private static TimeSpan _renewOnCallTime; // 0x10
	private static TimeSpan _sponsorshipTimeout; // 0x18
	private static LeaseManager _leaseManager; // 0x20

	// Properties
	public static TimeSpan LeaseManagerPollTime { get; set; }
	public static TimeSpan LeaseTime { get; set; }
	public static TimeSpan RenewOnCallTime { get; set; }
	public static TimeSpan SponsorshipTimeout { get; set; }

	// Methods

	// RVA: 0x1A063A0 Offset: 0x1A063A0 VA: 0x1A063A0
	private static void .cctor() { }

	// RVA: 0x1A06494 Offset: 0x1A06494 VA: 0x1A06494
	public static TimeSpan get_LeaseManagerPollTime() { }

	// RVA: 0x1A015CC Offset: 0x1A015CC VA: 0x1A015CC
	public static void set_LeaseManagerPollTime(TimeSpan value) { }

	// RVA: 0x1A064FC Offset: 0x1A064FC VA: 0x1A064FC
	public static TimeSpan get_LeaseTime() { }

	// RVA: 0x1A06564 Offset: 0x1A06564 VA: 0x1A06564
	public static void set_LeaseTime(TimeSpan value) { }

	// RVA: 0x1A065D0 Offset: 0x1A065D0 VA: 0x1A065D0
	public static TimeSpan get_RenewOnCallTime() { }

	// RVA: 0x1A06638 Offset: 0x1A06638 VA: 0x1A06638
	public static void set_RenewOnCallTime(TimeSpan value) { }

	// RVA: 0x1A066A4 Offset: 0x1A066A4 VA: 0x1A066A4
	public static TimeSpan get_SponsorshipTimeout() { }

	// RVA: 0x1A0670C Offset: 0x1A0670C VA: 0x1A0670C
	public static void set_SponsorshipTimeout(TimeSpan value) { }

	// RVA: 0x1A06778 Offset: 0x1A06778 VA: 0x1A06778
	internal static void TrackLifetime(ServerIdentity identity) { }
}

// Namespace: System.Runtime.Remoting.Contexts
[ComVisibleAttribute] // RVA: 0xD91DE8 Offset: 0xD91DE8 VA: 0xD91DE8

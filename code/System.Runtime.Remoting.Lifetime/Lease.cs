// namespace: System.Runtime.Remoting.Lifetime
// kind: class
// source: dump.cs lines 91823-91873

internal class Lease : MarshalByRefObject, ILease // TypeDefIndex: 1206
{
	// Fields
	private DateTime _leaseExpireTime; // 0x18
	private LeaseState _currentState; // 0x20
	private TimeSpan _initialLeaseTime; // 0x28
	private TimeSpan _renewOnCallTime; // 0x30
	private TimeSpan _sponsorshipTimeout; // 0x38
	private ArrayList _sponsors; // 0x40
	private Queue _renewingSponsors; // 0x48
	private Lease.RenewalDelegate _renewalDelegate; // 0x50

	// Properties
	public TimeSpan CurrentLeaseTime { get; }
	public LeaseState CurrentState { get; }
	public TimeSpan RenewOnCallTime { get; }

	// Methods

	// RVA: 0x1A04C58 Offset: 0x1A04C58 VA: 0x1A04C58
	public void .ctor() { }

	// RVA: 0x1A04DF0 Offset: 0x1A04DF0 VA: 0x1A04DF0 Slot: 6
	public TimeSpan get_CurrentLeaseTime() { }

	// RVA: 0x1A04E68 Offset: 0x1A04E68 VA: 0x1A04E68 Slot: 7
	public LeaseState get_CurrentState() { }

	// RVA: 0x1A04E70 Offset: 0x1A04E70 VA: 0x1A04E70
	public void Activate() { }

	// RVA: 0x1A04E7C Offset: 0x1A04E7C VA: 0x1A04E7C Slot: 8
	public TimeSpan get_RenewOnCallTime() { }

	// RVA: 0x1A04E84 Offset: 0x1A04E84 VA: 0x1A04E84 Slot: 9
	public TimeSpan Renew(TimeSpan renewalTime) { }

	// RVA: 0x1A04F20 Offset: 0x1A04F20 VA: 0x1A04F20 Slot: 10
	public void Unregister(ISponsor obj) { }

	// RVA: 0x1A05030 Offset: 0x1A05030 VA: 0x1A05030
	internal void UpdateState() { }

	// RVA: 0x1A0517C Offset: 0x1A0517C VA: 0x1A0517C
	private void CheckNextSponsor() { }

	// RVA: 0x1A053E0 Offset: 0x1A053E0 VA: 0x1A053E0
	private void ProcessSponsorResponse(object state, bool timedOut) { }
}

// Namespace: 

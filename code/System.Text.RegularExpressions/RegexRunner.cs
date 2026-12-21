// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 213132-213234

public abstract class RegexRunner // TypeDefIndex: 2618
{
	// Fields
	protected internal int runtextbeg; // 0x10
	protected internal int runtextend; // 0x14
	protected internal int runtextstart; // 0x18
	protected internal string runtext; // 0x20
	protected internal int runtextpos; // 0x28
	protected internal int[] runtrack; // 0x30
	protected internal int runtrackpos; // 0x38
	protected internal int[] runstack; // 0x40
	protected internal int runstackpos; // 0x48
	protected internal int[] runcrawl; // 0x50
	protected internal int runcrawlpos; // 0x58
	protected internal int runtrackcount; // 0x5C
	protected internal Match runmatch; // 0x60
	protected internal Regex runregex; // 0x68
	private int timeout; // 0x70
	private bool ignoreTimeout; // 0x74
	private int timeoutOccursAt; // 0x78
	private const int TimeoutCheckFrequency = 1000;
	private int timeoutChecksToSkip; // 0x7C

	// Methods

	// RVA: 0x261D728 Offset: 0x261D728 VA: 0x261D728
	protected internal void .ctor() { }

	// RVA: 0x261D730 Offset: 0x261D730 VA: 0x261D730
	protected internal Match Scan(Regex regex, string text, int textbeg, int textend, int textstart, int prevlen, bool quick, TimeSpan timeout) { }

	// RVA: 0x261DA74 Offset: 0x261DA74 VA: 0x261DA74
	private void StartTimeoutWatch() { }

	// RVA: 0x261DAB8 Offset: 0x261DAB8 VA: 0x261DAB8
	protected void CheckTimeout() { }

	// RVA: 0x261DCFC Offset: 0x261DCFC VA: 0x261DCFC
	private void DoCheckTimeout() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void Go();

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract bool FindFirstChar();

	// RVA: -1 Offset: -1 Slot: 6
	protected abstract void InitTrackCount();

	// RVA: 0x261DAE0 Offset: 0x261DAE0 VA: 0x261DAE0
	private void InitMatch() { }

	// RVA: 0x261DCAC Offset: 0x261DCAC VA: 0x261DCAC
	private Match TidyMatch(bool quick) { }

	// RVA: 0x261DDEC Offset: 0x261DDEC VA: 0x261DDEC
	protected void EnsureStorage() { }

	// RVA: 0x261DF94 Offset: 0x261DF94 VA: 0x261DF94
	protected bool IsBoundary(int index, int startpos, int endpos) { }

	// RVA: 0x261E0B4 Offset: 0x261E0B4 VA: 0x261E0B4
	protected bool IsECMABoundary(int index, int startpos, int endpos) { }

	// RVA: 0x261DEEC Offset: 0x261DEEC VA: 0x261DEEC
	protected void DoubleTrack() { }

	// RVA: 0x261DE44 Offset: 0x261DE44 VA: 0x261DE44
	protected void DoubleStack() { }

	// RVA: 0x261E1D4 Offset: 0x261E1D4 VA: 0x261E1D4
	protected void DoubleCrawl() { }

	// RVA: 0x261E27C Offset: 0x261E27C VA: 0x261E27C
	protected void Crawl(int i) { }

	// RVA: 0x261E2E4 Offset: 0x261E2E4 VA: 0x261E2E4
	protected int Popcrawl() { }

	// RVA: 0x261E32C Offset: 0x261E32C VA: 0x261E32C
	protected int Crawlpos() { }

	// RVA: 0x261E350 Offset: 0x261E350 VA: 0x261E350
	protected void Capture(int capnum, int start, int end) { }

	// RVA: 0x261E3BC Offset: 0x261E3BC VA: 0x261E3BC
	protected void TransferCapture(int capnum, int uncapnum, int start, int end) { }

	// RVA: 0x261E520 Offset: 0x261E520 VA: 0x261E520
	protected void Uncapture() { }

	// RVA: 0x261E55C Offset: 0x261E55C VA: 0x261E55C
	protected bool IsMatched(int cap) { }

	// RVA: 0x261E4E0 Offset: 0x261E4E0 VA: 0x261E4E0
	protected int MatchIndex(int cap) { }

	// RVA: 0x261E500 Offset: 0x261E500 VA: 0x261E500
	protected int MatchLength(int cap) { }
}

// Namespace: System.Text.RegularExpressions
[EditorBrowsableAttribute] // RVA: 0xDA2F0C Offset: 0xDA2F0C VA: 0xDA2F0C

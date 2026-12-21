import json, os
d = json.load(open("/downloads/sm21/dump/script.json"))
methods = d["ScriptMethod"]
by = {}
for m in methods:
    n = m.get("Name", "")
    if "$$" in n:
        by.setdefault(n.split("$$")[0], []).append((m["Address"], n))

groups = {
 "match_engine": ["cSoccerEngine", "EngineQuick", "engineStates", "cTactics", "Tactics", "TacticInfo", "LiveMatchTacticTeamInfo"],
 "squad_market": ["Club", "Player", "ContractInfo", "Transfer", "TransferBid", "Scout", "YouthManager", "ClubTransfersScreen"],
 "finance_board": ["FinancesScreen", "BoardScreen", "FinanceOverview", "LeagueFinances", "ClubConfidence"],
}
outdir = "/downloads/sm21/ghidra_picks"
for g, cls in groups.items():
    picks = []
    for c in cls:
        picks += sorted(by.get(c, []))
    with open(os.path.join(outdir, f"{g}.txt"), "w") as f:
        for a, n in picks:
            f.write(f"0x{a:x} {n}\n")
    print(g, len(picks))

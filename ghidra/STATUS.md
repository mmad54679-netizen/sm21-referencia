# حالة تفكيك الكود بـGhidra

- إجمالي الدوال في المكتبة: **130,180** في **15,053** كلاس
- الدوال الفريدة اللي اتفتحت: **621**
- دوال فشلت: **20** (متعلّمة في الملفات بتعليق)

| الكلاس | اتفتح | فشل | إجمالي الدوال | الملف |
|---|---|---|---|---|
| `Club` | 200 | 1 | 205 | squad_market.c |
| `Fixture` | 88 | 2 | 92 | save_data_core.c |
| `BestTeamAwardRec` | 79 | 0 | 79 | save_data.c |
| `LeagueDataRec` | 47 | 0 | 47 | save_data_core.c |
| `Player` | 41 | 0 | 147 | squad_market.c |
| `BidRec` | 26 | 0 | 26 | save_data_core.c |
| `ClubDataRec` | 24 | 0 | 24 | save_data_core.c |
| `ContractInfoRec` | 24 | 0 | 24 | save_data_core.c |
| `BoardScreen` | 19 | 0 | 20 | finance_board.c |
| `InboxLogRec` | 13 | 0 | 13 | save_data_core.c |
| `Tactics` | 9 | 0 | 9 | tactics.c |
| `cSoccerEngine` | 9 | 0 | 9 | match_engine.c |
| `CareerItemRec` | 6 | 1 | 37 | save_data.c |
| `BestTeamAwardTbl` | 6 | 0 | 6 | save_data.c |
| `FinanceOverview` | 5 | 10 | 19 | finance_board.c |
| `BidTbl` | 5 | 0 | 5 | save_data_core.c |
| `ContractInfoTbl` | 5 | 0 | 5 | save_data_core.c |
| `ClubDataTbl` | 4 | 0 | 4 | save_data_core.c |
| `LeagueDataTbl` | 4 | 0 | 4 | save_data_core.c |
| `InboxLogTbl` | 3 | 0 | 3 | save_data_core.c |
| `LiveMatchTacticTeamInfo` | 1 | 0 | 1 | tactics.c |
| `cTactics` | 1 | 0 | 2 | tactics.c |
| `EngineQuick` | 1 | 6 | 9 | match_engine.c |
| `TacticInfo` | 1 | 0 | 1 | tactics.c |

## لسه ما اتفتحش
- **15,029 كلاس** فيهم **129,389 دالة** — منها كل شاشات الواجهة والبانلات.

## إزاي نكمل
```bash
bash run_pick.sh <picks.txt> <out.c> <budgetSeconds>
```
السكربت بيكمّل من `<picks.txt>.todo` تلقائيًا.
# حالة تفكيك الكود بـGhidra

- إجمالي الدوال في المكتبة: **130,180** في **15,053** كلاس
- الدوال الفريدة اللي اتفتحت: **275**
- دوال فشلت: **17** (متعلّمة في الملفات بتعليق)

| الكلاس | اتفتح | فشل | إجمالي الدوال | الملف |
|---|---|---|---|---|
| `Club` | 200 | 1 | 205 | squad_market.c |
| `Player` | 41 | 0 | 147 | squad_market.c |
| `BoardScreen` | 19 | 0 | 20 | finance_board.c |
| `cSoccerEngine` | 9 | 0 | 9 | match_engine.c |
| `FinanceOverview` | 5 | 10 | 19 | finance_board.c |
| `EngineQuick` | 1 | 6 | 9 | match_engine.c |

## لسه ما اتفتحش
- **15,047 كلاس** فيهم **129,771 دالة** — منها كل شاشات الواجهة والبانلات.

## إزاي نكمل
```bash
bash run_pick.sh <picks.txt> <out.c> <budgetSeconds>
```
السكربت بيكمّل من `<picks.txt>.todo` تلقائيًا.
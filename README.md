# Soccer Manager 2021 — مرجع مقروء (كود + ملفات + بيانات)

فكّكنا لعبة **Soccer Manager 2021** (الحزمة `com.soccermanagerltd.soccermanager2021`، نسخة 2.1.1)
ونظّمنا اللي طلع منها في شجرة تقدر تقرا منها. كل حاجة هنا **من ملفات اللعبة نفسها**،
مفيش حاجة من عندنا ومفيش بناء ولا تطبيق.

## 1. الكود — `code/`
`dump.cs` الأصلي (582,944 سطر) متقسّم **ملف لكل نوع** (class/struct/enum/interface)،
مترتّب بمجلدات حسب مساحة الأسماء:

```
code/
  _global/            ← كلاسّات اللعبة نفسها (معظمها هنا: cSoccerEngine, Tactics, Club, Player ...)
  UnityEngine/
  UnityEngine.UI/
  TMPro/
  System.*/ ...
  Obi/  ChartAndGraph/  RootMotion.FinalIK/  SQLite4Unity3d/  EasyAlphabetArabic/  MoodkieSecurity/
```

- عدد الأنواع: **11,805** — منها **4,183** من كود اللعبة نفسه
- كل ملف فيه: مساحة الاسم، النوع، الحقول بعناوينها (offsets)، والدوال بعناوينها (RVA)
- **مش فيه أجسام الدوال** — دي طبيعة IL2CPP: الكود مترجم لـARM. الأجسام في `libil2cpp.so`،
  وتتقري بـGhidra لو احتجنا

## 2. الفهرس — `INDEX.md` و `index.json`
مدخل سريع: الشاشات والبانلات (748 نوع فيه Screen/Panel/Modal/Container)،
والأنظمة مصنّفة: محرك الماتش، الفريق واللاعبين، السوق والانتقالات، المالية والإدارة،
البيانات والحفظ، الواجهة والترجمة، الإعلانات والدفع.

## 3. البيانات — `data/`
| المجلد | إيه جوّاه |
|---|---|
| `translations/` | **13 لغة** كل واحدة ملف JSON مفتاح→نص. العربي `Translation_File_ar_EG.json` فيه **3,923 مفتاح كامل** (صفر ناقص) |
| `names/SoccerWiki_2020-07-17.json` | قاعدة اللاعبين والأندية اللي جوّه اللعبة: **78,983 لاعب · 5,551 نادي** |
| `database/SM21_StaticData.db` | قاعدة SQLite بتاعة اللعبة، ومعاها كل جدول كـCSV: **1,148 نادي · 989 تصميم ملعب · 203 جدول كأس · 72 جدول دوري · 66 نافذة انتقالات · 104 ستايل طقم** |
| `strings/stringliterals.json` | **25,165 نص** من الكود (رسائل، تعليقات الماتش، أسماء عناصر الواجهة) |
| `strings/ui_object_paths.txt` | **3,715 مسار** لعناصر الواجهة (`ScreenContainer/BottomPanel/SquadContainer/...`) — خريطة الواجهة |
| `names/DataFile-2019-03.txt` | ملف الدول والجغرافيا اللي جوّه اللعبة |

## 4. الأصول — `unity/`
طلعت بـ**AssetRipper 2.0** (نسخة Linux) على دفعات لأن الجهاز بيحدد عدد الملفات المفتوحة بـ1024.
الناتج مشروع Unity مفتوح: **7,075 ملف / 402 ميجا**
- `ExportedProject/Assets/GameObject/` — 18 prefab (شاشات ومكوّنات: `PitchPlayer`, `Toast`, `Desktop` ...)
- `ExportedProject/Assets/` — 1,514 ملف asset، 321 أنيميشن، 57 صورة PNG، 45 مادة، 15 صوت، 10 أنيميتر، 4 شيدر
- `AuxiliaryFiles/` — ملفات مساعدة
- قائمة الملفات كاملة في `unity/MANIFEST.txt`

**اللي لسه ناقص في الأصول:** اللعبة مخزّنة الأصول الكبيرة في ملفات مقسومة (`levelN.splitM`)،
والـPNG اللي طلع 57 بس — يعني معظم الأطالس (الصور الكبيرة للواجهة) لسه محتاجة تشغيل
AssetRipper على جهاز مفتوح الحدود (8 جيجا رام + حد ملفات عالي) عشان تطلع كاملة.

## 5. اللي مش موجود هنا
- `libil2cpp.so` (63 ميجا) و`global-metadata.dat` — موجودين عندنا، مش مرفوعين عشان الحجم
- `il2cpp.h` (41 ميجا) و`script.json` (56 ميجا) — موجودين، للاستخدام مع Ghidra
- أجسام الدوال بالـC# — مستحيلة من غير Ghidra (طبيعة IL2CPP)

## 6. إزاي نعيد التوليد
```bash
# الكود
Il2CppDumper libil2cpp.so global-metadata.dat out/     # ← dump.cs
python3 split_dump.py                                  # ← code/ + INDEX.md

# الأصول (على دفعات)
AssetRipper.GUI.Free --headless --port 18880
curl -X POST -d "Path=<folder>" http://127.0.0.1:18880/LoadFolder
curl -X POST -d "Path=<out>"    http://127.0.0.1:18880/Export/UnityProject
```



## 8. طبقة الكود الحقيقي — `src/` و `ghidra/`

### `src/` — C# من Cpp2IL (1,970 ملف)
Cpp2IL 2022.1 (على .NET 8) قرا `libil2cpp.so` + الميتاداتا وطلّع **83 DLL** فيهم `Assembly-CSharp.dll`،
وفكّكناهم بـ`ilspycmd 8.2` لـ **1,970 ملف .cs**.
**النتيجة الصريحة:** الملفات فيها **الأنواع والحقول والقيم (enums) والتوقيعات كاملة**،
لكن **أجسام الدوال كلها `throw null`** — يعني Cpp2IL شغّل الـIL recovery ورجع فاضي.
الدليل: 1,710 ملف من 1,970 فيهم `throw null`، ومفيش ولا جسم دالة حقيقي.
السبب: البناء IL2CPP من غير أي بيانات تصحيح، والـrecovery محتاج تحليل تعليمات على ARM64
مش بينجح على النسخة دي. الحاجة اللي كسبناها من `src/` إنها **C# نضيف** (أسماء وأقسام ووراثة)
أسهل في القراءة من `dump.cs`.

### `ghidra/` — أجسام الدوال بالـC
الطريق اللي بيشتغل فعلاً: **Ghidra 12.2 + JDK 25** على `libil2cpp.so` مباشرة.
- `core_methods.c` — **135 دالة** من كلاسّات اللعبة الأساسية (`cSoccerEngine`, `Tactics`, `Club` ...)
  **28,661 سطر C** مفكوكة من الـARM64، كل دالة معلَّمة باسمها الأصلي وعنوانها
- الأسماء والعناوين جاية من `script.json` بتاع Il2CppDumper (130,180 دالة)
- ده بيدّي **المنطق الحقيقي** (شروط، حلقات، حسابات) — مش C# بس مقروء
- السكربت `ghidra_scripts/DecompilePicks.java` بياخد أي قايمة دوال ويفكها، فالتوسّع سهل

## 7. ملاحظات تقنية اتأكدنا منها
- المحرك: **Unity 2019.4.17f1** · **IL2CPP** · metadata v24 · arm64-v8a
- الأصول كلها جوّه الـAPK نفسه (مفيش باكات منفصلة زي النسخ الأحدث)
- الترجمة نظامها: ملف `Translation_File_<locale>` + كلاس `Translation` فيه قايمة `RTLlanguages`
  + مكوّنات تشكيل عربي (`Arabic_TMPro_UI`, `Arabic_UGUI`, `Arabic_TextMesh`, `EasyAlphabetArabic`)
- الحفظ: **Easy Save 2** (لكل كلاس نوع حفظ خاص)
- السيرفرات اللي اللعبة بتكلمها: `api.soccermanager2021.com` · `datapacks.smstatic.com` ·
  `api.footballdatapacks.com` · `cdn.soccerwiki.org`

## الخصوصية شرط، مش تفضيل

المادة اللي في الريبو ده مشتقة من تطبيق تجاري: **Soccer Manager 2021**
(`com.soccermanagerltd.soccermanager2021`، نسخة 2.1.1). عشان كده:

- الريبو **لازم يفضل private**. ده مش اختيار ولا تفضيل، ده **شرط** لوجود الريبو.
- ممنوع نشر أي جزء منه، ولا نقله لريبو تاني، إلا بنفس الشرط.
- لو الريبو بقى public لأي سبب، يترجع private فورًا ويتسجل الوقت. حصل ده مرة،
  والمرة اللي بعده لازم تكون قبل ما حد يشوف.

نفس الشرط ينطبق على `ma3-referencia` (مادة مشتقة من Modern Age 3) و`almudir`
(APK بتاعنا، مش مشتق، بس لسه private).

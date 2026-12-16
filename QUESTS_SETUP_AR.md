# نظام المهمات – دليل الإعداد

## الملفات
- `QuestManager2D.cs`: يحتفظ بالمهمات وتقدمها ويعلن اكتمالها.
- `QuestStartTrigger2D.cs`: يبدأ مهمة عندما يدخل اللاعب منطقة.
- `QuestKillReporter2D.cs`: يرسل تقدمًا عند هزيمة عدو.

## إعداد المشهد
1. أنشئ GameObject باسم QuestManager وأضف إليه QuestManager2D.
2. في قائمة Quests أضف عنصرًا، واضبط:
   - Quest Id: `village_defense`
   - Title: `دافع عن القرية`
   - Description: وصف المهمة.
   - Objective Id: `samurai_defeated`
   - Required Amount: `3`
3. أنشئ منطقة بدء المهمة وأضف BoxCollider2D مع Is Trigger، ثم QuestStartTrigger2D واكتب Quest Id نفسه.
4. أضف QuestKillReporter2D لكل عدو مطلوب هزيمته، واكتب Objective Id نفسه.
5. تأكد أن اللاعب Tag = Player، وأن كل عدو لديه Health.

## مهمات أخرى
أضف عناصر أخرى في قائمة Quests بمعرّفات مختلفة، مثل:
- `village_rescue` – إنقاذ أهل القرية.
- `dragon_boss` – هزيمة تنين.
- `demon_king` – هزيمة ملك الشياطين.

للمهام التي تعتمد على التفاعل أو جمع غرض، استدعِ:
`QuestManager2D.Instance.AddProgress("objective_id", 1);`
من سكريبت التفاعل أو الجمع عند نجاح الفعل.

## حدود النسخة الحالية
التقدم محفوظ في الذاكرة أثناء تشغيل المشهد فقط، ولا توجد بعد واجهة مهمات مرئية أو مكافآت تلقائية أو حفظ دائم للمهمات. اختبر الأحداث داخل Unity قبل بناء نسخة Android.

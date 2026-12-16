# دليل الممالك والبوابات

أضيفت ثلاثة سكريبتات لبناء انتقال بين الممالك وجمع أختام تفتح البوابات.

## 1) إعداد مشاهد الممالك
أنشئ مشاهد Unity بأسماء مثل:
- `SamuraiKingdom`
- `DragonLand`
- `DemonKingdom`

أضف كل مشهد إلى قائمة Build Settings أو Build Profiles في Unity. اسم المشهد في خانة Destination Scene يجب أن يطابق الاسم حرفيًا.

## 2) بوابة الانتقال
1. أنشئ GameObject للبوابة.
2. أضف BoxCollider2D واجعل Is Trigger مفعّلًا.
3. أضف WorldGate2D.
4. اكتب اسم المشهد المقصود في Destination Scene.
5. حدد Required Seals. اجعلها صفرًا إذا كانت البوابة مفتوحة من البداية.

## 3) ختم المملكة
1. أنشئ GameObject للختم وضع له SpriteRenderer.
2. أضف CircleCollider2D واجعل Is Trigger مفعّلًا.
3. أضف WorldSeal2D وحدد Seal Value.
4. يجب أن يكون اللاعب Tag = Player ومعه Collider2D.

## 4) التقدم
عدد الأختام يُحفظ على الجهاز باستخدام PlayerPrefs، ويبقى بعد إغلاق اللعبة على نفس الجهاز. لمسح التقدم استدعِ `WorldProgress2D.ResetProgress()` من كود اختبار.

## تنبيه
هذه أنظمة برمجية أولية. يلزم إنشاء مشاهد الممالك ورسوماتها داخل Unity وإضافتها إلى إعدادات البناء، ثم اختبار الانتقال على Android. لا يوجد APK جاهز حتى الآن.

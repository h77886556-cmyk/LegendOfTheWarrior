# LEGEND OF THE WARRIOR — Prototype V3

حزمة سكريبتات بداية للعبة قتال 2D باستخدام Unity.

## ملاحظات مهمة
- هذه الحزمة ليست مشروع Unity كاملاً ولا تحتوي على رسوم أو مشاهد أو APK.
- أنشئ مشروع Unity 2D ثم انسخ ملفات C# إلى مجلد Assets/Scripts.
- أضف Rigidbody2D وCollider2D للشخصيات، واضبط طبقات الأرض والأعداء.
- اربط مراجع اللاعب والعدو والكاميرا وواجهة الصحة من Inspector.
- أزرار الهاتف تحتاج ربط دوال MobileInputBridge بأحداث واجهة Unity UI.

## الملفات
PlayerController2D, Health, EnemyAI2D, EnemyCombat2D, MobileInputBridge,
CameraFollow2D, GameManager2D, EnemyWaveSpawner2D, HealthBarUI,
EnemyHealthBarFollow, CombatFeedback2D.

## الاحترام البصري
يمكن تقديم الشخصية التاريخية برمز بصري محترم مثل silhouette أو خوذة/راية دون تصوير الوجه.

# متجر الأسلحة والدروع

## الملفات
- `WeaponShop2D.cs`: شراء الأسلحة وتجهيزها وحفظ الملكية والسلاح المختار.
- تم تحديث `Health.cs` لدعم تقليل الضرر من الدروع.

## إعداد المتجر
1. تأكد من وجود `GoldWallet2D` في المشهد.
2. أنشئ GameObject باسم WeaponShop وأضف `WeaponShop2D`.
3. اربط Player Combat بمكوّن `EnemyCombat2D` على اللاعب، وPlayer Health بمكوّن `Health`.
4. في Weapons أضف عناصر بهذه الأمثلة:
   - weaponId: `iron_sword`, displayName: `Iron Sword`, price: 0, damage: 20
   - weaponId: `flame_sword`, displayName: `Flame Sword`, price: 150, damage: 35
   - weaponId: `dragon_sword`, displayName: `Dragon Sword`, price: 400, damage: 60
5. السلاح المجاني يُعتبر مملوكًا تلقائيًا. استخدم الدوال من أزرار واجهة Unity UI:
   - `BuyWeapon("flame_sword")`
   - `EquipWeapon("dragon_sword")`
   - `BuyArmorUpgrade()`

## الدروع
القيمة الافتراضية لتقليل الضرر 10% لكل مستوى. السعر يبدأ من 100 ذهب ويزيد 75 ذهبًا لكل ترقية. يمكن تعديلها من Inspector.

## تنبيه
هذا يضيف منطق المتجر والحفظ، لكنه لا ينشئ واجهة متجر مرئية تلقائيًا بعد. اربط الدوال بأزرار UI في المشهد، واختبر الشراء وتجهيز السلاح والدرع داخل Unity. لا يوجد APK جاهز بعد.

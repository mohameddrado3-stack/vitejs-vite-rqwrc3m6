# THE SHADE — إعادة بناء اللعبة

**المحرك المستهدف:** Unity 6.7 LTS (6000.7) + URP 17.7.0 + C#، والهدف الأساسي Android.

## حالة النقل الحالية

فرع التطوير `unity-foundation` يحتوي على أساس Unity منفصل داخل مجلد `UnityProject`: حركة منظور ثالث، كاميرا، تحكم لمس متعدد، حساسات ظل، وحدة ضبط ضوء، تسلسل لغز يفتح البوابة، ومُنشئ لمنطقة Drowned Observatory.

كود Unity Editor مهيأ لإنشاء مشهد البداية وإعداد URP وInput System تلقائيًا عند فتح المشروع. المنطقة تستخدم حاليًا أطلالًا إجرائية مؤقتة؛ كود ربط Altar Ruins Free موجود، لكن ملفات الحزمة الأصلية لم تُستورد بعد.

**هذا ليس إصدارًا نهائيًا أو APK جاهزًا.** لم يتم تشغيل Unity Editor أو تجميع C# أو اختبار المشهد في Play Mode أو بناء نسخة Android في بيئة العمل الحالية.

## أين توجد نسخة Unity؟

- [فرع Unity Foundation](https://github.com/mohameddrado3-stack/vitejs-vite-rqwrc3m6/tree/unity-foundation)
- [مجلد المشروع](https://github.com/mohameddrado3-stack/vitejs-vite-rqwrc3m6/tree/unity-foundation/UnityProject)
- [Pull Request #1](https://github.com/mohameddrado3-stack/vitejs-vite-rqwrc3m6/pull/1)

الفرع ما زال Draft وغير مدموج؛ لذلك معاينة `main` لا تعرض مشروع Unity الجديد.

## هدف الحجم والجودة

المستهدف التقريبي لنسخة ARM64 Release هو 100 MB. هذا هدف توزيع لمحتوى أصلي كثيف، وليس رقمًا يجب ملؤه. الحجم النهائي لا يُعتمد إلا بعد بناء حقيقي ومراجعة Unity Build Report، مع اختبار ذاكرة الجهاز وأداء GPU. لن نكرر ملفات أو نضيف حشوًا لزيادة الحجم.

## النموذج القديم

المجلد `src/` يحتفظ بنموذج Babylon.js التجريبي فقط. وأي APK قديم مبني منه ليس الإصدار النهائي ولا يُقاس به مستوى الجودة المطلوب.

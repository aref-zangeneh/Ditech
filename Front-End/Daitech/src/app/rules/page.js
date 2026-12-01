import React from "react";

const page = () => {
  return (
    <>
      <div className="lg:flex hidden flex-col gap-10 justify-center items-center my-10 mx-[290px]">
        <div className="rounded-[20px] py-[50px] flex flex-col gap-5 bg-[#F57313] w-full">
          <span className="font-[600] text-[36px] text-[#FFFFFF] text-center leading-[100%]">
            روشنایی دقیق، تصویر بی‌نقص — ما <br />
            دای‌تک هستیم!
          </span>
          <span className="font-[400] text-[13px] text-[#FFFFFF] text-center leading-[30px]">
            این توافق‌نامه تحت قوانین کشور جمهوری اسلامی ایران، قانون تجارت
            الکترونیک و قانون حمایت از حقوق مصرف کننده تنظیم و منعقد گردیده است
            و به
            <br /> معنی توافق کامل کاربر با شرایط استفاده از دای‌تک خواهد بود.
          </span>
        </div>
        <div className="flex flex-col gap-[30px] justify-start items-start w-[983px]">
          {[
            { title: "قوانین سایت" },
            { title: "تأیید نهایی سفارش" },
            { title: "قوانین و مقررات" },
          ].map((section, index) => (
            <div key={index} className="flex flex-col gap-5">
              <span className="text-base font-[600] text-[#292A33] text-right">
                {section.title}
              </span>
              <p className="font-[400] text-[13px] text-[#6F7285] text-right leading-[30px] whitespace-pre-line">
                توافق کامل شما با شرایط مندرج در متن، شرط عضویت و پذیرش شما به
                عنوان عضو و همراه سایت «دای‌تک» (DaiTech) می‌باشد. ورود کاربران
                به سایت دای‌تک هنگام استفاده از پروفایل شخصی، طرح‌های تشویقی،
                مجله خبری، تخفیف‌های ساعتی و سایر خدمات ارائه شده توسط دای‌تک به
                معنای آگاه بودن و پذیرفتن شرایط و قوانین و همچنین نحوه استفاده
                از سرویس‌ها و خدمات دای‌تک است. توجه داشته باشید که ثبت سفارش
                نیز در هر زمان به معنی پذیرفتن کامل کلیه شرایط و قوانین دای‌تک
                از سوی کاربر است. این توافق‌نامه تحت قوانین کشور جمهوری اسلامی
                ایران، قانون تجارت الکترونیک و قانون حمایت از حقوق مصرف کننده
                تنظیم و منعقد گردیده است و به معنی توافق کامل کاربر با شرایط
                استفاده از دای‌تک خواهد بود و جایگزین کلیه توافقات قبلی یا جاری
                محسوب می‌شود. در آینده ممکن است این قوانین تغییر یافته یا به‌روز
                شوند؛ استفاده مستمر شما از سایت به معنای پذیرش هرگونه تغییر است.
              </p>
            </div>
          ))}
          <div className="flex flex-col gap-5">
            <span className="text-base font-[600] text-[#292A33] text-right">
              تعریف مشتری
            </span>
            <p className="font-[400] text-[13px] text-[#6F7285] text-right leading-[30px] whitespace-pre-line">
              هر شخص و سازمانی که در سایت دای‌تک ثبت‌نام کرده و محصولی سفارش دهد
              یا از خدمات سایت و بلاگ استفاده نماید مشتری شناخته می‌شود.
            </p>
          </div>
          <div className="flex flex-col gap-5">
            <span className="text-base font-[600] text-[#292A33] text-right">
              تعریف فروشنده
            </span>
            <p className="font-[400] text-[13px] text-[#6F7285] text-right leading-[30px] whitespace-pre-line">
              محصولاتی که در سایت برای سفارش موجود هستند توسط دای‌تک تهیه و به
              مشتریان عرضه می‌شوند، حال این محصولات می‌تواند متعلق به دای‌تک
              باشند یا محصولاتی باشند که توسط دای‌تک از شرکت‌ها و واردکنندگان
              دیگر تهیه و با گارانتی‌های متفاوت در فروشگاه عرضه شوند؛ تلاش
              دای‌تک بر تهیه محصولات از شرکت‌های رسمی و با گارانتی‌های معتبر است
              تا موردی کاربران سایت را تهدید نکند.
            </p>
          </div>
        </div>
      </div>
      <div className="lg:hidden flex flex-col gap-10 justify-center items-center my-5 mx-[16px]">
        <div className="rounded-[20px] py-[50px] px-[20px] flex flex-col gap-5 bg-[#F57313] w-full">
          <span className="font-[600] text-[24px] text-[#FFFFFF] text-center leading-[100%]">
            روشنایی دقیق، تصویر بی‌نقص — ما دای‌تک هستیم!
          </span>
          <span className="font-[400] text-[13px] text-[#FFFFFF] text-center leading-[30px]">
            این توافق‌نامه تحت قوانین کشور جمهوری اسلامی ایران، قانون تجارت
            الکترونیک و قانون حمایت از حقوق مصرف کننده تنظیم و منعقد گردیده است
            و به معنی توافق کامل کاربر با شرایط استفاده از دای‌تک خواهد بود.
          </span>
        </div>
        <div className="flex flex-col gap-[30px] justify-start items-start w-[380px] px-[30px]">
          {[
            { title: "قوانین سایت" },
            { title: "تأیید نهایی سفارش" },
            { title: "قوانین و مقررات" },
          ].map((section, index) => (
            <div key={index} className="flex flex-col gap-5">
              <span className="text-base font-[600] text-[#292A33] text-right">
                {section.title}
              </span>
              <p className="font-[400] text-[13px] text-[#6F7285] text-right leading-[30px] whitespace-pre-line">
                توافق کامل شما با شرایط مندرج در متن، شرط عضویت و پذیرش شما به
                عنوان عضو و همراه سایت «دای‌تک» (DaiTech) می‌باشد. ورود کاربران
                به سایت دای‌تک هنگام استفاده از پروفایل شخصی، طرح‌های تشویقی،
                مجله خبری، تخفیف‌های ساعتی و سایر خدمات ارائه شده توسط دای‌تک به
                معنای آگاه بودن و پذیرفتن شرایط و قوانین و همچنین نحوه استفاده
                از سرویس‌ها و خدمات دای‌تک است. توجه داشته باشید که ثبت سفارش
                نیز در هر زمان به معنی پذیرفتن کامل کلیه شرایط و قوانین دای‌تک
                از سوی کاربر است. این توافق‌نامه تحت قوانین کشور جمهوری اسلامی
                ایران، قانون تجارت الکترونیک و قانون حمایت از حقوق مصرف کننده
                تنظیم و منعقد گردیده است و به معنی توافق کامل کاربر با شرایط
                استفاده از دای‌تک خواهد بود و جایگزین کلیه توافقات قبلی یا جاری
                محسوب می‌شود. در آینده ممکن است این قوانین تغییر یافته یا به‌روز
                شوند؛ استفاده مستمر شما از سایت به معنای پذیرش هرگونه تغییر است.
              </p>
            </div>
          ))}
          <div className="flex flex-col gap-5">
            <span className="text-base font-[600] text-[#292A33] text-right">
              تعریف مشتری
            </span>
            <p className="font-[400] text-[13px] text-[#6F7285] text-right leading-[30px] whitespace-pre-line">
              هر شخص و سازمانی که در سایت دای‌تک ثبت‌نام کرده و محصولی سفارش دهد
              یا از خدمات سایت و بلاگ استفاده نماید مشتری شناخته می‌شود.
            </p>
          </div>
          <div className="flex flex-col gap-5">
            <span className="text-base font-[600] text-[#292A33] text-right">
              تعریف فروشنده
            </span>
            <p className="font-[400] text-[13px] text-[#6F7285] text-right leading-[30px] whitespace-pre-line">
              محصولاتی که در سایت برای سفارش موجود هستند توسط دای‌تک تهیه و به
              مشتریان عرضه می‌شوند، حال این محصولات می‌تواند متعلق به دای‌تک
              باشند یا محصولاتی باشند که توسط دای‌تک از شرکت‌ها و واردکنندگان
              دیگر تهیه و با گارانتی‌های متفاوت در فروشگاه عرضه شوند؛ تلاش
              دای‌تک بر تهیه محصولات از شرکت‌های رسمی و با گارانتی‌های معتبر است
              تا موردی کاربران سایت را تهدید نکند.
            </p>
          </div>
        </div>
      </div>
    </>
  );
};

export default page;

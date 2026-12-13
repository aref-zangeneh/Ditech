import Image from "next/image";
import React from "react";
import headphone from "../../public/images/icon/headphone.svg";
import category1 from "../../public/images/projector-category-1.png";
import category2 from "../../public/images/projector-category-2.png";
import category3 from "../../public/images/projector-category-3.png";
import category4 from "../../public/images/projector-category-4.png";

const CategoryPic = () => {
  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="دای‌تک، همراه قابل اعتماد انتخاب‌های شما"
    >
      {/* Desktop Layout (lg+) — Matches Figma */}
      <div className="hidden lg:grid lg:grid-cols-12 items-center gap-6 xl:gap-8">
        {/* Right Column Images */}
        <div className="col-span-4 flex flex-col gap-6 items-end">
          <Image
            src={category3}
            alt="ویدئو پروژکتور دای‌تک"
            width={430}
            height={300}
            className="w-full max-w-[380px] h-auto object-contain"
          />
          <Image
            src={category1}
            alt="ویدئو پروژکتور خانگی"
            width={300}
            height={278}
            className="w-[75%] max-w-[270px] h-auto object-contain"
          />
        </div>

        {/* Center Info Card */}
        <div className="col-span-4 border border-[#E6E7EF] bg-white py-10 px-7 xl:px-10 rounded-[18px] flex flex-col gap-6 shadow-[0_2px_10px_rgba(41,42,51,0.03)]">
          <div className="flex flex-col gap-4">
            <h2 className="text-[20px] xl:text-[24px] font-[600] text-[#292A33] text-center leading-[1.5]">
              دای‌تک، همراه قابل اعتماد
              <br />
              انتخاب‌های شما!
            </h2>
            <p className="text-[13px] font-[400] text-[#6F7285] text-center leading-[24px]">
              اگر به دنبال خرید پروژکتور برای کلاس درس، اتاق کنفرانس یا سینمای
              خانگی خود هستید، باید نکات مختلفی را در نظر بگیرید تا بسته به
              بودجه خود بهترین انتخاب ممکن را داشته باشید. از جمله این ویژگی‌ها
              می‌توان به کنتراست، رزولوشن، شدت روشنایی و امکانات مختلف دستگاه
              پرداخت که هر کدام از آن‌ها در قیمت ویدئو پروژکتور موثر هستند.
            </p>
          </div>
          <div className="flex flex-col justify-center items-center gap-3.5">
            <p className="text-[13px] font-[600] text-[#292A33] text-center">
              نیاز به مشاوره داری؟ باهامون تماس بگیر!
            </p>
            <a
              href="tel:02191314014"
              aria-label="تماس با دای‌تک به شماره ۰۲۱-۹۱۳۱۴۰۱۴"
              className="inline-flex justify-center items-center py-[10px] px-[24px] gap-2 rounded-[164px] bg-[#F57313] hover:bg-[#e0650a] transition-colors text-center"
            >
              <span
                dir="ltr"
                className="font-[600] text-[16px] xl:text-[18px] text-white leading-none whitespace-nowrap"
              >
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image src={headphone} alt="تماس تلفنی" width={24} height={24} />
            </a>
          </div>
        </div>

        {/* Left Column Images */}
        <div className="col-span-4 flex flex-col gap-6 items-start">
          <Image
            src={category4}
            alt="ویدئو پروژکتور سقفی"
            width={292}
            height={278}
            className="w-[75%] max-w-[270px] h-auto object-contain"
          />
          <Image
            src={category2}
            alt="ویدئو پروژکتور سالنی"
            width={430}
            height={300}
            className="w-full max-w-[380px] h-auto object-contain"
          />
        </div>
      </div>

      {/* Mobile & Tablet Layout (< lg) */}
      <div className="lg:hidden flex flex-col justify-center items-center gap-4 pt-4">
        <h2 className="text-[18px] font-[600] text-[#292A33] text-center py-2">
          دای‌تک، همراه قابل اعتماد انتخاب‌های شما!
        </h2>

        <div className="grid grid-cols-2 gap-3 w-full max-w-[420px] items-end">
          <Image src={category3} alt="ویدئو پروژکتور دای‌تک" width={195} height={172} className="w-full h-auto object-contain" />
          <Image src={category1} alt="ویدئو پروژکتور خانگی" width={154} height={148} className="w-full h-auto object-contain" />
          <Image src={category4} alt="ویدئو پروژکتور سقفی" width={154} height={146} className="w-full h-auto object-contain" />
          <Image src={category2} alt="ویدئو پروژکتور سالنی" width={213} height={166} className="w-full h-auto object-contain" />
        </div>

        <div className="w-full bg-white border border-[#E6E7EF] px-4 py-6 rounded-[18px] flex flex-col gap-5 mt-2">
          <p className="text-[13px] font-[400] text-[#6F7285] leading-[24px] text-center">
            اگر به دنبال خرید پروژکتور برای کلاس درس، اتاق کنفرانس یا سینمای
            خانگی خود هستید، باید نکات مختلفی را در نظر بگیرید تا بسته به بودجه
            خود بهترین انتخاب ممکن را داشته باشید.
          </p>
          <div className="flex flex-wrap justify-center items-center gap-3">
            <p className="text-[13px] font-[600] text-[#292A33]">
              نیاز به مشاوره داری؟ باهامون تماس بگیر!
            </p>
            <a
              href="tel:02191314014"
              aria-label="تماس با دای‌تک به شماره ۰۲۱-۹۱۳۱۴۰۱۴"
              className="inline-flex justify-center items-center py-[8px] px-[20px] gap-1.5 rounded-[164px] bg-[#F57313] hover:bg-[#e0650a] transition-colors text-center"
            >
              <span dir="ltr" className="font-[600] text-[13px] text-white leading-none whitespace-nowrap">
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image src={headphone} alt="تماس تلفنی" width={20} height={20} />
            </a>
          </div>
        </div>
      </div>
    </section>
  );
};

export default CategoryPic;

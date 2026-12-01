import Image from "next/image";
import React from "react";
import headphone from "../../public/images/icon/headphone.svg";
import category1 from "../../public/images/projector-category-1.png";
import category2 from "../../public/images/projector-category-2.png";
import category3 from "../../public/images/projector-category-3.png";
import category4 from "../../public/images/projector-category-4.png";

const CategoryPic = () => {
  return (
    <>
      <div className="lg:flex hidden col-span-3  justify-center gap-[30px] items-center">
        <div className="flex flex-col gap-10 justify-start items-end">
          <Image src={category3} alt="category1" width={430} height={300} />
          <Image src={category1} alt="category2" width={300} height={278} />
        </div>
        <div className="border-solid border-[1px] border-[#E6E7EF] py-[50px] px-[60px] rounded-[18px]  flex flex-col gap-5">
          <div className="flex flex-col gap-[15px]">
            <p className="text-[24px] font-[600] text-[#292A33] text-center">
              دای‌تک، همراه قابل اعتماد
              <br /> انتخاب‌های شما!
            </p>
            <p className="text-[13px] font-[400] text-[#6F7285] text-center">
              اگر به دنبال خرید پروژکتور برای کلاس درس، اتاق کنفرانس
              <br /> یا سینمای خانگی خود هستید، باید نکات مختلفی را در نظر
              <br /> بگیرید تا بسته به بودجه خود بهترین انتخاب ممکن را <br />
              داشته باشید. از جمله این ویژگی‌ها می‌توان به کنتراست،
              <br /> رزولوشن، شدت روشنایی و امکانات مختلف دستگاه پرداخت
              <br /> که هر کدام از آن‌ها در قیمت ویدئو پروژکتور موثر هستند.{" "}
              <br />
              از جمله این ویژگی‌ها می‌توان به کنتراست، رزولوشن، شدت
              <br /> روشنایی و امکانات مختلف دستگاه پرداخت که هر کدام از
              <br />
              آن‌ها در قیمت ویدئو پروژکتور موثر هستند.
            </p>
          </div>
          <div className="flex flex-col justify-center items-center gap-4">
            <p className="text-[13px] font-[600] text-[#292A33]">
              نیاز به مشاوره داری؟ باهامون تماس بگیر!
            </p>
            <div className="flex justify-center items-center py-[7.5px] px-[25px] gap-[6px] rounded-[164px] bg-[#F57313] text-center">
              <span className="font-[500] text-[18px] text-white text-center">
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image src={headphone} alt="headphone" />
            </div>
          </div>
        </div>
        <div className="flex flex-col gap-10">
          <Image src={category4} alt="category3" width={292} height={278} />
          <Image src={category2} alt="category4" width={430} height={300} />
        </div>
      </div>
      <div className="lg:hidden flex flex-col col-span-3 justify-center gap-[0px] items-center px-4 pt-[60px]">
        <div className="flex flex-col gap-[15px]">
          <p className="text-[18px] font-[600] text-[#292A33] text-center text-nowrap py-3">
            دای‌تک، همراه قابل اعتماد انتخاب‌های شما!
          </p>
        </div>
        <div className="flex gap-3 justify-start items-end">
          <Image src={category3} alt="category1" width={195} height={172} />
          <Image src={category1} alt="category2" width={154} height={148} />
        </div>

        <div className="flex gap-3">
          <Image src={category4} alt="category3" width={154} height={146} />
          <Image src={category2} alt="category4" width={213} height={166} />
        </div>
        <div className="px-4 py-10 rounded-[18px]  flex flex-col gap-5">
          <p className="text-[13px] font-[400] text-[#6F7285]">
            اگر به دنبال خرید پروژکتور برای کلاس درس، اتاق کنفرانس یا سینمای
            خانگی خود هستید، باید نکات مختلفی را در نظر بگیرید تا بسته به بودجه
            خود بهترین انتخاب ممکن را داشته باشید.
          </p>
          <div className="flex justify-center items-center gap-4">
            <p className="text-[13px] font-[600] text-[#292A33]">
              نیاز به مشاوره داری؟ باهامون تماس بگیر!
            </p>
            <div className="flex justify-center items-center py-[7.5px] px-[25px] gap-[6px] rounded-[164px] bg-[#F57313] text-center">
              <span className="font-[600] text-[13px] text-white text-center">
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image src={headphone} alt="headphone" />
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default CategoryPic;

"use client";
import Image from "next/image";
import React from "react";
import footericon1 from "../public/images/icon/footericon1.svg";
import footericon2 from "../public/images/icon/footericon2.svg";
import footericon3 from "../public/images/icon/footericon3.svg";
import footericon4 from "../public/images/icon/footericon4.svg";
import logo from "../public/images/daitech_logo.png";
import headphone from "../public/images/icon/headphone.svg";
import arrowTop from "../public/images/icon/arrow-move-top.svg";
import etemad from "../public/images/etemad.png";
import neshanMeli from "../public/images/neshan-meli.png";
import instagram from "../public/images/icon/instagram.svg";
import telegram from "../public/images/icon/telegram_line.svg";
import whatsapp from "../public/images/icon/whatsapp.svg";
import tweeter from "../public/images/icon/tweiter.svg";
import youtube from "../public/images/icon/youtube.svg";
import bgFooter from "../public/images/bg-footer.png";

const Footer = () => {
  return (
    <>
      <div className="lg:flex hidden relative w-full overflow-hidden">
        <div className="absolute inset-0 -z-10">
          <Image
            src={bgFooter}
            alt="bg-footer"
            layout="fill"
            objectFit="cover"
            quality={100}
          />
        </div>
        <div className="w-full flex flex-col justify-center items-center py-10">
          <div className="bg-[#FFFFFF]  border-solid border-[1px] border-[#E6E7EF] p-5 rounded-[18px] flex gap-[15px] justify-center items-center h-[160px]">
            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-10 border-l-[1px] h-[12px] border-solid border-[#E6E7EF]">
              <Image src={footericon1} alt="icon" />
              <span className="text-base font-[400] text-[#292A33]">
                درمورد ثبت سفارش سوالی داری؟
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                اینجا جوابتو پیدا کن!
              </span>
            </div>
            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-10 border-l-[1px] h-[12px] border-solid border-[#E6E7EF]">
              <Image src={footericon2} alt="icon" />
              <span className="text-base font-[400] text-[#292A33]">
                پشتیبانی ۷ روزه ۲۴ ساعته
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                ۰۲۱-۱۲۳۴۵۶۷
              </span>
            </div>

            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-10 border-l-[1px] h-[12px] border-solid border-[#E6E7EF]">
              <Image src={footericon3} alt="icon" />
              <span className="text-base font-[400] text-[#292A33]">
                ارسال و تحویل سریع
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                زیاد منتظر نمی‌مونی!
              </span>
            </div>
            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-10">
              <Image src={footericon4} alt="icon" />
              <span className="text-base font-[400] text-[#292A33]">
                تضمین اصالت محصولات
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285]">
                با خیال راحت خرید کن!
              </span>
            </div>
          </div>
          <div className="flex flex-col justify-start items-start gap-[30px] mt-7">
            <div className="flex justify-between items-start gap-[90px] w-full">
              <div className="flex flex-col gap-[10px] justify-start items-start">
                <Image src={logo} alt="logo" width={166} height={44} />
                <span className="text-[13px] font-[400] text-[#6F7285]">
                  فروشگاه ما با افتخار ارائه‌دهنده اکانت‌های قانونی پلی‌استیشن،
                  <br />
                  کنسول‌های بازی و لوازم جانبی اورجینال با تضمین کیفیت و اصالت
                  کالا
                  <br />
                  است. هدف ما ایجاد تجربه‌ای مطمئن، آسان و لذت‌بخش برای
                  <br /> مشتریان عزیز است.
                </span>
              </div>
              <div className="flex flex-col gap-[20px] justify-start items-start">
                <span className="text-[#292A33] text-base font-[600] cursor-pointer">
                  دای‌تک
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  درباره ما
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  تماس با ما
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  قوانین و مقررات
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  سوالات متداول
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  بلاگ دای‌تک
                </span>
              </div>
              <div className="flex flex-col gap-[20px] justify-start items-start">
                <span className="text-[#292A33] text-base font-[600] cursor-pointer">
                  دسترسی سریع
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  رهگیری سفارش
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  خرید سازمانی
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  قوانین و مقررات
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  تنظیمات دستگاه
                </span>
                <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
                  فروش و ارسال کالا
                </span>
              </div>
              <div className="flex flex-col gap-5 justify-center items-center">
                <div className="flex gap-[9px] justify-center items-center">
                  <span className="text-[13px] font-[400] text-[#292A33]">
                    پشتیبانی و مشاوره خرید
                  </span>
                  <div className="flex justify-center items-center py-[6px] px-[11px] gap-[5px] rounded-[130px] bg-[#F57313] text-center">
                    <span className="font-[400] text-[13px] text-white text-center">
                      ۰۲۱-۹۱۳۱۴۰۱۴
                    </span>
                    <Image
                      src={headphone}
                      alt="headphone"
                      width={24}
                      height={24}
                    />
                  </div>
                </div>
                <div className="flex gap-[10px] justify-center items-center">
                  <Image
                    src={neshanMeli}
                    alt="neshanMeli"
                    width={125}
                    height={136}
                  />
                  <Image src={etemad} alt="etemad" width={125} height={136} />
                </div>
              </div>
            </div>
            <div className="flex justify-between items-start w-full">
              <div className="flex gap-[14px] justify-center items-center">
                <div
                  className="rounded-[10px] p-[10px] bg-[#F57313] cursor-pointer"
                  onClick={() =>
                    window.scrollTo({ top: 0, behavior: "smooth" })
                  }
                >
                  <Image src={arrowTop} alt="arrowTop" />
                </div>
                <span className="text-[#6F7285] text-[13px] font-[400]">
                  تمامی حقوق مادی و معنوی متعلق به مجموعه‌ی دای‌تک می‌باشد
                  دای‌تک
                  <br />
                  ۱۴۰۳ - ۱۴۰۳
                </span>
              </div>
              <div className="flex justify-center items-center gap-5">
                <span className="text-[#6F7285] text-[13px] font-[400]">
                  دای‌تک در شبکه‌های اجتماعی
                </span>
                <div className="flex justify-center items-center gap-4">
                  <Image src={youtube} alt="youtube" />
                  <Image src={tweeter} alt="tweeter" />
                  <Image src={whatsapp} alt="whatsapp" />
                  <Image src={telegram} alt="telegram" />
                  <Image src={instagram} alt="instagram" />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      <div className="lg:hidden felx flex-col gap-5 justify-center items-center w-full overflow-hidden">
        <div className="w-full flex flex-col gap-5 justify-center items-center px-[10px]">
          <div className="px-[10px] rounded-[18px] flex gap-[15px] justify-center items-center h-[110px]">
            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-[10px] border-l-[1px] h-[12px] border-solid border-[#E6E7EF]">
              <Image src={footericon1} alt="icon" />
              <span className="text-[13px] font-[400] text-[#292A33] text-nowrap">
                درمورد ثبت سفارش سوالی داری؟
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285] text-nowrap">
                اینجا جوابتو پیدا کن!
              </span>
            </div>
            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-[10px] h-[12px]">
              <Image src={footericon2} alt="icon" />
              <span className="text-[13px] font-[400] text-[#292A33] text-nowrap">
                پشتیبانی ۷ روزه ۲۴ ساعته
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285] text-nowrap">
                ۰۲۱-۱۲۳۴۵۶۷
              </span>
            </div>
          </div>
          <div className="border-b-[1px] border-solid border-[#E6E7EF] w-[96%]"></div>
          <div className="px-[10px] rounded-[18px] flex gap-[15px] justify-center items-center">
            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-10 border-l-[1px] h-[12px] border-solid border-[#E6E7EF]">
              <Image src={footericon3} alt="icon" />
              <span className="text-[13px] font-[400] text-[#292A33] text-nowrap">
                ارسال و تحویل سریع
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285] text-nowrap">
                زیاد منتظر نمی‌مونی!
              </span>
            </div>
            <div className="flex flex-col gap-[7px] py-[10px] justify-center items-center px-10">
              <Image src={footericon4} alt="icon" />
              <span className="text-[13px] font-[400] text-[#292A33] text-nowrap">
                تضمین اصالت محصولات
              </span>
              <span className="text-[13px] font-[400] text-[#6F7285] text-nowrap">
                با خیال راحت خرید کن!
              </span>
            </div>
          </div>
        </div>
        <div className="flex flex-col pt-[60px] gap-[10px] px-4">
          <div className="flex justify-between items-center">
            <Image src={logo} alt="logo" width={161} height={26} />
            <div className="flex justify-center items-center gap-[10px]">
              <Image src={youtube} alt="youtube" />
              <Image src={tweeter} alt="tweeter" />
              <Image src={whatsapp} alt="whatsapp" />
              <Image src={telegram} alt="telegram" />
              <Image src={instagram} alt="instagram" />
            </div>
          </div>
          <span className="text-[13px] font-[400] text-[#6F7285] w-[358px]">
            "فروشگاه ما با افتخار ارائه‌دهنده اکانت‌های قانونی پلی‌استیشن،
            کنسول‌های بازی و لوازم جانبی اورجینال با تضمین کیفیت و اصالت کالا
            است. هدف ما ایجاد تجربه‌ای مطمئن، آسان و لذت‌بخش برای مشتریان عزیز
            است.
          </span>
        </div>
        <div className="flex justify-between items-start px-4 py-5 gap-[30px]">
          <div className="flex flex-col gap-[10px] justify-start items-start">
            <span className="text-[#292A33] text-base font-[600] cursor-pointer">
              دای‌تک
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              درباره ما
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              تماس با ما
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              قوانین و مقررات
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              سوالات متداول
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              بلاگ دای‌تک
            </span>
          </div>
          <div className="flex flex-col gap-[10px] justify-start items-start">
            <span className="text-[#292A33] text-base font-[600] cursor-pointer">
              دسترسی سریع
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              رهگیری سفارش
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              خرید سازمانی
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              قوانین و مقررات
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              تنظیمات دستگاه
            </span>
            <span className="text-[#292A33] text-[13px] font-[400] cursor-pointer">
              فروش و ارسال کالا
            </span>
          </div>
        </div>
        <div className="flex justify-between px-4 py-5">
          <div className="flex flex-col gap-[16px] justify-start items-start">
            <span className="text-[13px] font-[400] text-[#292A33]">
              پشتیبانی و مشاوره خرید
            </span>
            <div className="flex justify-center items-center py-[6px] px-[11px] gap-[5px] rounded-[130px] bg-[#F57313] text-center">
              <span className="font-[400] text-[13px] text-white text-center">
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image src={headphone} alt="headphone" width={24} height={24} />
            </div>
          </div>
          <div className="flex gap-[10px] justify-center items-center">
            <Image src={neshanMeli} alt="neshanMeli" width={91} height={99} />
            <Image src={etemad} alt="etemad" width={91} height={99} />
          </div>
        </div>
        <div className="flex justify-start items-center px-4 py-5">
          <div className="flex gap-[14px] justify-center items-start">
            <div
              className="rounded-[10px] p-[10px] bg-[#F57313] cursor-pointer"
              onClick={() => window.scrollTo({ top: 0, behavior: "smooth" })}
            >
              <Image src={arrowTop} alt="arrowTop" />
            </div>
            <span className="text-[#6F7285] text-[13px] font-[400]">
              تمامی حقوق مادی و معنوی متعلق به مجموعه‌ی دای‌تک می‌باشد
              <br />
              دای‌تک ۱۴۰۳ - ۱۴۰۳
            </span>
          </div>
        </div>
      </div>
    </>
  );
};

export default Footer;

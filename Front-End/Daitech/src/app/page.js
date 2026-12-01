import Image from "next/image";
import CategorySlider from "../../components/categorySlider/categorySlider";
import DiscountSlider from "../../components/discountSlider/discountSlider";
import MainBanner from "../../components/mainBanner/MainBanner";
import arrow from "../../public/images/icon/arrow-down-orange.svg";
import headphone from "../../public/images/icon/headphone.svg";
import Collaboration from "../../components/collaboration/collaboration";
import Brands from "../../components/brands/Brands";
import Projector from "../../components/projectorCategory/projector";
import Blogs from "../../components/blogs/blogs";
import TwoCategory from "../../components/twoCategory/twoCategory";
import CategoryPic from "../../components/categoryPic/categoryPic";
import ProductSlider from "../../components/productSlider/productSlider";

export default function Home() {
  return (
    <div className="flex flex-col gap-[60px] overflow-hidden">
      <MainBanner />
      <CategorySlider />
      
      <DiscountSlider />

      <Projector />

      <CategoryPic />

      <ProductSlider />

      <Brands />

      {/* 2 empty banner */}
      <>
        <div className="lg:flex hidden justify-between items-center gap-4 mx-[280px] my-6">
          <div className="bg-[#DADADA] rounded-[20px] h-[130px] w-[662px]"></div>
          <div className="bg-[#DADADA] rounded-[20px] h-[130px] w-[662px]"></div>
        </div>
        <div className="flex flex-col gap-[10px] lg:hidden justify-between items-center px-4 my-6">
          <div className="bg-[#DADADA] rounded-[10px] h-[83px] w-[390px]"></div>
          <div className="bg-[#DADADA] rounded-[10px] h-[83px] w-[390px]"></div>
        </div>
      </>

      {/* calling */}
      <>
        <div className="px-[60px] py-[50px] border-solid border-[1px] border-[#E6E7EF] rounded-[18px] h-[179px] lg:flex hidden justify-between items-center mx-[277px] mb-6">
          <div className="flex flex-col justify-center items-start gap-4">
            <span className="text-[24px] font-[600] text-[#292A33]">
              نمی‌دونی کدوم پروژکتور برات مناسبه؟
            </span>
            <span className="text-[16px] font-[400] text-[#6F7285]">
              نگران نباش، کافیه با ما تماس بگیری تا دقیقاً همونی رو پیدا کنیم که
              به کارت میاد.
            </span>
          </div>
          <div className="flex justify-end items-center gap-4">
            <span className="text-[13px] font-[400] text-[#292A33]">
              همین حالا تماس بگیر تا راهنماییت کنیم!
            </span>
            <div className="flex justify-center items-center py-[7.5px] px-[25px] gap-[6px] rounded-[164px] bg-[#F57313] text-center">
              <span className="font-[600] text-[18px] text-white">
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image src={headphone} alt="headphone" />
            </div>
          </div>
        </div>
        <div className="border-solid border-[1px] border-[#E6E7EF] rounded-[18px] py-[20px] mt-[60px] mx-4 lg:hidden flex flex-col gap-5 items-center px-4">
          <div className="flex flex-col justify-center items-start gap-4">
            <span className="text-[18px] font-[600] text-[#292A33]">
              نمی‌دونی کدوم پروژکتور برات مناسبه؟
            </span>
            <span className="text-[13px] font-[400] text-[#6F7285]">
              نگران نباش، کافیه با ما تماس بگیری تا دقیقاً همونی رو پیدا کنیم که
              به کارت میاد.
            </span>
          </div>
          <div className="flex justify-end items-center gap-4">
            <span className="text-[11px] font-[400] text-[#292A33]">
              همین حالا تماس بگیر تا راهنماییت کنیم!
            </span>
            <div className="flex justify-center items-center py-[7.5px] px-[25px] gap-[6px] rounded-[164px] bg-[#F57313] text-center">
              <span className="font-[600] text-[13px] text-white">
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image src={headphone} alt="headphone" />
            </div>
          </div>
        </div>
      </>

      <TwoCategory />

      <div className="flex justify-between items-center gap-4 lg:mx-[280px] lg:px-0 px-4 lg:my-6 pt-[20px] lg:py-0">
        <div className="bg-[#DADADA] rounded-[20px] h-[130px] w-full"></div>
      </div>

      <Blogs />

      <Collaboration />

      {/* read more */}
      <>
        <div className="mx-[310px] mb-[100px] hidden lg:flex flex-col gap-[10px] leading-[30px]">
          <span className="font-[400] text-[13px] text-[#6F7285]">
            خرید ویدئو پروژکتور
            <br /> اگر به دنبال خرید پروژکتور برای کلاس درس، اتاق کنفرانس یا
            سینمای خانگی خود هستید، باید نکات مختلفی را در نظر بگیرید تا بسته به
            بودجه خود بهترین انتخاب ممکن را داشته باشید. از جمله این ویژگی‌ها
            می‌توان به کنتراست، رزولوشن، شدت روشنایی وامکانات مختلف دستگاه
            پرداخت که هر کدام از آن‌ها در قیمت ویدئو پروژکتور موثر هستند.
            <br />
            علاوه بر مشخصات خود دستگاه، باید به دنبال فروشگاه ویدئو پروژکتوری
            باشید که محصولات خود را با قیمت مناسب و گارانتی در اختیار شما قرار
            می‌دهد. برای خرید می‌توانید به صورت حضوری به یک فروشگاه مراجعه کرده
            و یا از وب سایت‌های معتبر خرید خود را انجام دهید. البته لازم به ذکر
            است که خرید اینترنتی ویدئو پروژکتور باعث صرفه جویی در وقت شما شده و
            به شما اجازه می‌دهد پیش از خرید، تمام امکانات و مشخصات دستگاه را در
            سایت بررسی کرده و گزینه‌ای مناسب انتخاب کنید.
          </span>
          <div className="flex gap-[7px] justify-start items-center cursor-pointer">
            <span className="text-[13px] font-[400] text-[#F57313]">
              بیشتر بخوانید
            </span>
            <Image src={arrow} alt="arrow" />
          </div>
        </div>
        <div className="py-[60px] px-4 lg:hidden flex flex-col gap-[10px] leading-[30px] w-[378px]">
          <span className="font-[400] text-[13px] text-[#6F7285]">
            خرید ویدئو پروژکتور
            <br /> اگر به دنبال خرید پروژکتور برای کلاس درس، اتاق کنفرانس یا
            سینمای خانگی خود هستید، باید نکات مختلفی را در نظر بگیرید تا بسته به
            بودجه خود بهترین انتخاب ممکن را داشته باشید. از جمله این ویژگی‌ها
            می‌توان به کنتراست، رزولوشن، شدت روشنایی وامکانات مختلف دستگاه
            پرداخت که هر کدام از آن‌ها در قیمت ویدئو پروژکتور موثر هستند.
            <br />
            علاوه بر مشخصات خود دستگاه، باید به دنبال فروشگاه ویدئو پروژکتوری
            باشید که محصولات خود را با قیمت مناسب و گارانتی در اختیار شما قرار
            می‌دهد. برای خرید می‌توانید به صورت حضوری به یک فروشگاه مراجعه کرده
            و یا از وب سایت‌های معتبر خرید خود را انجام دهید. البته لازم به ذکر
            است که خرید اینترنتی ویدئو پروژکتور باعث صرفه جویی در وقت شما شده و
            به شما اجازه می‌دهد پیش از خرید، تمام امکانات و مشخصات دستگاه را در
            سایت بررسی کرده و گزینه‌ای مناسب انتخاب کنید.
          </span>
          <div className="flex gap-[7px] justify-start items-center cursor-pointer">
            <span className="text-[13px] font-[400] text-[#F57313]">
              بیشتر بخوانید
            </span>
            <Image src={arrow} alt="arrow" />
          </div>
        </div>
      </>
    </div>
  );
}

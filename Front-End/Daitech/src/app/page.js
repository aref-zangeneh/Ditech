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

      {/* calling — Matches Figma Desktop 361:107 & Mobile 973:8836 */}
      <section
        className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
        aria-label="مشاوره تلفنی انتخاب پروژکتور"
      >
        <div className="bg-white border border-[#E6E7EF] rounded-[18px] px-5 py-[30px] lg:px-[60px] lg:py-[50px] flex flex-col lg:flex-row lg:items-center lg:justify-between gap-5 lg:gap-8">
          <div className="flex flex-col justify-center items-start gap-4 text-right flex-1 min-w-0">
            <h2 className="text-[18px] lg:text-[24px] font-[600] text-[#292A33] leading-[1.4]">
              نمی‌دونی کدوم پروژکتور برات مناسبه؟
            </h2>
            <p className="text-[13px] lg:text-[16px] font-[400] text-[#6F7285] leading-[30px] lg:leading-[32px]">
              نگران نباش، کافیه با ما تماس بگیری تا دقیقاً همونی رو پیدا کنیم که به کارت میاد.
            </p>
          </div>

          <div className="flex items-center justify-between lg:justify-end gap-4 w-full lg:w-auto shrink-0">
            <span className="text-[11px] sm:text-[13px] font-[400] text-[#292A33] leading-[20px] lg:whitespace-nowrap">
              همین حالا تماس بگیر تا راهنماییت کنیم!
            </span>
            <a
              href="tel:02191314014"
              className="inline-flex items-center justify-center gap-1.5 lg:gap-2 h-[44px] lg:h-[56px] px-[20px] lg:px-[25px] rounded-[130px] lg:rounded-[164px] bg-[#F57313] hover:bg-[#e0650a] transition-colors shrink-0"
              aria-label="تماس با دای‌تک به شماره ۰۲۱-۹۱۳۱۴۰۱۴"
            >
              <span
                dir="ltr"
                className="faNum font-[600] text-[13px] lg:text-[18px] text-white leading-none whitespace-nowrap"
              >
                ۰۲۱-۹۱۳۱۴۰۱۴
              </span>
              <Image
                src={headphone}
                alt="تماس تلفنی"
                width={30}
                height={30}
                className="w-[24px] h-[24px] lg:w-[30px] lg:h-[30px] shrink-0"
              />
            </a>
          </div>
        </div>
      </section>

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

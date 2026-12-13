import Image from "next/image";
import Link from "next/link";
import CategorySlider from "../../components/categorySlider/categorySlider";
import DiscountSlider from "../../components/discountSlider/discountSlider";
import MainBanner from "../../components/mainBanner/MainBanner";
import headphone from "../../public/images/icon/headphone.svg";
import Collaboration from "../../components/collaboration/collaboration";
import Brands from "../../components/brands/Brands";
import Projector from "../../components/projectorCategory/projector";
import Blogs from "../../components/blogs/blogs";
import TwoCategory from "../../components/twoCategory/twoCategory";
import CategoryPic from "../../components/categoryPic/categoryPic";
import ProductSlider from "../../components/productSlider/productSlider";
import HomepageSeoText from "../../components/common/HomepageSeoText";
import {
  HomeDualPromoBanners,
  HomeFullWidthPromoBanner,
} from "../../components/common/HomePromoBanners";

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

      {/* پرفروش‌های آموزشی — Matches Figma 350:2585 */}
      <ProductSlider
        title="پرفروش‌های آموزشی"
        href="/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%A7%D8%AF%D8%A7%D8%B1%DB%8C"
        bannerSrc="/images/banner-educational.png"
        bannerAlt="پروژکتور آموزشی"
        sliderId="educational"
        category="پروژکتور اداری"
      />

      {/* 2 Promo Banners — Backed by /api/storefront/home-config */}
      <HomeDualPromoBanners />

      {/* پرفروش‌های سالنی — Matches Figma 350:2678 */}
      <ProductSlider
        title="پرفروش‌های سالنی"
        href="/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%B3%D8%A7%D9%84%D9%86%DB%8C"
        bannerSrc="/images/banner-salon.png"
        bannerAlt="پروژکتور سالنی"
        sliderId="salon"
        category="پروژکتور سالنی"
      />

      {/* پرفروش‌های خانگی — Matches Figma 350:2761 */}
      <ProductSlider
        title="پرفروش‌های خانگی"
        href="/store?category=%D9%BE%D8%B1%D9%88%DA%98%DA%A9%D8%AA%D9%88%D8%B1%20%D8%AE%D8%A7%D9%86%DA%AF%DB%8C"
        bannerSrc="/images/banner-home.png"
        bannerAlt="پروژکتور خانگی"
        sliderId="home"
        category="پروژکتور خانگی"
      />

      {/* لوازم جانبی — Matches Figma 350:2842 */}
      <ProductSlider
        title="لوازم جانبی"
        href="/store?category=%D9%84%D9%88%D8%A7%D8%B2%D9%85%20%D8%AC%D8%A7%D9%86%D8%A8%DB%8C"
        bannerSrc="/images/banner-accessories.png"
        bannerAlt="لوازم جانبی"
        sliderId="accessories"
        category="لوازم جانبی"
      />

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

      {/* Full-Width Promo Banner — Backed by /api/storefront/home-config */}
      <HomeFullWidthPromoBanner />

      <Blogs />

      <Collaboration />

      {/* read more — Connected to Topic: HomepageText */}
      <HomepageSeoText />
    </div>
  );
}

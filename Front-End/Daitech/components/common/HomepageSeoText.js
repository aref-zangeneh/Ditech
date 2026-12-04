"use client";

import React, { useState } from "react";
import Image from "next/image";
import arrowDown from "../../public/images/icon/arrow-down-orange.svg";
import { useTopic } from "@/hooks/useTopic";

const DEFAULT_TITLE = "خرید ویدئو پروژکتور";
const DEFAULT_BODY = `<p>اگر به دنبال خرید پروژکتور برای کلاس درس، اتاق کنفرانس یا سینمای خانگی خود هستید، باید نکات مختلفی را در نظر بگیرید تا بسته به بودجه خود بهترین انتخاب ممکن را داشته باشید. از جمله این ویژگی‌ها می‌توان به کنتراست، رزولوشن، شدت روشنایی و امکانات مختلف دستگاه پرداخت که هر کدام از آن‌ها در قیمت ویدئو پروژکتور موثر هستند.</p><p>علاوه بر مشخصات خود دستگاه، باید به دنبال فروشگاه ویدئو پروژکتوری باشید که محصولات خود را با قیمت مناسب و گارانتی در اختیار شما قرار می‌دهد. خرید اینترنتی ویدئو پروژکتور باعث صرفه‌جویی در وقت شما شده و به شما اجازه می‌دهد پیش از خرید، تمام امکانات و مشخصات دستگاه را در سایت بررسی کرده و گزینه‌ای مناسب انتخاب کنید.</p>`;

export default function HomepageSeoText() {
  const [expanded, setExpanded] = useState(false);
  const { data: topic } = useTopic("HomepageText");

  const title = topic?.title?.trim() || DEFAULT_TITLE;
  const bodyHtml = topic?.body?.trim() || DEFAULT_BODY;

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 pb-16 lg:pb-24 yekanImp"
      aria-label={title}
    >
      <div className="flex flex-col gap-3">
        <div
          className={`relative transition-all duration-300 ${
            expanded ? "max-h-[2000px]" : "max-h-[155px] overflow-hidden"
          }`}
        >
          <h2 className="font-[600] text-[14px] lg:text-[15px] text-[#292A33] mb-2">
            {title}
          </h2>

          <div
            className="font-[400] text-[13px] text-[#6F7285] leading-[30px] space-y-2.5 [&_h2]:text-[15px] [&_h2]:font-[600] [&_h2]:text-[#292A33] [&_h2]:mt-4 [&_h3]:text-[14px] [&_h3]:font-[600] [&_h3]:text-[#292A33] [&_h3]:mt-4 [&_strong]:font-[600] [&_strong]:text-[#292A33] [&_a]:text-[#F57313] [&_a]:underline"
            dangerouslySetInnerHTML={{ __html: bodyHtml }}
          />

          {!expanded && (
            <div
              aria-hidden="true"
              className="pointer-events-none absolute inset-x-0 bottom-0 h-14 bg-gradient-to-t from-white via-white/85 to-transparent"
            />
          )}
        </div>

        <button
          type="button"
          onClick={() => setExpanded((prev) => !prev)}
          aria-expanded={expanded}
          className="inline-flex items-center gap-[7px] self-start cursor-pointer group py-1 focus:outline-none focus-visible:ring-2 focus-visible:ring-[#F57313] rounded"
        >
          <span className="text-[13px] font-[500] text-[#F57313] group-hover:underline">
            {expanded ? "مشاهده کمتر" : "بیشتر بخوانید"}
          </span>
          <Image
            src={arrowDown}
            alt=""
            width={12}
            height={12}
            className={`w-[12px] h-[12px] transition-transform duration-200 ${
              expanded ? "rotate-180" : ""
            }`}
          />
        </button>
      </div>
    </section>
  );
}

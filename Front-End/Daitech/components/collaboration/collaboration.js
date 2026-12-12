"use client";

import React, { useState, useEffect } from "react";
import { usePartners } from "@/hooks/usePartners";

const DEFAULT_PARTNERS = [
  { id: "sharif", name: "دانشگاه صنعتی شریف", image: "/images/sharif.png" },
  { id: "irankhodro", name: "ایران‌خودرو دیزل", image: "/images/irankhodro.png" },
  { id: "shahid", name: "دانشگاه شهید بهشتی", image: "/images/shahid.png" },
  { id: "parvaresh", name: "سازمان آموزش و پرورش استثنایی", image: "/images/parvaresh.png" },
  { id: "melat", name: "بانک ملت", image: "/images/melat.png" },
  { id: "meli", name: "بانک ملی ایران", image: "/images/meli.png" },
];

function PartnerCard({ partner }) {
  const initialImg =
    partner && typeof partner.image === "string" && partner.image.trim()
      ? partner.image.trim()
      : "";
  const [imgFailed, setImgFailed] = useState(false);

  useEffect(() => {
    setImgFailed(false);
  }, [initialImg]);

  if (!partner || !partner.name) return null;

  const showImg = Boolean(initialImg) && !imgFailed;
  const tooltip = partner.description
    ? `${partner.name} — ${partner.description}`
    : partner.name;

  const content = (
    <div
      title={tooltip}
      className="group w-full h-[106px] sm:h-[130px] lg:h-[153px] bg-white border border-[#E6E7EF] hover:border-[#F57313] hover:shadow-[0px_4px_14px_rgba(41,42,51,0.06)] rounded-[14px] lg:rounded-[18px] flex items-center justify-center p-2.5 sm:p-3 transition-all duration-200 overflow-hidden"
    >
      {showImg ? (
        <img
          src={initialImg}
          alt={partner.name}
          onError={() => setImgFailed(true)}
          className="max-w-[78%] max-h-[78%] w-auto h-auto object-contain transition-transform duration-200 group-hover:scale-105"
        />
      ) : (
        <span className="text-[13px] sm:text-[15px] font-[600] text-[#292A33] group-hover:text-[#F57313] text-center leading-snug px-2">
          {partner.name}
        </span>
      )}
    </div>
  );

  if (partner.url) {
    return (
      <a
        href={partner.url}
        target={partner.url.startsWith("http") ? "_blank" : undefined}
        rel={partner.url.startsWith("http") ? "noopener noreferrer" : undefined}
        aria-label={partner.name}
        className="block w-full"
      >
        {content}
      </a>
    );
  }

  return content;
}

const Collaboration = () => {
  const { data, isLoading } = usePartners();
  const apiPartners = Array.isArray(data) ? data : [];
  const partners = apiPartners.length > 0 ? apiPartners : DEFAULT_PARTNERS;

  return (
    <section
      className="w-full max-w-[1340px] mx-auto px-4 yekanImp"
      aria-label="بهمون اعتماد کردن!"
    >
      <div className="flex flex-col gap-5 lg:gap-7">
        {/* Section Header — Matches Figma 350:3010 */}
        <div className="flex items-center gap-2.5">
          <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
          <h2 className="font-[600] text-[16px] lg:text-[18px] text-[#292A33]">
            بهمون اعتماد کردن!
          </h2>
        </div>

        {/* Responsive Grid — 2 cols Mobile, 3 cols Tablet, 6 cols Desktop (Matches Figma 350:3009) */}
        {isLoading ? (
          <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3 sm:gap-4">
            {[0, 1, 2, 3, 4, 5].map((i) => (
              <div
                key={i}
                className="h-[106px] sm:h-[130px] lg:h-[153px] rounded-[14px] lg:rounded-[18px] bg-[#F1F1FB] animate-pulse"
              />
            ))}
          </div>
        ) : (
          <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-3 sm:gap-4">
            {partners.map((partner) => (
              <PartnerCard key={partner.id} partner={partner} />
            ))}
          </div>
        )}
      </div>
    </section>
  );
};

export default Collaboration;

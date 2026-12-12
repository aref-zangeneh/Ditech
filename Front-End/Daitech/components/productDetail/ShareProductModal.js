"use client";

import React, { useEffect, useState } from "react";
import SocialIcon from "../common/SocialIcon";

export default function ShareProductModal({ open, onClose, title = "", url = "" }) {
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    if (!open) return;
    const onKeyDown = (e) => {
      if (e.key === "Escape") onClose?.();
    };
    document.addEventListener("keydown", onKeyDown);
    return () => document.removeEventListener("keydown", onKeyDown);
  }, [open, onClose]);

  if (!open) return null;

  const shareUrl =
    url || (typeof window !== "undefined" ? window.location.href : "");
  const displayUrl = shareUrl.replace(/^https?:\/\//, "");
  const encodedUrl = encodeURIComponent(shareUrl);
  const encodedText = encodeURIComponent(title || "محصول دای‌تک");

  const handleCopy = async () => {
    try {
      if (navigator.clipboard && window.isSecureContext) {
        await navigator.clipboard.writeText(shareUrl);
      } else {
        const input = document.createElement("textarea");
        input.value = shareUrl;
        input.style.position = "fixed";
        input.style.opacity = "0";
        document.body.appendChild(input);
        input.select();
        document.execCommand("copy");
        document.body.removeChild(input);
      }
      setCopied(true);
      setTimeout(() => setCopied(false), 2000);
    } catch {
      // ignore clipboard denial
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/30 backdrop-blur-[2px] p-4 yekanImp"
      onClick={onClose}
      role="dialog"
      aria-modal="true"
      aria-label="اشتراک‌گذاری محصول"
    >
      <div
        className="w-full max-w-[418px] max-h-[90dvh] overflow-y-auto overscroll-contain bg-white border border-[#E6E7EF] rounded-[20px] p-4 sm:p-6 shadow-[0_18px_45px_rgba(41,42,51,0.16)] space-y-5"
        onClick={(e) => e.stopPropagation()}
      >
        {/* Header — Matches Figma 930:6905 */}
        <div className="flex items-center gap-2.5">
          <button
            type="button"
            onClick={onClose}
            aria-label="بستن پنجره اشتراک‌گذاری"
            className="w-[26px] h-[26px] rounded-[7px] border border-[#E6E7EF] hover:border-[#F57313] text-[#F57313] flex items-center justify-center cursor-pointer transition-colors"
          >
            <svg width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
              <line x1="18" y1="6" x2="6" y2="18" />
              <line x1="6" y1="6" x2="18" y2="18" />
            </svg>
          </button>
          <h3 className="text-[16px] font-[700] text-[#292A33]">اشتراک‌گذاری</h3>
        </div>

        {/* 3 Social Share Buttons: تلگرام / واتساپ / ایمیل */}
        <div className="grid grid-cols-3 gap-2 sm:gap-2.5">
          <a
            href={`https://t.me/share/url?url=${encodedUrl}&text=${encodedText}`}
            target="_blank"
            rel="noopener noreferrer"
            className="group h-[46px] rounded-[12px] border border-[#E6E7EF] hover:border-[#F57313] hover:bg-[#FFF9F5] flex items-center justify-center gap-1.5 sm:gap-2 text-[12px] sm:text-[13px] font-[500] text-[#6F7285] hover:text-[#292A33] transition-colors"
          >
            <span>تلگرام</span>
            <SocialIcon
              name="telegram"
              size={18}
              className="text-[#292A33] group-hover:text-[#F57313] transition-colors shrink-0"
            />
          </a>

          <a
            href={`https://wa.me/?text=${encodedText}%20${encodedUrl}`}
            target="_blank"
            rel="noopener noreferrer"
            className="group h-[46px] rounded-[12px] border border-[#E6E7EF] hover:border-[#F57313] hover:bg-[#FFF9F5] flex items-center justify-center gap-1.5 sm:gap-2 text-[12px] sm:text-[13px] font-[500] text-[#6F7285] hover:text-[#292A33] transition-colors"
          >
            <span>واتساپ</span>
            <SocialIcon
              name="whatsapp"
              size={18}
              className="text-[#292A33] group-hover:text-[#F57313] transition-colors shrink-0"
            />
          </a>

          <a
            href={`mailto:?subject=${encodedText}&body=${encodedUrl}`}
            className="group h-[46px] rounded-[12px] border border-[#E6E7EF] hover:border-[#F57313] hover:bg-[#FFF9F5] flex items-center justify-center gap-1.5 sm:gap-2 text-[12px] sm:text-[13px] font-[500] text-[#6F7285] hover:text-[#292A33] transition-colors"
          >
            <span>ایمیل</span>
            <SocialIcon
              name="email"
              size={18}
              className="text-[#292A33] group-hover:text-[#F57313] transition-colors shrink-0"
            />
          </a>
        </div>

        {/* Copy Link Bar — Matches Figma 930:6905 */}
        <button
          type="button"
          onClick={handleCopy}
          className="w-full h-[48px] rounded-[12px] border border-[#E6E7EF] hover:border-[#F57313] px-3.5 flex items-center justify-between gap-3 cursor-pointer transition-colors"
          title="کپی لینک محصول"
        >
          <span className="flex items-center gap-3 shrink-0">
            {copied ? (
              <span className="text-[12px] font-[600] text-[#16A34A]">کپی شد ✓</span>
            ) : (
              <svg width="19" height="19" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.9" strokeLinecap="round" strokeLinejoin="round" className="text-[#292A33]">
                <rect width="12" height="12" x="8" y="8" rx="2.5" />
                <path d="M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2" />
              </svg>
            )}
            <span className="w-[1px] h-[18px] bg-[#E6E7EF]" />
          </span>

          <span
            dir="ltr"
            className="text-[13px] text-[#6F7285] truncate text-left flex-1"
          >
            {displayUrl}
          </span>
        </button>
      </div>
    </div>
  );
}

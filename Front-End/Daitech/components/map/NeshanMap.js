"use client";

import React from "react";
import dynamic from "next/dynamic";
import clsx from "clsx";

const NeshanMapDynamic = dynamic(() => import("./NeshanMapClient"), {
  ssr: false,
  loading: () => (
    <div className="w-full h-full min-h-[130px] rounded-[16px] bg-[#F1F1FB] border border-[#E6E7EF] animate-pulse flex items-center justify-center text-[12px] text-[#6F7285] yekanImp">
      در حال بارگذاری نقشه نشان...
    </div>
  ),
});

/**
 * Reusable SSR-safe DaiTech Neshan Maps Platform component.
 * Renders a dimension-locked, stacking-isolated wrapper synchronously so there is
 * zero layout shift in flex/grid rows and zero z-index bleed over sticky navbars.
 *
 * Usage:
 * - <NeshanMap mode="picker" onLocationChange={(loc) => ...} />
 * - <NeshanMap mode="view" position={{ lat, lng }} markerTitle="..." />
 * - <NeshanMap mode="thumbnail" address={addr} className="w-[190px] h-[172px]" />
 */
export default function NeshanMap({ className = "", ...props }) {
  return (
    <div className={clsx("relative shrink-0 isolate z-0", className)}>
      <NeshanMapDynamic {...props} className="w-full h-full" />
    </div>
  );
}

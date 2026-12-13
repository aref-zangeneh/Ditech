"use client";

import { Suspense } from "react";
import StoreCatalogView from "../../../components/store/StoreCatalogView";

export default function SearchLandingPage() {
  return (
    <Suspense
      fallback={
        <div className="text-center py-20 text-[#6F7285] yekanImp">
          در حال بارگذاری نتایج جستجو...
        </div>
      }
    >
      <StoreCatalogView mode="search" />
    </Suspense>
  );
}

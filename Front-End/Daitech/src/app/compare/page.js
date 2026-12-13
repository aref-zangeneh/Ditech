import React, { Suspense } from "react";
import ComparePageView from "../../../components/compare/ComparePageView";

export const metadata = {
  title: "مقایسه محصولات | دای‌تک",
  description:
    "مقایسه تخصصی مشخصات فنی، قیمت و گارانتی ویدئو پروژکتورها و تجهیزات تصویری در فروشگاه دای‌تک",
};

export default function ComparePage() {
  return (
    <Suspense fallback={null}>
      <ComparePageView />
    </Suspense>
  );
}

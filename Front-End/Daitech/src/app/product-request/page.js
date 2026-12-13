import React, { Suspense } from "react";
import ProductRequestPageView from "../../../components/common/ProductRequestPageView";

export const metadata = {
  title: "درخواست محصول | دای‌تک",
  description:
    "ثبت درخواست تأمین ویدئو پروژکتور، برد هوشمند و تجهیزات تصویری ناموجود در فروشگاه تخصصی دای‌تک",
};

export default function ProductRequestPage() {
  return (
    <Suspense fallback={null}>
      <ProductRequestPageView />
    </Suspense>
  );
}

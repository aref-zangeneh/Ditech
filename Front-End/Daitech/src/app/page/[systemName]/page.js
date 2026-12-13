"use client";

import React, { Suspense } from "react";
import { useParams } from "next/navigation";
import TopicPageView from "../../../../components/common/TopicPageView";
import ContactPageView from "../../../../components/common/ContactPageView";
import CorporateSalesPageView from "../../../../components/common/CorporateSalesPageView";
import ProductRequestPageView from "../../../../components/common/ProductRequestPageView";

export default function DynamicTopicPage() {
  const params = useParams();
  const systemName = Array.isArray(params?.systemName)
    ? params.systemName[0]
    : params?.systemName;

  if (
    typeof systemName === "string" &&
    ["contactus", "contact-us", "contact"].includes(systemName.toLowerCase())
  ) {
    return <ContactPageView />;
  }

  if (
    typeof systemName === "string" &&
    ["corporatesales", "corporate-sales", "corporate"].includes(
      systemName.toLowerCase()
    )
  ) {
    return <CorporateSalesPageView />;
  }

  if (
    typeof systemName === "string" &&
    ["productrequest", "product-request", "request-product"].includes(
      systemName.toLowerCase()
    )
  ) {
    return (
      <Suspense fallback={null}>
        <ProductRequestPageView />
      </Suspense>
    );
  }

  return <TopicPageView systemName={systemName} />;
}

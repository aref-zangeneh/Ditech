"use client";

import React from "react";
import { useParams } from "next/navigation";
import TopicPageView from "../../../../components/common/TopicPageView";

export default function DynamicTopicPage() {
  const params = useParams();
  const systemName = Array.isArray(params?.systemName)
    ? params.systemName[0]
    : params?.systemName;

  return <TopicPageView systemName={systemName} />;
}

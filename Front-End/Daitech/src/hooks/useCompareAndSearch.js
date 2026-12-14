"use client";

import { useQuery } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useCompareProducts(ids = []) {
  const cleanIds = Array.isArray(ids)
    ? ids
        .map((x) => Number(x))
        .filter((n) => Number.isInteger(n) && n > 0)
        .slice(0, 4)
    : [];
  const key = cleanIds.join(",");

  return useQuery({
    queryKey: ["compare-products", key],
    queryFn: async () => {
      const { data } = await axiosInstance.get("/products/compare", {
        params: key ? { ids: key } : {},
      });
      return data;
    },
    staleTime: 60 * 1000,
  });
}

export function useSearchSuggestions(query = "", enabled = true) {
  const trimmed = String(query || "").trim();
  return useQuery({
    queryKey: ["search-suggestions", trimmed],
    queryFn: async () => {
      const { data } = await axiosInstance.get("/search/suggestions", {
        params: { q: trimmed, limit: 6 },
      });
      return data;
    },
    enabled,
    staleTime: 30 * 1000,
  });
}

export function useOffersCampaign() {
  return useQuery({
    queryKey: ["offers-campaign"],
    queryFn: async () => {
      const { data } = await axiosInstance.get("/offers/campaign");
      return data;
    },
    staleTime: 60 * 1000,
  });
}

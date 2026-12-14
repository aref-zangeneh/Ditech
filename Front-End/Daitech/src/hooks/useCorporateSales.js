"use client";

import { useQuery, useMutation } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useCorporateSalesContent() {
  return useQuery({
    queryKey: ["corporate-sales-content"],
    queryFn: async () => {
      const { data } = await axiosInstance.get("/corporate-sales/content");
      return data;
    },
    staleTime: 60 * 1000,
  });
}

export function useSubmitCorporateSalesRequest() {
  return useMutation({
    mutationFn: async (payload) => {
      const { data } = await axiosInstance.post(
        "/corporate-sales/requests",
        payload
      );
      return data;
    },
  });
}

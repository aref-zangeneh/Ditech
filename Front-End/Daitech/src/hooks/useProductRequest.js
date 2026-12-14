"use client";

import { useQuery, useMutation } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useProductRequestContent() {
  return useQuery({
    queryKey: ["product-request-content"],
    queryFn: async () => {
      const { data } = await axiosInstance.get("/product-requests/content");
      return data;
    },
    staleTime: 60 * 1000,
  });
}

export function useSubmitProductRequest() {
  return useMutation({
    mutationFn: async (payload) => {
      const { data } = await axiosInstance.post("/product-requests", payload);
      return data;
    },
  });
}

import { useMutation, useQuery } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useContactInfo() {
  return useQuery({
    queryKey: ["contact-info"],
    queryFn: async () => {
      const res = await axiosInstance.get("/contact/info");
      return res.data;
    },
    staleTime: 1000 * 60 * 5,
  });
}

export function useSubmitContactMessage() {
  return useMutation({
    mutationFn: async (payload) => {
      const res = await axiosInstance.post("/contact/messages", payload);
      return res.data;
    },
  });
}

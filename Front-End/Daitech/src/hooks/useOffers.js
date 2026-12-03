import { useQuery } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useOffers() {
  return useQuery({
    queryKey: ["offers"],
    queryFn: async () => {
      const res = await axiosInstance.get("/offers");
      return Array.isArray(res.data) ? res.data : [];
    },
    staleTime: 1000 * 30,
  });
}

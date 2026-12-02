import { useQuery } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useBrands() {
  return useQuery({
    queryKey: ["brands"],
    queryFn: async () => {
      const res = await axiosInstance.get("/brands");
      return Array.isArray(res.data) ? res.data : [];
    },
    staleTime: 1000 * 60 * 5,
  });
}

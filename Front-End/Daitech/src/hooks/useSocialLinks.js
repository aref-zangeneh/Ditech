import { useQuery } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useSocialLinks({ placement = "all" } = {}) {
  return useQuery({
    queryKey: ["social-links", placement],
    queryFn: async () => {
      const res = await axiosInstance.get("/social-links", {
        params: placement && placement !== "all" ? { placement } : undefined,
      });
      return {
        items: Array.isArray(res.data?.items) ? res.data.items : [],
        map: res.data?.map || {},
      };
    },
    staleTime: 1000 * 60,
    retry: 1,
  });
}

import { useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

export function useFooter() {
  return useQuery({
    queryKey: ["footer"],
    queryFn: async () => {
      const res = await axios.get("/footer");
      return res.data;
    },
    staleTime: 1000 * 60 * 10,
    retry: 1,
  });
}

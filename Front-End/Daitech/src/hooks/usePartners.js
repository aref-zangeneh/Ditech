import { useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

export function usePartners() {
  return useQuery({
    queryKey: ["partners"],
    queryFn: async () => {
      const res = await axios.get("/partners");
      return Array.isArray(res.data) ? res.data : [];
    },
    staleTime: 1000 * 60 * 5,
  });
}

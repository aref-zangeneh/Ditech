import { useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

export function useTopic(systemName) {
  return useQuery({
    queryKey: ["topic", systemName],
    queryFn: async () => {
      const res = await axios.get(`/topics/${encodeURIComponent(systemName)}`);
      return res.data;
    },
    enabled: Boolean(systemName),
    staleTime: 1000 * 60 * 5,
    retry: 1,
  });
}

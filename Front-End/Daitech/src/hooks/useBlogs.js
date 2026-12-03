import { keepPreviousData, useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

export function useBlogs({
  page = 1,
  pageSize = 12,
  q = "",
  tag = "",
  featuredOnly = false,
} = {}) {
  return useQuery({
    queryKey: ["blogs", page, pageSize, q, tag, featuredOnly],
    queryFn: async () => {
      const res = await axios.get("/blogs", {
        params: {
          page,
          pageSize,
          q: q || undefined,
          tag: tag || undefined,
          featuredOnly: featuredOnly || undefined,
        },
      });
      return res.data;
    },
    placeholderData: keepPreviousData,
    staleTime: 1000 * 60 * 5,
  });
}

export function useBlogPost(slugOrId) {
  return useQuery({
    queryKey: ["blog-post", slugOrId],
    queryFn: async () => {
      const res = await axios.get(`/blogs/${encodeURIComponent(slugOrId)}`);
      return res.data;
    },
    enabled: Boolean(slugOrId),
    staleTime: 1000 * 60 * 5,
  });
}

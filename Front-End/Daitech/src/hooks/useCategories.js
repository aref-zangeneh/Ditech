import { useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

const fetchCategories = async ({ topMenuOnly = false, homepageOnly = false } = {}) => {
  const params = {};
  if (topMenuOnly) params.topMenuOnly = true;
  if (homepageOnly) params.homepageOnly = true;
  const response = await axios.get("/categories", {
    params: Object.keys(params).length > 0 ? params : undefined,
  });
  return Array.isArray(response.data) ? response.data : [];
};

export const useCategories = ({ topMenuOnly = false, homepageOnly = false } = {}) => {
  return useQuery({
    queryKey: ["categories", topMenuOnly, homepageOnly],
    queryFn: () => fetchCategories({ topMenuOnly, homepageOnly }),
    staleTime: 1000 * 30, // 30 seconds so Admin changes appear quickly
  });
};

export const flattenCategories = (tree = []) => {
  const result = [];
  const walk = (nodes, depth = 0) => {
    for (const node of nodes) {
      result.push({ ...node, depth });
      if (Array.isArray(node.children) && node.children.length > 0) {
        walk(node.children, depth + 1);
      }
    }
  };
  walk(tree);
  return result;
};

import { useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

const fetchCategories = async (topMenuOnly = false) => {
  const response = await axios.get("/categories", {
    params: topMenuOnly ? { topMenuOnly: true } : undefined,
  });
  return Array.isArray(response.data) ? response.data : [];
};

export const useCategories = ({ topMenuOnly = false } = {}) => {
  return useQuery({
    queryKey: ["categories", topMenuOnly],
    queryFn: () => fetchCategories(topMenuOnly),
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

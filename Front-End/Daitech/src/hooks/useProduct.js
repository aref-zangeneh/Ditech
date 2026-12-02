import { useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

const fetchProductById = async (id) => {
  const response = await axios.get(`/products/${id}`);
  return response.data;
};

export const useProduct = (id) => {
  return useQuery({
    queryKey: ["product", id],
    queryFn: () => fetchProductById(id),
    enabled: Boolean(id),
    staleTime: 1000 * 60 * 2,
  });
};

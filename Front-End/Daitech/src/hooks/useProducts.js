import { useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

/**
 * Fetch products from the API with dynamic query parameters.
 */
const fetchProducts = async ({ page = 1, sort = "latest", filters = {} }) => {
    const params = {
        page,
        sort,
        brand: filters.brand?.join(","),
        category: filters.category?.join(","),
        min_price: filters.price?.min,
        max_price: filters.price?.max,
        inStock: filters.inStock,
        hasWarranty: filters.hasWarranty,
    };

    const response = await axios.get("/products", { params });
    return response.data;
};

/**
 * useProducts hook to retrieve product list based on filters and sorting
 */
export const useProducts = ({ page, sort, filters }) => {
    return useQuery({
        queryKey: ["products", page, sort, filters],
        queryFn: () => fetchProducts({ page, sort, filters }),
        keepPreviousData: true,
        staleTime: 1000 * 60 * 5, // 5 minutes
    });
};

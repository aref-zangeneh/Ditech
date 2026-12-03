import { keepPreviousData, useQuery } from "@tanstack/react-query";
import axios from "@/lib/axios";

/**
 * Fetch products from the API with dynamic query parameters.
 */
const fetchProducts = async ({ page = 1, sort = "latest", filters = {} }) => {
    const params = {
        page,
        sort,
        q: filters.search || undefined,
        brand: filters.brand?.length ? filters.brand.join(",") : undefined,
        category: filters.category?.length ? filters.category.join(",") : undefined,
        min_price: filters.price?.min ?? undefined,
        max_price: filters.price?.max ?? undefined,
        inStock: filters.inStock || undefined,
        hasWarranty: filters.hasWarranty || undefined,
        onlyDiscounted: filters.onlyDiscounted || undefined,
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
        placeholderData: keepPreviousData,
        staleTime: 1000 * 60 * 5, // 5 minutes
    });
};

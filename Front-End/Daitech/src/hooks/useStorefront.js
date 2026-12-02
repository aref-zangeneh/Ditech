import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import axios from "@/lib/axios";

export const useWishlist = () =>
  useQuery({
    queryKey: ["wishlist"],
    queryFn: async () => {
      const res = await axios.get("/wishlist");
      return res.data;
    },
    staleTime: 1000 * 30,
  });

export const useToggleWishlist = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (productId) => {
      const res = await axios.post(`/wishlist/toggle/${productId}`);
      return res.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["wishlist"] });
    },
  });
};

export const useCart = () =>
  useQuery({
    queryKey: ["cart"],
    queryFn: async () => {
      const res = await axios.get("/cart");
      return res.data;
    },
    staleTime: 1000 * 15,
  });

export const useAddToCart = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ productId, quantity = 1, selectedAttributeValueIds = [] }) => {
      const res = await axios.post("/cart/items", {
        productId,
        quantity,
        selectedAttributeValueIds,
      });
      return res.data;
    },
    onSuccess: (data) => {
      queryClient.setQueryData(["cart"], data);
    },
  });
};

export const useUpdateCartItem = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ id, quantity }) => {
      const res = await axios.patch(`/cart/items/${id}`, { quantity });
      return res.data;
    },
    onSuccess: (data) => {
      queryClient.setQueryData(["cart"], data);
    },
  });
};

export const useRemoveCartItem = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (id) => {
      const res = await axios.delete(`/cart/items/${id}`);
      return res.data;
    },
    onSuccess: (data) => {
      queryClient.setQueryData(["cart"], data);
    },
  });
};

export const useProductReviews = (productId) =>
  useQuery({
    queryKey: ["product-reviews", productId],
    queryFn: async () => {
      const res = await axios.get(`/products/${productId}/reviews`);
      return res.data;
    },
    enabled: Boolean(productId),
    staleTime: 1000 * 30,
  });

export const useSubmitReview = (productId) => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ author, text, rating }) => {
      const res = await axios.post(`/products/${productId}/reviews`, {
        author,
        text,
        rating,
      });
      return res.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["product-reviews", productId] });
      queryClient.invalidateQueries({ queryKey: ["product", productId] });
    },
  });
};

export const useVoteReview = (productId) => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ reviewId, isHelpful = true }) => {
      const res = await axios.post(
        `/products/${productId}/reviews/${reviewId}/helpful`,
        { isHelpful }
      );
      return res.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["product-reviews", productId] });
    },
  });
};

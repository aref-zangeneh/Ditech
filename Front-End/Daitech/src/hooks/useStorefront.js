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
      queryClient.invalidateQueries({ queryKey: ["checkout-extras"] });
    },
  });
};

export const useBatchAddToCart = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (items) => {
      const res = await axios.post("/cart/items/batch", { items });
      return res.data;
    },
    onSuccess: (data) => {
      queryClient.setQueryData(["cart"], data);
      queryClient.invalidateQueries({ queryKey: ["checkout-extras"] });
    },
  });
};

export const useUpdateCartItem = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ id, itemId, quantity }) => {
      const targetId = id ?? itemId;
      const res = await axios.patch(`/cart/items/${targetId}`, { quantity });
      return res.data;
    },
    onSuccess: (data) => {
      queryClient.setQueryData(["cart"], data);
      queryClient.invalidateQueries({ queryKey: ["checkout-extras"] });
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
      queryClient.invalidateQueries({ queryKey: ["checkout-extras"] });
    },
  });
};

export const useProductReviews = (productId, sort = "newest") =>
  useQuery({
    queryKey: ["product-reviews", productId, sort],
    queryFn: async () => {
      const res = await axios.get(`/products/${productId}/reviews`, {
        params: { sort },
      });
      return res.data;
    },
    enabled: Boolean(productId),
    staleTime: 1000 * 30,
  });

export const useSubmitReview = (productId) => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ author, text, rating = 5, replyToReviewId, replyToAuthor }) => {
      const res = await axios.post(`/products/${productId}/reviews`, {
        author,
        text,
        rating,
        replyToReviewId,
        replyToAuthor,
      });
      return res.data;
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["product-reviews", productId] });
      queryClient.invalidateQueries({ queryKey: ["product", productId] });
      queryClient.invalidateQueries({ queryKey: ["product-satisfaction", productId] });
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

export const useProductSatisfaction = (productId) =>
  useQuery({
    queryKey: ["product-satisfaction", productId],
    queryFn: async () => {
      const res = await axios.get(`/products/${productId}/satisfaction`);
      return res.data;
    },
    enabled: Boolean(productId),
    staleTime: 1000 * 30,
  });

export const useVoteProductSatisfaction = (productId) => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (action = "like") => {
      const res = await axios.post(`/products/${productId}/satisfaction`, { action });
      return res.data;
    },
    onSuccess: (data) => {
      queryClient.setQueryData(["product-satisfaction", productId], data);
      queryClient.invalidateQueries({ queryKey: ["product", productId] });
    },
  });
};

export const useSubmitDissatisfaction = (productId) => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async ({ reason, author }) => {
      const res = await axios.post(`/products/${productId}/dissatisfaction`, {
        reason,
        author,
      });
      return res.data;
    },
    onSuccess: (data) => {
      if (data && typeof data.satisfiedCount === "number") {
        queryClient.setQueryData(["product-satisfaction", productId], {
          productId: data.productId,
          satisfiedCount: data.satisfiedCount,
          dissatisfiedCount: data.dissatisfiedCount,
          userVote: data.userVote,
        });
      }
      queryClient.invalidateQueries({ queryKey: ["product", productId] });
    },
  });
};

export const useHomeConfig = () =>
  useQuery({
    queryKey: ["home-config"],
    queryFn: async () => {
      const res = await axios.get("/storefront/home-config");
      return res.data;
    },
    staleTime: 1000 * 60 * 5,
  });

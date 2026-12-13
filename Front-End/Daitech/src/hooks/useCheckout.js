import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export function useAddresses() {
  return useQuery({
    queryKey: ["addresses"],
    queryFn: async () => {
      const res = await axiosInstance.get("/addresses");
      return res.data?.addresses || [];
    },
    staleTime: 1000 * 60 * 2,
  });
}

export function useCreateAddress() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (payload) => {
      const res = await axiosInstance.post("/addresses", payload);
      return res.data?.address;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["addresses"] });
    },
  });
}

export function useUpdateAddress() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ id, ...payload }) => {
      const res = await axiosInstance.put(`/addresses/${id}`, payload);
      return res.data?.address;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["addresses"] });
    },
  });
}

export function useSetDefaultAddress() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (id) => {
      const res = await axiosInstance.patch(`/addresses/${id}/default`);
      return res.data;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["addresses"] });
    },
  });
}

export function useDeleteAddress() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (id) => {
      const res = await axiosInstance.delete(`/addresses/${id}`);
      return res.data;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["addresses"] });
    },
  });
}

export function useShippingMethods() {
  return useQuery({
    queryKey: ["shipping-methods"],
    queryFn: async () => {
      const res = await axiosInstance.get("/checkout/shipping-methods");
      return res.data?.methods || [];
    },
    staleTime: 1000 * 60 * 10,
  });
}

export function usePaymentMethods() {
  return useQuery({
    queryKey: ["payment-methods"],
    queryFn: async () => {
      const res = await axiosInstance.get("/checkout/payment-methods");
      return res.data?.paymentMethods || [];
    },
    staleTime: 1000 * 30,
  });
}

export function useBnplEligibility(amount, enabled = true) {
  return useQuery({
    queryKey: ["bnpl-eligibility", Number(amount || 0)],
    enabled: Boolean(enabled) && Number(amount || 0) > 0,
    queryFn: async () => {
      const res = await axiosInstance.post("/checkout/bnpl/eligibility", {
        amount: Number(amount || 0),
      });
      return res.data?.gateways || [];
    },
    staleTime: 1000 * 30,
  });
}

export function useValidateCoupon() {
  return useMutation({
    mutationFn: async ({ code, subtotal }) => {
      const res = await axiosInstance.post("/checkout/validate-coupon", {
        code,
        subtotal,
      });
      return res.data;
    },
  });
}

export function useValidateGiftCard() {
  return useMutation({
    mutationFn: async ({ code, subtotal }) => {
      const res = await axiosInstance.post("/checkout/validate-giftcard", {
        code,
        subtotal,
      });
      return res.data;
    },
  });
}

export function useCheckoutExtras() {
  return useQuery({
    queryKey: ["checkout-extras"],
    queryFn: async () => {
      const res = await axiosInstance.get("/checkout/extras");
      return res.data || { loyalty: null, upsells: [], recommended: [] };
    },
    staleTime: 1000 * 60,
  });
}

export function usePlaceOrder() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (payload) => {
      const res = await axiosInstance.post("/checkout/orders", payload);
      return res.data;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["cart"] });
      qc.invalidateQueries({ queryKey: ["orders"] });
      qc.invalidateQueries({ queryKey: ["products"] });
      qc.invalidateQueries({ queryKey: ["product"] });
      qc.invalidateQueries({ queryKey: ["checkout-extras"] });
      qc.invalidateQueries({ queryKey: ["wallet"] });
      qc.invalidateQueries({ queryKey: ["giftcards"] });
      qc.invalidateQueries({ queryKey: ["customer-club"] });
      qc.invalidateQueries({ queryKey: ["payment-methods"] });
      qc.invalidateQueries({ queryKey: ["auth", "me"] });
    },
  });
}

export function useOrders() {
  return useQuery({
    queryKey: ["orders"],
    queryFn: async () => {
      const res = await axiosInstance.get("/orders");
      return res.data?.orders || [];
    },
    staleTime: 1000 * 60,
  });
}

export function useClearCart() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async () => {
      const res = await axiosInstance.delete("/cart");
      return res.data;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["cart"] });
      qc.invalidateQueries({ queryKey: ["checkout-extras"] });
    },
  });
}

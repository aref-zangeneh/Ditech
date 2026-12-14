"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";
import { hasStoredToken } from "./useAuth";

export function useWallet(enabled = true) {
  return useQuery({
    queryKey: ["wallet"],
    queryFn: async () => {
      if (!hasStoredToken()) return { balance: 0, totalCredits: 0, totalDebits: 0, transactions: [] };
      try {
        const res = await axiosInstance.get("/wallet");
        return res.data || { balance: 0, totalCredits: 0, totalDebits: 0, transactions: [] };
      } catch (err) {
        if (err?.response?.status === 401) {
          return { balance: 0, totalCredits: 0, totalDebits: 0, transactions: [] };
        }
        throw err;
      }
    },
    enabled: Boolean(enabled),
    staleTime: 1000 * 30,
  });
}

export function useChargeWallet() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ amount, description }) => {
      const res = await axiosInstance.post("/wallet/charge", { amount, description });
      return res.data;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["wallet"] });
      qc.invalidateQueries({ queryKey: ["auth", "me"] });
      qc.invalidateQueries({ queryKey: ["payment-methods"] });
    },
  });
}

export function useGiftCards(enabled = true) {
  return useQuery({
    queryKey: ["giftcards"],
    queryFn: async () => {
      if (!hasStoredToken()) return { cards: [] };
      try {
        const res = await axiosInstance.get("/wallet/giftcards");
        return res.data || { cards: [] };
      } catch (err) {
        if (err?.response?.status === 401) return { cards: [] };
        throw err;
      }
    },
    enabled: Boolean(enabled),
    staleTime: 1000 * 30,
  });
}

export function useRedeemGiftCard() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ code }) => {
      const res = await axiosInstance.post("/wallet/giftcards/redeem", { code });
      return res.data;
    },
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ["giftcards"] });
      qc.invalidateQueries({ queryKey: ["wallet"] });
      qc.invalidateQueries({ queryKey: ["auth", "me"] });
      qc.invalidateQueries({ queryKey: ["payment-methods"] });
    },
  });
}

export function useCustomerClub(enabled = true) {
  return useQuery({
    queryKey: ["customer-club"],
    queryFn: async () => {
      const res = await axiosInstance.get("/profile/club");
      return res.data;
    },
    enabled: Boolean(enabled),
    staleTime: 1000 * 60 * 2,
  });
}

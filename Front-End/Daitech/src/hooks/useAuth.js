import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export const AUTH_TOKEN_KEY = "token";

export function hasStoredToken() {
  if (typeof window === "undefined") return false;
  return Boolean(localStorage.getItem(AUTH_TOKEN_KEY));
}

function invalidateUserScopedQueries(qc) {
  qc.invalidateQueries({ queryKey: ["cart"] });
  qc.invalidateQueries({ queryKey: ["wishlist"] });
  qc.invalidateQueries({ queryKey: ["checkout-extras"] });
  qc.invalidateQueries({ queryKey: ["addresses"] });
  qc.invalidateQueries({ queryKey: ["orders"] });
  qc.invalidateQueries({ queryKey: ["wallet"] });
  qc.invalidateQueries({ queryKey: ["giftcards"] });
  qc.invalidateQueries({ queryKey: ["customer-club"] });
  qc.invalidateQueries({ queryKey: ["payment-methods"] });
  qc.invalidateQueries({ queryKey: ["product-satisfaction"] });
  qc.invalidateQueries({ queryKey: ["product-reviews"] });
}

function persistSession(qc, data) {
  if (typeof window !== "undefined" && data?.token) {
    localStorage.setItem(AUTH_TOKEN_KEY, data.token);
  }
  if (data?.user) {
    qc.setQueryData(["auth", "me"], data.user);
  }
  invalidateUserScopedQueries(qc);
}

export function useCurrentUser() {
  return useQuery({
    queryKey: ["auth", "me"],
    queryFn: async () => {
      if (!hasStoredToken()) return null;
      try {
        const res = await axiosInstance.get("/auth/me");
        return res.data?.user || null;
      } catch (err) {
        if (err?.response?.status === 401) {
          if (typeof window !== "undefined") {
            localStorage.removeItem(AUTH_TOKEN_KEY);
          }
          return null;
        }
        throw err;
      }
    },
    staleTime: 1000 * 60 * 5,
    retry: false,
  });
}

export function useCheckPhone() {
  return useMutation({
    mutationFn: async ({ phone }) => {
      const res = await axiosInstance.post("/auth/check-phone", { phone });
      return res.data;
    },
  });
}

export function useSendOtp() {
  return useMutation({
    mutationFn: async ({ phone, purpose = "login" }) => {
      const res = await axiosInstance.post("/auth/otp/send", { phone, purpose });
      return res.data;
    },
  });
}

export function useVerifyOtp() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ phone, code, purpose = "login" }) => {
      const res = await axiosInstance.post("/auth/otp/verify", {
        phone,
        code,
        purpose,
      });
      return res.data;
    },
    onSuccess: (data) => {
      if (data?.token) {
        persistSession(qc, data);
      }
    },
  });
}

export function useCompleteSignup() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ phone, verificationToken, password }) => {
      const res = await axiosInstance.post("/auth/complete-signup", {
        phone,
        verificationToken,
        password,
      });
      return res.data;
    },
    onSuccess: (data) => {
      persistSession(qc, data);
    },
  });
}

export function useResetPassword() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ phone, verificationToken, newPassword }) => {
      const res = await axiosInstance.post("/auth/reset-password", {
        phone,
        verificationToken,
        newPassword,
      });
      return res.data;
    },
    onSuccess: (data) => {
      persistSession(qc, data);
    },
  });
}

export function useLogin() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ identifier, password }) => {
      const res = await axiosInstance.post("/auth/login", {
        identifier,
        password,
      });
      return res.data;
    },
    onSuccess: (data) => {
      persistSession(qc, data);
    },
  });
}

export function useRegister() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async ({ firstName, lastName, phone, email, password }) => {
      const res = await axiosInstance.post("/auth/register", {
        firstName,
        lastName,
        phone,
        email,
        password,
      });
      return res.data;
    },
    onSuccess: (data) => {
      persistSession(qc, data);
    },
  });
}

export function useUpdateProfile() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async (payload) => {
      const res = await axiosInstance.put("/auth/profile", payload);
      return res.data;
    },
    onSuccess: (data) => {
      if (data?.user) {
        qc.setQueryData(["auth", "me"], data.user);
      }
      qc.invalidateQueries({ queryKey: ["checkout-extras"] });
    },
  });
}

export function useLogout() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: async () => {
      try {
        await axiosInstance.post("/auth/logout");
      } catch {
        // ignore network error on logout
      }
      if (typeof window !== "undefined") {
        localStorage.removeItem(AUTH_TOKEN_KEY);
      }
      return true;
    },
    onSuccess: () => {
      qc.setQueryData(["auth", "me"], null);
      invalidateUserScopedQueries(qc);
    },
  });
}

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

export const AUTH_TOKEN_KEY = "token";

export function hasStoredToken() {
  if (typeof window === "undefined") return false;
  return Boolean(localStorage.getItem(AUTH_TOKEN_KEY));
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
      if (typeof window !== "undefined" && data?.token) {
        localStorage.setItem(AUTH_TOKEN_KEY, data.token);
      }
      qc.setQueryData(["auth", "me"], data?.user || null);
      qc.invalidateQueries({ queryKey: ["cart"] });
      qc.invalidateQueries({ queryKey: ["wishlist"] });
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
      if (typeof window !== "undefined" && data?.token) {
        localStorage.setItem(AUTH_TOKEN_KEY, data.token);
      }
      qc.setQueryData(["auth", "me"], data?.user || null);
      qc.invalidateQueries({ queryKey: ["cart"] });
      qc.invalidateQueries({ queryKey: ["wishlist"] });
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
      qc.invalidateQueries({ queryKey: ["cart"] });
      qc.invalidateQueries({ queryKey: ["wishlist"] });
    },
  });
}

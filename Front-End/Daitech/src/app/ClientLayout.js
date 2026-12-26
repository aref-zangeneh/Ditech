"use client";

import { useEffect, useState } from "react";
import { usePathname } from "next/navigation";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import Navbar from "../../layout/Navbar";
import Footer from "../../layout/Footer";
import MobileBottomNav, {
  shouldShowMobileBottomNav,
} from "../../layout/MobileBottomNav";

export default function ClientLayout({ children }) {
  const [queryClient] = useState(() => new QueryClient());
  const pathname = usePathname();
  const isAuthPage = pathname?.startsWith("/login");
  const isProductDetailPage = /^\/store\/[^/]+/.test(pathname || "");
  const hasBottomNav = !isAuthPage && shouldShowMobileBottomNav(pathname);
  const needsBottomClearance = hasBottomNav || isProductDetailPage;

  useEffect(() => {
    const handleAuthExpired = () => {
      queryClient.setQueryData(["auth", "me"], null);
      queryClient.invalidateQueries({ queryKey: ["auth"] });
      queryClient.invalidateQueries({ queryKey: ["cart"] });
      queryClient.invalidateQueries({ queryKey: ["wallet"] });
    };
    window.addEventListener("daitech:auth-expired", handleAuthExpired);
    return () =>
      window.removeEventListener("daitech:auth-expired", handleAuthExpired);
  }, [queryClient]);

  return (
    <QueryClientProvider client={queryClient}>
      {!isAuthPage && <Navbar />}
      <div className={needsBottomClearance ? "pb-[88px] lg:pb-0" : ""}>
        {children}
        {!isAuthPage && <Footer />}
      </div>
      {!isAuthPage && <MobileBottomNav />}
    </QueryClientProvider>
  );
}

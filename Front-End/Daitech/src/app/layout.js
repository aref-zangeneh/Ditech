// app/layout.js
"use client";

import { useState } from "react";
import { usePathname } from "next/navigation";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import Navbar from "../../layout/Navbar";
import Footer from "../../layout/Footer";
import MobileBottomNav, {
  shouldShowMobileBottomNav,
} from "../../layout/MobileBottomNav";
import "./globals.css";

export default function RootLayout({ children }) {
  const [queryClient] = useState(() => new QueryClient());
  const pathname = usePathname();
  const isAuthPage = pathname?.startsWith("/login");
  const isProductDetailPage = /^\/store\/[^/]+/.test(pathname || "");
  const hasBottomNav = !isAuthPage && shouldShowMobileBottomNav(pathname);
  const needsBottomClearance = hasBottomNav || isProductDetailPage;

  return (
    <html lang="fa" dir="rtl">
      <head>
        <title>دای‌تک | فروشگاه تخصصی ویدئو پروژکتور</title>
        <meta
          name="viewport"
          content="width=device-width, initial-scale=1, viewport-fit=cover"
        />
        <meta name="color-scheme" content="light" />
        <meta name="theme-color" content="#F57313" />
        <meta name="format-detection" content="telephone=no" />
        <link rel="icon" href="/favicon.ico?v=daitech" sizes="any" />
        <link rel="icon" type="image/png" sizes="32x32" href="/favicon-32x32.png?v=daitech" />
        <link rel="icon" type="image/png" sizes="16x16" href="/favicon-16x16.png?v=daitech" />
        <link rel="apple-touch-icon" sizes="180x180" href="/apple-touch-icon.png?v=daitech" />
      </head>
      <body>
        <QueryClientProvider client={queryClient}>
          {!isAuthPage && (
            <>
              <Navbar />
              <div className="border-b-[1px] border-solid border-[#E6E7EF]" />
            </>
          )}
          <div className={needsBottomClearance ? "pb-[88px] lg:pb-0" : ""}>
            {children}
            {!isAuthPage && <Footer />}
          </div>
          {!isAuthPage && <MobileBottomNav />}
        </QueryClientProvider>
      </body>
    </html>
  );
}

// app/layout.js
"use client";

import { useState } from "react";
import { usePathname } from "next/navigation";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import Navbar from "../../layout/Navbar";
import Footer from "../../layout/Footer";
import "./globals.css";

export default function RootLayout({ children }) {
  const [queryClient] = useState(() => new QueryClient());
  const pathname = usePathname();
  const isAuthPage = pathname?.startsWith("/login");

  return (
    <html lang="fa" dir="rtl">
      <head>
        <meta
          name="viewport"
          content="width=device-width, initial-scale=1, viewport-fit=cover"
        />
        <meta name="color-scheme" content="light" />
        <meta name="theme-color" content="#ffffff" />
        <meta name="format-detection" content="telephone=no" />
      </head>
      <body>
        <QueryClientProvider client={queryClient}>
          {!isAuthPage && (
            <>
              <Navbar />
              <div className="border-b-[1px] border-solid border-[#E6E7EF]" />
            </>
          )}
          <div>{children}</div>
          {!isAuthPage && <Footer />}
        </QueryClientProvider>
      </body>
    </html>
  );
}

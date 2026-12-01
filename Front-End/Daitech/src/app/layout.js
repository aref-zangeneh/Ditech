// app/layout.js
'use client'

import { useState } from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import Navbar from "../../layout/Navbar";
import Footer from "../../layout/Footer";
import "./globals.css";

export default function RootLayout({ children }) {
    const [queryClient] = useState(() => new QueryClient());

    return (
        <html lang="en">
        <body>
        <QueryClientProvider client={queryClient}>
            <Navbar />
            <div className="border-b-[1px] border-solid border-[#E6E7EF]" />
            <div>{children}</div>
            <Footer />
        </QueryClientProvider>
        </body>
        </html>
    );
}

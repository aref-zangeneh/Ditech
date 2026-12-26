import ClientLayout from "./ClientLayout";
import "./globals.css";

export const metadata = {
  title: {
    default: "دای‌تک | فروشگاه تخصصی ویدئو پروژکتور",
    template: "%s | دای‌تک",
  },
  description:
    "فروشگاه تخصصی ویدئو پروژکتور خانگی، اداری، سالنی و گیمینگ با گارانتی ۲۴ ماهه دای‌تک و مشاوره تخصصی رایگان",
  icons: {
    icon: [
      { url: "/favicon.ico?v=daitech", sizes: "any" },
      { url: "/favicon-32x32.png?v=daitech", sizes: "32x32", type: "image/png" },
      { url: "/favicon-16x16.png?v=daitech", sizes: "16x16", type: "image/png" },
    ],
    apple: [{ url: "/apple-touch-icon.png?v=daitech", sizes: "180x180" }],
  },
};

export const viewport = {
  width: "device-width",
  initialScale: 1,
  viewportFit: "cover",
  themeColor: "#F57313",
  colorScheme: "light",
};

export default function RootLayout({ children }) {
  return (
    <html lang="fa" dir="rtl">
      <body>
        <ClientLayout>{children}</ClientLayout>
      </body>
    </html>
  );
}

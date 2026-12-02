"use client";

import React, { Suspense, useEffect, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import { useRouter, useSearchParams } from "next/navigation";
import logo from "../../../public/images/daitech_logo.png";
import { useCurrentUser, useLogin, useRegister } from "@/hooks/useAuth";

function LoginPageContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialTab = searchParams.get("tab") === "register" ? "register" : "login";
  const redirectTo = searchParams.get("redirect") || "/profile";

  const { data: currentUser, isLoading: checkingUser } = useCurrentUser();
  const loginMutation = useLogin();
  const registerMutation = useRegister();

  const [tab, setTab] = useState(initialTab);
  const [showPassword, setShowPassword] = useState(false);
  const [errorMsg, setErrorMsg] = useState("");

  // Login form
  const [identifier, setIdentifier] = useState("");
  const [loginPassword, setLoginPassword] = useState("");

  // Register form
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [phone, setPhone] = useState("");
  const [email, setEmail] = useState("");
  const [regPassword, setRegPassword] = useState("");
  const [regConfirm, setRegConfirm] = useState("");

  useEffect(() => {
    if (!checkingUser && currentUser) {
      router.replace(redirectTo);
    }
  }, [checkingUser, currentUser, router, redirectTo]);

  const handleLoginSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg("");

    if (!identifier.trim() || !loginPassword) {
      setErrorMsg("لطفاً شماره موبایل یا ایمیل و رمز عبور را وارد کنید.");
      return;
    }

    try {
      await loginMutation.mutateAsync({
        identifier: identifier.trim(),
        password: loginPassword,
      });
      router.push(redirectTo);
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "خطا در ورود به حساب کاربری. لطفاً دوباره تلاش کنید."
      );
    }
  };

  const handleRegisterSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg("");

    if (!firstName.trim()) {
      setErrorMsg("لطفاً نام خود را وارد کنید.");
      return;
    }
    if (!phone.trim() && !email.trim()) {
      setErrorMsg("وارد کردن شماره موبایل یا ایمیل الزامی است.");
      return;
    }
    if (regPassword.length < 6) {
      setErrorMsg("رمز عبور باید حداقل ۶ کاراکتر باشد.");
      return;
    }
    if (regPassword !== regConfirm) {
      setErrorMsg("رمز عبور و تکرار آن یکسان نیستند.");
      return;
    }

    try {
      await registerMutation.mutateAsync({
        firstName: firstName.trim(),
        lastName: lastName.trim(),
        phone: phone.trim(),
        email: email.trim(),
        password: regPassword,
      });
      router.push(redirectTo);
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "خطا در ثبت‌نام. لطفاً اطلاعات را بررسی کنید."
      );
    }
  };

  return (
    <div className="min-h-[72vh] bg-[#F9F9FD] py-12 px-4 flex items-center justify-center yekanImp">
      <div className="w-full max-w-[460px] bg-white border border-[#E6E7EF] rounded-[20px] p-7 sm:p-8 shadow-sm space-y-6">
        {/* Logo & Header */}
        <div className="flex flex-col items-center gap-3 text-center">
          <Link href="/">
            <Image src={logo} alt="DaiTech" width={160} height={36} />
          </Link>
          <p className="text-[13px] text-[#6F7285]">
            {tab === "login"
              ? "برای پیگیری سفارش‌ها و استفاده از امکانات فروشگاه وارد شوید"
              : "حساب کاربری دای‌تک بسازید و سریع‌تر خرید کنید"}
          </p>
        </div>

        {/* Mode Switcher */}
        <div className="grid grid-cols-2 bg-[#F1F1FB] p-1 rounded-[12px] gap-1">
          <button
            type="button"
            onClick={() => {
              setTab("login");
              setErrorMsg("");
            }}
            className={`py-2.5 rounded-[10px] text-[13px] font-[500] cursor-pointer transition-all ${
              tab === "login"
                ? "bg-white text-[#F57313] shadow-xs"
                : "text-[#6F7285] hover:text-[#292A33]"
            }`}
          >
            ورود به حساب
          </button>
          <button
            type="button"
            onClick={() => {
              setTab("register");
              setErrorMsg("");
            }}
            className={`py-2.5 rounded-[10px] text-[13px] font-[500] cursor-pointer transition-all ${
              tab === "register"
                ? "bg-white text-[#F57313] shadow-xs"
                : "text-[#6F7285] hover:text-[#292A33]"
            }`}
          >
            ثبت‌نام جدید
          </button>
        </div>

        {/* Error Alert */}
        {errorMsg && (
          <div className="bg-red-50 border border-red-200 text-red-600 rounded-[10px] px-4 py-2.5 text-[12px] text-right">
            {errorMsg}
          </div>
        )}

        {/* Login Form */}
        {tab === "login" ? (
          <form onSubmit={handleLoginSubmit} className="space-y-4">
            <div className="space-y-1.5">
              <label className="block text-[13px] text-[#292A33] font-[500]">
                شماره موبایل یا ایمیل
              </label>
              <input
                type="text"
                value={identifier}
                onChange={(e) => setIdentifier(e.target.value)}
                placeholder="مثلاً 09123456789 یا user@example.com"
                className="w-full h-[46px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none faNum"
                autoComplete="username"
              />
            </div>

            <div className="space-y-1.5">
              <label className="block text-[13px] text-[#292A33] font-[500]">
                رمز عبور
              </label>
              <div className="relative">
                <input
                  type={showPassword ? "text" : "password"}
                  value={loginPassword}
                  onChange={(e) => setLoginPassword(e.target.value)}
                  placeholder="رمز عبور خود را وارد کنید"
                  className="w-full h-[46px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 pl-14 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none"
                  autoComplete="current-password"
                />
                <button
                  type="button"
                  onClick={() => setShowPassword((v) => !v)}
                  className="absolute left-3 top-1/2 -translate-y-1/2 text-[11px] text-[#6F7285] hover:text-[#F57313] cursor-pointer"
                >
                  {showPassword ? "مخفی" : "نمایش"}
                </button>
              </div>
            </div>

            <button
              type="submit"
              disabled={loginMutation.isPending}
              className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] text-[14px] font-[600] cursor-pointer transition-colors mt-2"
            >
              {loginMutation.isPending ? "در حال ورود..." : "ورود به حساب کاربری"}
            </button>
          </form>
        ) : (
          /* Register Form */
          <form onSubmit={handleRegisterSubmit} className="space-y-3.5">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <div className="space-y-1.5">
                <label className="block text-[13px] text-[#292A33] font-[500]">
                  نام <span className="text-red-500">*</span>
                </label>
                <input
                  type="text"
                  value={firstName}
                  onChange={(e) => setFirstName(e.target.value)}
                  placeholder="مثلاً علی"
                  className="w-full h-[44px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none"
                />
              </div>

              <div className="space-y-1.5">
                <label className="block text-[13px] text-[#292A33] font-[500]">
                  نام خانوادگی
                </label>
                <input
                  type="text"
                  value={lastName}
                  onChange={(e) => setLastName(e.target.value)}
                  placeholder="مثلاً رضایی"
                  className="w-full h-[44px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none"
                />
              </div>
            </div>

            <div className="space-y-1.5">
              <label className="block text-[13px] text-[#292A33] font-[500]">
                شماره موبایل <span className="text-red-500">*</span>
              </label>
              <input
                type="tel"
                value={phone}
                onChange={(e) => setPhone(e.target.value)}
                placeholder="09123456789"
                className="w-full h-[44px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none faNum"
              />
            </div>

            <div className="space-y-1.5">
              <label className="block text-[13px] text-[#292A33] font-[500]">
                ایمیل (اختیاری)
              </label>
              <input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="name@example.com"
                className="w-full h-[44px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none"
              />
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <div className="space-y-1.5">
                <label className="block text-[13px] text-[#292A33] font-[500]">
                  رمز عبور <span className="text-red-500">*</span>
                </label>
                <input
                  type={showPassword ? "text" : "password"}
                  value={regPassword}
                  onChange={(e) => setRegPassword(e.target.value)}
                  placeholder="حداقل ۶ کاراکتر"
                  className="w-full h-[44px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none"
                  autoComplete="new-password"
                />
              </div>

              <div className="space-y-1.5">
                <label className="block text-[13px] text-[#292A33] font-[500]">
                  تکرار رمز عبور <span className="text-red-500">*</span>
                </label>
                <input
                  type={showPassword ? "text" : "password"}
                  value={regConfirm}
                  onChange={(e) => setRegConfirm(e.target.value)}
                  placeholder="تکرار رمز عبور"
                  className="w-full h-[44px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none"
                  autoComplete="new-password"
                />
              </div>
            </div>

            <button
              type="submit"
              disabled={registerMutation.isPending}
              className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] text-[14px] font-[600] cursor-pointer transition-colors mt-2"
            >
              {registerMutation.isPending ? "در حال ثبت‌نام..." : "ثبت‌نام و ورود"}
            </button>
          </form>
        )}

        <div className="border-t border-[#E6E7EF] pt-4 text-center text-[11px] text-[#6F7285]">
          ورود و عضویت شما به معنای پذیرش{" "}
          <Link href="/rules" className="text-[#F57313] hover:underline">
            قوانین و مقررات دای‌تک
          </Link>{" "}
          است.
        </div>
      </div>
    </div>
  );
}

export default function LoginPage() {
  return (
    <Suspense
      fallback={
        <div className="py-24 text-center text-[#6F7285] yekanImp">
          در حال بارگذاری...
        </div>
      }
    >
      <LoginPageContent />
    </Suspense>
  );
}

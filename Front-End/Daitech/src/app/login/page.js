"use client";

import React, { Suspense, useEffect, useMemo, useRef, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import { useRouter, useSearchParams } from "next/navigation";

import logo from "../../../public/images/daitech_logo.png";
import SocialIcon from "../../../components/common/SocialIcon";
import {
  useCheckPhone,
  useCompleteSignup,
  useCurrentUser,
  useLogin,
  useResetPassword,
  useSendOtp,
  useVerifyOtp,
} from "@/hooks/useAuth";
import { useSocialLinks } from "@/hooks/useSocialLinks";

const OTP_LENGTH = 4;
const OTP_INITIAL_SECONDS = 59;

const DEFAULT_SOCIAL_LINKS = [
  { id: "instagram", platform: "instagram", title: "اینستاگرام دای‌تک", url: "https://instagram.com/daitech.ir" },
  { id: "telegram", platform: "telegram", title: "تلگرام دای‌تک", url: "https://t.me/daitech_ir" },
  { id: "whatsapp", platform: "whatsapp", title: "واتساپ دای‌تک", url: "https://wa.me/982191314014" },
  { id: "twitter", platform: "twitter", title: "توییتر دای‌تک", url: "https://x.com/daitech_ir" },
  { id: "youtube", platform: "youtube", title: "یوتیوب دای‌تک", url: "https://youtube.com/@daitech" },
];

const PERSIAN_DIGITS = "۰۱۲۳۴۵۶۷۸۹";

function toAsciiDigits(str = "") {
  return String(str)
    .replace(/[۰-۹]/g, (d) => String(PERSIAN_DIGITS.indexOf(d)))
    .replace(/[٠-٩]/g, (d) => String("٠١٢٣٤٥٦٧٨٩".indexOf(d)));
}

function toPersianDigits(str = "") {
  return toAsciiDigits(str).replace(/\d/g, (d) => PERSIAN_DIGITS[Number(d)]);
}

function formatPersianTimer(seconds) {
  const mins = Math.floor(seconds / 60);
  const secs = seconds % 60;
  return toPersianDigits(
    `${String(mins).padStart(2, "0")}:${String(secs).padStart(2, "0")}`
  );
}

function evaluatePasswordStrength(pwd = "") {
  if (!pwd) return 0;
  let score = 0;
  if (pwd.length >= 6) score += 1;
  if (pwd.length >= 8) score += 1;
  if (/[A-Za-z]/.test(pwd) && /\d/.test(pwd)) score += 1;
  if (/[^A-Za-z0-9]/.test(pwd) || (/[A-Z]/.test(pwd) && /[a-z]/.test(pwd))) score += 1;
  return Math.min(4, Math.max(1, score));
}

function EyeIcon({ visible }) {
  if (visible) {
    return (
      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round">
        <path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7Z" />
        <circle cx="12" cy="12" r="3" />
      </svg>
    );
  }
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round">
      <path d="M9.88 9.88a3 3 0 1 0 4.24 4.24" />
      <path d="M10.73 5.08A10.43 10.43 0 0 1 12 5c6.5 0 10 7 10 7a13.16 13.16 0 0 1-1.67 2.68" />
      <path d="M6.61 6.61A13.526 13.526 0 0 0 2 12s3.5 7 10 7a9.74 9.74 0 0 0 5.39-1.61" />
      <line x1="2" x2="22" y1="2" y2="22" />
    </svg>
  );
}

function EditPencilIcon() {
  return (
    <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.9" strokeLinecap="round" strokeLinejoin="round">
      <path d="M17 3a2.85 2.83 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z" />
      <path d="m15 5 4 4" />
    </svg>
  );
}

function OtpInputs({ value, onChange, disabled = false }) {
  const inputsRef = useRef([]);

  const handleChange = (index, raw) => {
    const cleaned = toAsciiDigits(raw).replace(/\D/g, "");
    if (!cleaned) {
      const next = [...value];
      next[index] = "";
      onChange(next);
      return;
    }

    if (cleaned.length > 1) {
      const next = Array.from({ length: OTP_LENGTH }, (_, i) => cleaned[i] || "");
      onChange(next);
      const focusIdx = Math.min(cleaned.length, OTP_LENGTH - 1);
      inputsRef.current[focusIdx]?.focus();
      return;
    }

    const next = [...value];
    next[index] = cleaned;
    onChange(next);
    if (index < OTP_LENGTH - 1) {
      inputsRef.current[index + 1]?.focus();
    }
  };

  const handleKeyDown = (index, e) => {
    if (e.key === "Backspace" && !value[index] && index > 0) {
      inputsRef.current[index - 1]?.focus();
    }
  };

  return (
    <div dir="ltr" className="grid grid-cols-4 gap-2.5 sm:gap-3">
      {Array.from({ length: OTP_LENGTH }).map((_, idx) => {
        const digit = value[idx] || "";
        const filled = Boolean(digit);
        return (
          <input
            key={idx}
            ref={(el) => {
              inputsRef.current[idx] = el;
            }}
            type="text"
            inputMode="numeric"
            autoComplete="one-time-code"
            maxLength={OTP_LENGTH}
            disabled={disabled}
            value={digit ? toPersianDigits(digit) : ""}
            onChange={(e) => handleChange(idx, e.target.value)}
            onKeyDown={(e) => handleKeyDown(idx, e)}
            aria-label={`رقم ${toPersianDigits(idx + 1)} کد فعالسازی`}
            className={`h-[48px] w-full rounded-[10px] text-center text-[18px] font-[600] text-[#292A33] transition-all focus:outline-none disabled:opacity-60 ${
              filled
                ? "bg-white border border-[#E6E7EF] focus:border-[#F57313]"
                : "bg-[#F1F1FB] border border-transparent focus:bg-white focus:border-[#F57313]"
            }`}
          />
        );
      })}
    </div>
  );
}

function PasswordStrengthMeter({ password }) {
  const score = evaluatePasswordStrength(password);
  const colors = ["#EF4444", "#F59E0B", "#84CC16", "#16A34A"];

  return (
    <div className="grid grid-cols-4 gap-2 pt-1" aria-label="قدرت رمز عبور">
      {colors.map((color, idx) => (
        <span
          key={color}
          className="h-[3px] rounded-full transition-all duration-300"
          style={{
            backgroundColor: idx < score ? color : "#E6E7EF",
          }}
        />
      ))}
    </div>
  );
}

function AuthPageContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const rawRedirect = searchParams.get("redirect") || searchParams.get("next") || "/";
  const redirectTo =
    rawRedirect.startsWith("/") && !rawRedirect.startsWith("//")
      ? rawRedirect
      : "/";
  const isCheckoutRedirect = redirectTo.startsWith("/cart");

  const { data: currentUser, isLoading: checkingUser } = useCurrentUser();
  const { data: socialLinksData } = useSocialLinks({ placement: "login" });
  const loginSocialLinks =
    Array.isArray(socialLinksData?.items) && socialLinksData.items.length > 0
      ? socialLinksData.items
      : DEFAULT_SOCIAL_LINKS;
  const checkPhoneMutation = useCheckPhone();
  const sendOtpMutation = useSendOtp();
  const verifyOtpMutation = useVerifyOtp();
  const loginMutation = useLogin();
  const completeSignupMutation = useCompleteSignup();
  const resetPasswordMutation = useResetPassword();

  // Steps: "phone" | "login-password" | "login-otp" | "signup-otp" | "forgot-phone" | "forgot-otp" | "create-password" | "success"
  const [step, setStep] = useState("phone");
  const [flowOrigin, setFlowOrigin] = useState("signup"); // "signup" | "forgot"
  const [phone, setPhone] = useState("");
  const [password, setPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [showPassword, setShowPassword] = useState(false);
  const [showNewPassword, setShowNewPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [otp, setOtp] = useState(["", "", "", ""]);
  const [timer, setTimer] = useState(OTP_INITIAL_SECONDS);
  const [verificationToken, setVerificationToken] = useState("");
  const [devCodeHint, setDevCodeHint] = useState("");
  const [errorMsg, setErrorMsg] = useState("");

  const isBusy =
    checkPhoneMutation.isPending ||
    sendOtpMutation.isPending ||
    verifyOtpMutation.isPending ||
    loginMutation.isPending ||
    completeSignupMutation.isPending ||
    resetPasswordMutation.isPending;

  const isOtpStep = step === "login-otp" || step === "signup-otp" || step === "forgot-otp";

  // Redirect already authenticated users unless they just reached the success screen
  useEffect(() => {
    if (!checkingUser && currentUser && step !== "success") {
      router.replace(redirectTo);
    }
  }, [checkingUser, currentUser, step, router, redirectTo]);

  // Auto-return to checkout shortly after signup/reset success when coming from /cart
  useEffect(() => {
    if (step !== "success" || !isCheckoutRedirect) return;
    const id = setTimeout(() => {
      router.replace(redirectTo);
    }, 1200);
    return () => clearTimeout(id);
  }, [step, isCheckoutRedirect, redirectTo, router]);

  useEffect(() => {
    if (!isOtpStep || timer <= 0) return;
    const id = setInterval(() => {
      setTimer((prev) => (prev > 0 ? prev - 1 : 0));
    }, 1000);
    return () => clearInterval(id);
  }, [isOtpStep, timer]);

  const normalizedPhone = useMemo(
    () => toAsciiDigits(phone).replace(/\D/g, ""),
    [phone]
  );

  const displayPersianPhone = toPersianDigits(normalizedPhone || phone);

  const validateIranMobile = (digits) => /^09\d{9}$/.test(digits);

  const handlePhoneInputChange = (raw) => {
    const digits = toAsciiDigits(raw).replace(/\D/g, "").slice(0, 11);
    setPhone(digits);
  };

  const triggerSendOtp = async (targetPhone, purpose, targetStep) => {
    setErrorMsg("");
    setDevCodeHint("");
    try {
      const res = await sendOtpMutation.mutateAsync({
        phone: targetPhone,
        purpose,
      });
      setOtp(["", "", "", ""]);
      setTimer(res?.expiresInSeconds || OTP_INITIAL_SECONDS);
      if (res?.devCode) {
        setDevCodeHint(String(res.devCode));
      }
      if (purpose === "signup") setFlowOrigin("signup");
      if (purpose === "reset") setFlowOrigin("forgot");
      setStep(targetStep);
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "خطا در ارسال کد فعالسازی. لطفاً دوباره تلاش کنید."
      );
    }
  };

  const handlePhoneContinue = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    if (!validateIranMobile(normalizedPhone)) {
      setErrorMsg("لطفاً شماره همراه معتبر ۱۱ رقمی (شروع با ۰۹) وارد کنید.");
      return;
    }

    try {
      const res = await checkPhoneMutation.mutateAsync({ phone: normalizedPhone });
      if (res?.exists) {
        setPassword("");
        setStep("login-password");
      } else {
        await triggerSendOtp(normalizedPhone, "signup", "signup-otp");
      }
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "خطا در بررسی شماره همراه. لطفاً دوباره تلاش کنید."
      );
    }
  };

  const handleLoginPasswordSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    if (!password) {
      setErrorMsg("لطفاً رمز عبور خود را وارد کنید.");
      return;
    }

    try {
      await loginMutation.mutateAsync({
        identifier: normalizedPhone,
        password,
      });
      router.push(redirectTo);
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "شماره همراه یا رمز عبور نادرست است."
      );
    }
  };

  const handleOtpSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    const code = otp.join("");
    if (code.length < OTP_LENGTH) {
      setErrorMsg("لطفاً کد فعالسازی ۴ رقمی را کامل وارد کنید.");
      return;
    }

    const purpose =
      step === "login-otp" ? "login" : step === "signup-otp" ? "signup" : "reset";

    try {
      const res = await verifyOtpMutation.mutateAsync({
        phone: normalizedPhone,
        code,
        purpose,
      });

      if (purpose === "login") {
        router.push(redirectTo);
      } else {
        setVerificationToken(res?.verificationToken || "");
        setNewPassword("");
        setConfirmPassword("");
        setDevCodeHint("");
        setStep("create-password");
      }
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "کد فعالسازی وارد شده نادرست یا منقضی است."
      );
    }
  };

  const handleForgotPhoneContinue = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    if (!validateIranMobile(normalizedPhone)) {
      setErrorMsg("لطفاً شماره همراه معتبر ۱۱ رقمی (شروع با ۰۹) وارد کنید.");
      return;
    }
    await triggerSendOtp(normalizedPhone, "reset", "forgot-otp");
  };

  const handleCreatePasswordSubmit = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    if (newPassword.length < 6) {
      setErrorMsg("رمز عبور باید حداقل ۶ کاراکتر باشد.");
      return;
    }
    if (newPassword !== confirmPassword) {
      setErrorMsg("رمز عبور و تکرار آن یکسان نیستند.");
      return;
    }

    try {
      if (flowOrigin === "forgot") {
        await resetPasswordMutation.mutateAsync({
          phone: normalizedPhone,
          verificationToken,
          newPassword,
        });
      } else {
        await completeSignupMutation.mutateAsync({
          phone: normalizedPhone,
          verificationToken,
          password: newPassword,
        });
      }
      setStep("success");
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "خطا در ثبت رمز عبور. لطفاً دوباره تلاش کنید."
      );
    }
  };

  const currentOtpPurpose =
    step === "login-otp" ? "login" : step === "signup-otp" ? "signup" : "reset";

  return (
    <div className="min-h-screen min-h-[100dvh] bg-white flex flex-col justify-between items-center px-4 py-8 sm:py-12 yekanImp">
      {/* Main Centered Auth Column — Matches Figma 734:5182 & Mobile 1114:9678 */}
      <main className="w-full max-w-[400px] my-auto flex flex-col items-center gap-6 py-4">
        {/* DAITECH Logo */}
        <Link href="/" aria-label="بازگشت به صفحه اصلی دای‌تک">
          <Image
            src={logo}
            alt="DAITECH"
            width={166}
            height={38}
            priority
            className="w-[148px] sm:w-[166px] h-auto object-contain"
          />
        </Link>

        {/* White Auth Card */}
        <div className="w-full bg-white border border-[#E6E7EF] rounded-[20px] p-6 sm:p-7 shadow-[0_2px_14px_rgba(41,42,51,0.03)]">
          {/* Error Banner */}
          {errorMsg && (
            <div className="mb-4 rounded-[10px] bg-red-50 border border-red-200 px-3.5 py-2.5 text-[12px] text-red-600 text-right">
              {errorMsg}
            </div>
          )}

          {/* Development OTP Code Helper (only shown when backend returns devCode in Development env) */}
          {isOtpStep && devCodeHint && (
            <div className="mb-4 rounded-[10px] bg-[#FFF3EB] border border-[#F57313]/30 px-3.5 py-2 text-[12px] text-[#292A33] flex items-center justify-between">
              <span>کد فعالسازی (محیط توسعه):</span>
              <span className="font-[700] text-[#F57313] tracking-widest text-[14px]">
                {toPersianDigits(devCodeHint)}
              </span>
            </div>
          )}

          {/* STEP 1: Phone Entry (ورود یا ثبت‌نام — Figma 734:5182) */}
          {step === "phone" && (
            <form onSubmit={handlePhoneContinue} className="space-y-5">
              <h1 className="text-[18px] font-[700] text-[#292A33] text-right">
                ورود یا ثبت‌نام
              </h1>

              <div className="space-y-2">
                <label
                  htmlFor="auth-phone"
                  className="block text-[13px] font-[400] text-[#292A33] text-right"
                >
                  شماره همراه
                </label>
                <input
                  id="auth-phone"
                  type="tel"
                  inputMode="tel"
                  dir="ltr"
                  value={toPersianDigits(phone)}
                  onChange={(e) => handlePhoneInputChange(e.target.value)}
                  placeholder="۰۹۱۲۳۴۵۶۷۸۹"
                  autoComplete="tel"
                  className="w-full h-[48px] rounded-[10px] bg-[#F1F1FB] border border-transparent px-4 text-[14px] text-[#292A33] text-left placeholder:text-[#9CA0B5] focus:bg-white focus:border-[#F57313] focus:outline-none transition-all"
                />
              </div>

              <button
                type="submit"
                disabled={isBusy}
                className="w-full h-[48px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[14px] font-[600] cursor-pointer transition-colors"
              >
                {checkPhoneMutation.isPending || sendOtpMutation.isPending
                  ? "لطفاً صبر کنید..."
                  : "ادامه"}
              </button>

              {/* Terms Notice */}
              <div className="flex items-start gap-2.5 pt-1">
                <span className="mt-0.5 w-[18px] h-[18px] rounded-[5px] border border-[#F57313] text-[#F57313] flex items-center justify-center text-[11px] font-[700] shrink-0">
                  !
                </span>
                <p className="text-[11px] text-[#6F7285] leading-[20px] text-right">
                  ورود یا ثبت‌نام شما به منزله‌ی پذیرش تمامی{" "}
                  <Link href="/rules" className="text-[#292A33] hover:text-[#F57313] underline">
                    قوانین و مقررات
                  </Link>{" "}
                  مجموعه‌ی دای‌تک خواهد بود!
                </p>
              </div>
            </form>
          )}

          {/* STEP 2A: Login with Password (ورود به حساب — Figma 734:5664) */}
          {step === "login-password" && (
            <form onSubmit={handleLoginPasswordSubmit} className="space-y-5">
              <div className="flex items-center justify-between gap-2">
                <h1 className="text-[18px] font-[700] text-[#292A33]">
                  ورود به حساب
                </h1>
                <button
                  type="button"
                  onClick={() => {
                    setErrorMsg("");
                    setStep("phone");
                  }}
                  className="inline-flex items-center gap-1.5 text-[12px] text-[#6F7285] hover:text-[#F57313] cursor-pointer transition-colors"
                  title="ویرایش شماره همراه"
                >
                  <span dir="ltr">{displayPersianPhone}</span>
                  <EditPencilIcon />
                </button>
              </div>

              <div className="space-y-2">
                <label
                  htmlFor="login-password"
                  className="block text-[13px] font-[400] text-[#292A33] text-right"
                >
                  رمز عبور
                </label>
                <div className="relative">
                  <input
                    id="login-password"
                    type={showPassword ? "text" : "password"}
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    autoComplete="current-password"
                    className="w-full h-[48px] rounded-[10px] bg-[#F1F1FB] border border-transparent pr-4 pl-11 text-[14px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none transition-all"
                  />
                  <button
                    type="button"
                    onClick={() => setShowPassword((v) => !v)}
                    aria-label={showPassword ? "مخفی کردن رمز عبور" : "نمایش رمز عبور"}
                    className="absolute left-3 top-1/2 -translate-y-1/2 text-[#6F7285] hover:text-[#292A33] cursor-pointer p-1"
                  >
                    <EyeIcon visible={showPassword} />
                  </button>
                </div>
              </div>

              <div className="text-center">
                <button
                  type="button"
                  disabled={isBusy}
                  onClick={() => {
                    setErrorMsg("");
                    setStep("forgot-phone");
                  }}
                  className="text-[12px] font-[500] text-[#F57313] hover:underline cursor-pointer"
                >
                  فراموشی رمز عبور
                </button>
              </div>

              <div className="grid grid-cols-2 gap-3 pt-1">
                <button
                  type="submit"
                  disabled={isBusy}
                  className="h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[13px] font-[600] cursor-pointer transition-colors"
                >
                  {loginMutation.isPending ? "در حال ورود..." : "ورود"}
                </button>
                <button
                  type="button"
                  disabled={isBusy}
                  onClick={() => triggerSendOtp(normalizedPhone, "login", "login-otp")}
                  className="h-[46px] rounded-[10px] bg-white border border-[#E6E7EF] hover:border-[#F57313] text-[#292A33] hover:text-[#F57313] text-[12px] font-[500] cursor-pointer transition-colors px-2 disabled:opacity-60"
                >
                  {sendOtpMutation.isPending ? "در حال ارسال..." : "ورود با رمز یکبار مصرف"}
                </button>
              </div>
            </form>
          )}

          {/* STEP 2B: Login with OTP (ورود به حساب — Figma 794:6536) */}
          {step === "login-otp" && (
            <form onSubmit={handleOtpSubmit} className="space-y-5">
              <h1 className="text-[18px] font-[700] text-[#292A33] text-right">
                ورود به حساب
              </h1>

              <div className="space-y-2.5">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[13px] font-[400] text-[#292A33]">
                    کد فعالسازی
                  </span>
                  <button
                    type="button"
                    onClick={() => {
                      setErrorMsg("");
                      setDevCodeHint("");
                      setStep("phone");
                    }}
                    className="inline-flex items-center gap-1.5 text-[12px] font-[500] text-[#292A33] hover:text-[#F57313] cursor-pointer transition-colors"
                    title="ویرایش شماره همراه"
                  >
                    <span dir="ltr">{displayPersianPhone}</span>
                    <span className="w-[24px] h-[24px] rounded-[7px] bg-[#F1F1FB] flex items-center justify-center text-[#6F7285]">
                      <EditPencilIcon />
                    </span>
                  </button>
                </div>

                <OtpInputs value={otp} onChange={setOtp} disabled={isBusy} />
              </div>

              <div className="text-center text-[12px] text-[#6F7285]">
                {timer > 0 ? (
                  <span>
                    <span dir="ltr" className="text-[#F57313] font-[600] mx-1">
                      {formatPersianTimer(timer)}
                    </span>
                    تا ارسال مجدد رمز یکبار مصرف
                  </span>
                ) : (
                  <button
                    type="button"
                    disabled={isBusy}
                    onClick={() => triggerSendOtp(normalizedPhone, currentOtpPurpose, step)}
                    className="text-[#F57313] font-[600] hover:underline cursor-pointer disabled:opacity-60"
                  >
                    ارسال مجدد رمز یکبار مصرف
                  </button>
                )}
              </div>

              <div className="grid grid-cols-2 gap-3 pt-1">
                <button
                  type="submit"
                  disabled={isBusy}
                  className="h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[13px] font-[600] cursor-pointer transition-colors"
                >
                  {verifyOtpMutation.isPending ? "در حال بررسی..." : "ورود"}
                </button>
                <button
                  type="button"
                  disabled={isBusy}
                  onClick={() => {
                    setErrorMsg("");
                    setDevCodeHint("");
                    setStep("login-password");
                  }}
                  className="h-[46px] rounded-[10px] bg-white border border-[#E6E7EF] hover:border-[#F57313] text-[#292A33] hover:text-[#F57313] text-[12px] font-[500] cursor-pointer transition-colors"
                >
                  ورود با رمز عبور
                </button>
              </div>
            </form>
          )}

          {/* STEP 3A: SignUp OTP (ثبت‌نام — Figma 734:5786 / 775:6090) */}
          {step === "signup-otp" && (
            <form onSubmit={handleOtpSubmit} className="space-y-5">
              <div className="space-y-2 text-right">
                <h1 className="text-[18px] font-[700] text-[#292A33]">ثبت‌نام</h1>
                <p className="text-[12px] text-[#6F7285] leading-[22px]">
                  با شماره وارد شده در دای‌تک حساب ندارید، جهت ثبت‌نام کد فعالسازی را وارد نمایید!
                </p>
              </div>

              <div className="space-y-2.5">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[13px] font-[400] text-[#292A33]">
                    کد فعالسازی
                  </span>
                  <button
                    type="button"
                    onClick={() => {
                      setErrorMsg("");
                      setDevCodeHint("");
                      setStep("phone");
                    }}
                    className="inline-flex items-center gap-1.5 text-[12px] font-[500] text-[#292A33] hover:text-[#F57313] cursor-pointer transition-colors"
                    title="ویرایش شماره همراه"
                  >
                    <span dir="ltr">{displayPersianPhone}</span>
                    <span className="w-[24px] h-[24px] rounded-[7px] bg-[#F1F1FB] flex items-center justify-center text-[#6F7285]">
                      <EditPencilIcon />
                    </span>
                  </button>
                </div>

                <OtpInputs value={otp} onChange={setOtp} disabled={isBusy} />
              </div>

              <div className="text-center text-[12px] text-[#6F7285]">
                {timer > 0 ? (
                  <span>
                    <span dir="ltr" className="text-[#F57313] font-[600] mx-1">
                      {formatPersianTimer(timer)}
                    </span>
                    تا ارسال مجدد رمز یکبار مصرف
                  </span>
                ) : (
                  <button
                    type="button"
                    disabled={isBusy}
                    onClick={() => triggerSendOtp(normalizedPhone, "signup", "signup-otp")}
                    className="text-[#F57313] font-[600] hover:underline cursor-pointer disabled:opacity-60"
                  >
                    ارسال مجدد رمز یکبار مصرف
                  </button>
                )}
              </div>

              <button
                type="submit"
                disabled={isBusy}
                className="w-full h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[14px] font-[600] cursor-pointer transition-colors"
              >
                {verifyOtpMutation.isPending ? "در حال بررسی..." : "ورود"}
              </button>
            </form>
          )}

          {/* STEP 4A: Forgot Password Phone (فراموشی رمز عبور — Figma 802:11770) */}
          {step === "forgot-phone" && (
            <form onSubmit={handleForgotPhoneContinue} className="space-y-5">
              <div className="flex items-center justify-between">
                <h1 className="text-[18px] font-[700] text-[#292A33]">
                  فراموشی رمز عبور
                </h1>
                <button
                  type="button"
                  onClick={() => {
                    setErrorMsg("");
                    setStep("login-password");
                  }}
                  className="text-[12px] text-[#6F7285] hover:text-[#F57313] cursor-pointer"
                >
                  بازگشت
                </button>
              </div>

              <div className="space-y-2">
                <label
                  htmlFor="forgot-phone"
                  className="block text-[13px] font-[400] text-[#292A33] text-right"
                >
                  شماره همراه
                </label>
                <input
                  id="forgot-phone"
                  type="tel"
                  inputMode="tel"
                  dir="ltr"
                  value={toPersianDigits(phone)}
                  onChange={(e) => handlePhoneInputChange(e.target.value)}
                  placeholder="۰۹۱۲۳۴۵۶۷۸۹"
                  className="w-full h-[48px] rounded-[10px] bg-[#F1F1FB] border border-transparent px-4 text-[14px] text-[#292A33] text-left placeholder:text-[#9CA0B5] focus:bg-white focus:border-[#F57313] focus:outline-none transition-all"
                />
              </div>

              <button
                type="submit"
                disabled={isBusy}
                className="w-full h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[14px] font-[600] cursor-pointer transition-colors"
              >
                {sendOtpMutation.isPending ? "در حال ارسال..." : "ادامه"}
              </button>
            </form>
          )}

          {/* STEP 4B: Forgot Password OTP (فراموشی رمز عبور — Figma 802:11820) */}
          {step === "forgot-otp" && (
            <form onSubmit={handleOtpSubmit} className="space-y-5">
              <h1 className="text-[18px] font-[700] text-[#292A33] text-right">
                فراموشی رمز عبور
              </h1>

              <div className="space-y-2.5">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-[13px] font-[400] text-[#292A33]">
                    کد فعالسازی
                  </span>
                  <button
                    type="button"
                    onClick={() => {
                      setErrorMsg("");
                      setDevCodeHint("");
                      setStep("forgot-phone");
                    }}
                    className="inline-flex items-center gap-1.5 text-[12px] font-[500] text-[#292A33] hover:text-[#F57313] cursor-pointer transition-colors"
                    title="ویرایش شماره همراه"
                  >
                    <span dir="ltr">{displayPersianPhone}</span>
                    <span className="w-[24px] h-[24px] rounded-[7px] bg-[#F1F1FB] flex items-center justify-center text-[#6F7285]">
                      <EditPencilIcon />
                    </span>
                  </button>
                </div>

                <OtpInputs value={otp} onChange={setOtp} disabled={isBusy} />
              </div>

              <div className="text-center text-[12px] text-[#6F7285]">
                {timer > 0 ? (
                  <span>
                    <span dir="ltr" className="text-[#F57313] font-[600] mx-1">
                      {formatPersianTimer(timer)}
                    </span>
                    تا ارسال مجدد رمز یکبار مصرف
                  </span>
                ) : (
                  <button
                    type="button"
                    disabled={isBusy}
                    onClick={() => triggerSendOtp(normalizedPhone, "reset", "forgot-otp")}
                    className="text-[#F57313] font-[600] hover:underline cursor-pointer disabled:opacity-60"
                  >
                    ارسال مجدد رمز یکبار مصرف
                  </button>
                )}
              </div>

              <button
                type="submit"
                disabled={isBusy}
                className="w-full h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[14px] font-[600] cursor-pointer transition-colors"
              >
                {verifyOtpMutation.isPending ? "در حال بررسی..." : "ورود"}
              </button>
            </form>
          )}

          {/* STEP 3B / 4C: Create Password (ایجاد رمز عبور — Figma 734:5731 & 802:11883) */}
          {step === "create-password" && (
            <form onSubmit={handleCreatePasswordSubmit} className="space-y-4">
              <h1 className="text-[18px] font-[700] text-[#292A33] text-right">
                ایجاد رمز عبور
              </h1>

              <div className="space-y-2">
                <label
                  htmlFor="new-password"
                  className="block text-[13px] font-[400] text-[#292A33] text-right"
                >
                  رمز عبور
                </label>
                <div className="relative">
                  <input
                    id="new-password"
                    type={showNewPassword ? "text" : "password"}
                    value={newPassword}
                    onChange={(e) => setNewPassword(e.target.value)}
                    autoComplete="new-password"
                    className="w-full h-[48px] rounded-[10px] bg-[#F1F1FB] border border-transparent pr-4 pl-11 text-[14px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none transition-all"
                  />
                  <button
                    type="button"
                    onClick={() => setShowNewPassword((v) => !v)}
                    aria-label={showNewPassword ? "مخفی کردن رمز عبور" : "نمایش رمز عبور"}
                    className="absolute left-3 top-1/2 -translate-y-1/2 text-[#6F7285] hover:text-[#292A33] cursor-pointer p-1"
                  >
                    <EyeIcon visible={showNewPassword} />
                  </button>
                </div>
              </div>

              <div className="space-y-2">
                <label
                  htmlFor="confirm-password"
                  className="block text-[13px] font-[400] text-[#292A33] text-right"
                >
                  تکرار رمز عبور
                </label>
                <div className="relative">
                  <input
                    id="confirm-password"
                    type={showConfirmPassword ? "text" : "password"}
                    value={confirmPassword}
                    onChange={(e) => setConfirmPassword(e.target.value)}
                    autoComplete="new-password"
                    className="w-full h-[48px] rounded-[10px] bg-[#F1F1FB] border border-transparent pr-4 pl-11 text-[14px] text-[#292A33] focus:bg-white focus:border-[#F57313] focus:outline-none transition-all"
                  />
                  <button
                    type="button"
                    onClick={() => setShowConfirmPassword((v) => !v)}
                    aria-label={showConfirmPassword ? "مخفی کردن تکرار رمز" : "نمایش تکرار رمز"}
                    className="absolute left-3 top-1/2 -translate-y-1/2 text-[#6F7285] hover:text-[#292A33] cursor-pointer p-1"
                  >
                    <EyeIcon visible={showConfirmPassword} />
                  </button>
                </div>
              </div>

              {/* 4-segment Password Strength Meter — Matches Figma 734:5731 */}
              <PasswordStrengthMeter password={newPassword} />

              <button
                type="submit"
                disabled={isBusy}
                className="w-full h-[46px] mt-1 rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] disabled:opacity-60 text-white text-[14px] font-[600] cursor-pointer transition-colors"
              >
                {completeSignupMutation.isPending || resetPasswordMutation.isPending
                  ? "در حال ثبت..."
                  : "ثبت رمز عبور"}
              </button>
            </form>
          )}

          {/* STEP 3C: SignUp / Reset Success (خوش آمدید! — Figma 794:6665) */}
          {step === "success" && (
            <div className="space-y-6">
              <h1 className="text-[18px] font-[700] text-[#292A33] text-right">
                خوش آمدید!
              </h1>

              <div className="flex flex-col items-center justify-center gap-3 py-3 text-center">
                <div className="w-[34px] h-[34px] rounded-full bg-[#16A34A] text-white flex items-center justify-center shadow-xs">
                  <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.8" strokeLinecap="round" strokeLinejoin="round">
                    <polyline points="20 6 9 17 4 12" />
                  </svg>
                </div>
                <p className="text-[14px] font-[600] text-[#292A33]">
                  {flowOrigin === "forgot"
                    ? "رمز عبور شما با موفقیت تغییر یافت!"
                    : "ثبت‌نام شما با موفقیت کامل شد!"}
                </p>
                {isCheckoutRedirect && (
                  <p className="text-[12px] text-[#6F7285]">
                    در حال بازگشت به ادامه فرآیند خرید...
                  </p>
                )}
              </div>

              <div className="grid grid-cols-2 gap-3">
                <Link
                  href="/"
                  className="h-[46px] rounded-[10px] bg-white border border-[#E6E7EF] hover:border-[#F57313] text-[#292A33] hover:text-[#F57313] text-[13px] font-[500] flex items-center justify-center transition-colors"
                >
                  ورود به سایت
                </Link>
                <Link
                  href={redirectTo !== "/" ? redirectTo : "/profile"}
                  className="h-[46px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650a] text-white text-[13px] font-[600] flex items-center justify-center transition-colors"
                >
                  {isCheckoutRedirect
                    ? "ادامه فرآیند خرید"
                    : redirectTo !== "/"
                    ? "ادامه"
                    : "تکمیل اطلاعات کاربری"}
                </Link>
              </div>
            </div>
          )}
        </div>
      </main>

      {/* Minimal Auth Footer — Matches Figma 734:5182 */}
      <footer className="w-full max-w-[400px] pt-6 flex flex-col items-center gap-3 text-center">
        <div className="space-y-1 text-[11px] sm:text-[12px] text-[#8E91A4]">
          <p>تمامی حقوق مادی و معنوی متعلق به مجموعه‌ی دای‌تک می‌باشد</p>
          <p>دای‌تک ۱۴۰۳ - ۱۴۰۵</p>
        </div>
        <div className="flex items-center justify-center gap-4 pt-1">
          {loginSocialLinks.map((item) => (
            <a
              key={item.id || item.platform}
              href={item.url}
              target="_blank"
              rel="noopener noreferrer"
              aria-label={item.title || item.platform}
              title={item.title || item.platform}
              className="inline-flex items-center justify-center text-[#292A33] hover:text-[#F57313] hover:scale-110 transition-all"
            >
              <SocialIcon name={item.platform || item.id} size={20} />
            </a>
          ))}
        </div>
      </footer>
    </div>
  );
}

export default function LoginPage() {
  return (
    <Suspense
      fallback={
        <div className="min-h-screen min-h-[100dvh] bg-white flex items-center justify-center text-sm text-[#6F7285] yekanImp">
          در حال بارگذاری...
        </div>
      }
    >
      <AuthPageContent />
    </Suspense>
  );
}

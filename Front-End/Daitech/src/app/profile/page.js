"use client";

import React, { Suspense, useEffect, useMemo, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import Info from "./info";
import Orders from "./orders";
import Addresses from "./addresses";
import Favorite from "./favorite";
import GiftCards from "./gift";
import Wallet from "./wallet";
import CustomerClub from "./club";
import ProfileSidebar from "../../../components/profile/ProfileSidebar";
import {
  DEMO_USER,
  DEMO_WALLET_TRANSACTIONS,
  resolveClubProgress,
} from "../../../components/profile/profileDemoData";
import { useCurrentUser, useLogout } from "@/hooks/useAuth";
import { useCheckoutExtras } from "@/hooks/useCheckout";
import {
  useWallet,
  useChargeWallet,
  useCustomerClub,
} from "@/hooks/useProfileData";

const VALID_TABS = new Set([
  "info",
  "orders",
  "favorites",
  "addresses",
  "gift",
  "wallet",
  "club",
]);

function ProfileContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { data: apiUser, isLoading } = useCurrentUser();
  const { data: checkoutExtras } = useCheckoutExtras();
  const logout = useLogout();

  const tabParam = searchParams.get("tab") || "info";
  const activeTab = VALID_TABS.has(tabParam) ? tabParam : "info";
  const allowDemoPreview = process.env.NODE_ENV !== "production";
  const demoParam = allowDemoPreview ? searchParams.get("demo") : null; // "filled" | "empty" | null
  const orderIdParam = searchParams.get("orderId");
  const viewParam = searchParams.get("view") || ""; // "add" | "success"
  const amountParam = Number(searchParams.get("amount") || 0);

  const isDemoPreview = Boolean(
    allowDemoPreview &&
      (demoParam === "filled" ||
        demoParam === "empty" ||
        orderIdParam === "demo" ||
        (!apiUser && (viewParam === "add" || viewParam === "success")))
  );
  const demoState = demoParam === "empty" ? "empty" : "filled";
  const isLiveUser = Boolean(apiUser) && !demoParam;

  const { data: liveWallet } = useWallet(isLiveUser);
  const chargeWallet = useChargeWallet();
  const { data: liveClub } = useCustomerClub(isLiveUser);

  const [demoUser, setDemoUser] = useState(DEMO_USER);
  const [addedWalletDelta, setAddedWalletDelta] = useState(0);
  const [addedTransactions, setAddedTransactions] = useState([]);
  const [walletChargeError, setWalletChargeError] = useState("");
  const [lastChargedAmount, setLastChargedAmount] = useState(
    viewParam === "success" && amountParam > 0 ? amountParam : 0
  );

  useEffect(() => {
    if (viewParam === "success" && amountParam > 0) {
      setLastChargedAmount(amountParam);
    } else if (viewParam !== "success" && lastChargedAmount > 0 && activeTab !== "wallet") {
      setLastChargedAmount(0);
    }
  }, [viewParam, amountParam, activeTab, lastChargedAmount]);

  useEffect(() => {
    if (!isLoading && !apiUser && !isDemoPreview) {
      const currentQuery = searchParams.toString();
      const target = currentQuery ? `/profile?${currentQuery}` : "/profile";
      router.replace(`/login?redirect=${encodeURIComponent(target)}`);
    }
  }, [isLoading, apiUser, isDemoPreview, router, searchParams]);

  const effectiveUser = apiUser || (isDemoPreview ? demoUser : null);

  const loyaltyPoints = useMemo(() => {
    if (isDemoPreview && !apiUser) return demoUser.loyaltyPoints;
    if (typeof liveClub?.points === "number") return liveClub.points;
    const fromExtras = Number(
      checkoutExtras?.loyalty?.pointsBalance ?? checkoutExtras?.loyalty?.points
    );
    if (Number.isFinite(fromExtras) && fromExtras > 0) return fromExtras;
    return Number(apiUser?.loyaltyPoints ?? apiUser?.pointsBalance ?? 0);
  }, [isDemoPreview, apiUser, demoUser.loyaltyPoints, liveClub, checkoutExtras]);

  const clubProgress = useMemo(() => {
    if (isLiveUser && liveClub?.currentTier) {
      return liveClub;
    }
    return resolveClubProgress(loyaltyPoints);
  }, [isLiveUser, liveClub, loyaltyPoints]);

  const navigateProfile = (nextTab, extra = {}) => {
    const params = new URLSearchParams();
    params.set("tab", nextTab);
    if (demoParam) params.set("demo", demoParam);
    else if (isDemoPreview && !apiUser) params.set("demo", "filled");
    if (extra.orderId) params.set("orderId", String(extra.orderId));
    if (extra.view) params.set("view", String(extra.view));
    router.replace(`/profile?${params.toString()}`, { scroll: false });
  };

  const handleWalletCharge = async (amount, sourceLabel = "پرداخت آنلاین", alreadyPersisted = false) => {
    setWalletChargeError("");
    if (isLiveUser && !alreadyPersisted) {
      try {
        const res = await chargeWallet.mutateAsync({ amount, description: sourceLabel });
        if (res?.requiresGatewayRedirect && res?.paymentRedirectUrl) {
          if (/^https?:\/\//i.test(res.paymentRedirectUrl)) {
            window.location.assign(res.paymentRedirectUrl);
          } else {
            router.push(res.paymentRedirectUrl);
          }
          return;
        }
      } catch (err) {
        setWalletChargeError(
          err?.response?.data?.message || "خطا در اتصال به درگاه پرداخت. لطفاً مجدداً تلاش کنید."
        );
        return;
      }
    } else if (!isLiveUser) {
      setAddedWalletDelta((prev) => prev + amount);
      setAddedTransactions((prev) => [
        {
          id: `charge-${Date.now()}`,
          type: "credit",
          label: "افزایش اعتبار",
          amount,
          dateTime: "هم‌اکنون / امروز",
          description: sourceLabel,
          orderId: null,
        },
        ...prev,
      ]);
    }
    setLastChargedAmount(amount);
    if (activeTab === "wallet") {
      navigateProfile("wallet", { view: "success" });
    }
  };

  const handleLogout = async () => {
    if (apiUser) {
      await logout.mutateAsync();
    }
    router.push("/");
  };

  if (!isDemoPreview && (isLoading || !apiUser)) {
    return (
      <div className="max-w-[1340px] mx-auto px-4 py-16 text-center text-[#6F7285] text-[13px] yekanImp">
        در حال بارگذاری اطلاعات حساب کاربری...
      </div>
    );
  }

  const sidebarWalletBalance = isLiveUser
    ? Number(liveWallet?.balance ?? apiUser?.walletBalance ?? 0)
    : (demoState === "empty" ? 0 : DEMO_USER.walletBalance) + addedWalletDelta;

  const displayedTransactions = isLiveUser
    ? Array.isArray(liveWallet?.transactions)
      ? liveWallet.transactions
      : []
    : [
        ...addedTransactions,
        ...(isDemoPreview && demoState === "filled"
          ? DEMO_WALLET_TRANSACTIONS
          : []),
      ];

  return (
    <div className="w-full max-w-[1340px] mx-auto px-4 py-6 sm:py-8 yekanImp" dir="rtl">
      <div className="w-full flex flex-col lg:flex-row items-start gap-[20px]">
        {/* Right Sidebar — 255px on Desktop (Figma 796:11001) */}
        <ProfileSidebar
          activeTab={activeTab}
          onSelectTab={(tab) => navigateProfile(tab)}
          onQuickChargeWallet={() => navigateProfile("wallet", { view: "add" })}
          onLogout={handleLogout}
          user={effectiveUser}
          walletBalance={sidebarWalletBalance}
          tierLabel={
            isDemoPreview && !apiUser
              ? DEMO_USER.sidebarTierName
              : clubProgress.currentTier.name
          }
          tierBadge={
            isDemoPreview && !apiUser
              ? "/images/profile/tier-bronze.svg"
              : clubProgress.currentTier.badge
          }
          tierPillBg={
            isDemoPreview && !apiUser
              ? "#FFF1EB"
              : clubProgress.currentTier.pillBg
          }
          tierTextColor={
            isDemoPreview && !apiUser
              ? "#DD7E4B"
              : clubProgress.currentTier.color
          }
        />

        {/* Main Content Card — Exact Figma 20px radius, 30px padding, #E6E7EF border */}
        <main className="flex-1 min-w-0 w-full bg-white border border-[#E6E7EF] rounded-[20px] p-5 sm:p-[30px] min-h-[530px] flex flex-col">
          {activeTab === "info" && (
            <Info
              user={effectiveUser}
              demoMode={isDemoPreview && !apiUser}
              onDemoUserUpdate={setDemoUser}
            />
          )}

          {activeTab === "orders" && (
            <Orders
              demoMode={isDemoPreview}
              demoState={demoState}
              selectedOrderId={orderIdParam}
              onSelectOrder={(id) =>
                id
                  ? navigateProfile("orders", { orderId: id })
                  : navigateProfile("orders")
              }
            />
          )}

          {activeTab === "favorites" && (
            <Favorite
              key={`favorites-${demoState}`}
              demoMode={isDemoPreview}
              demoState={demoState}
            />
          )}

          {activeTab === "addresses" && (
            <Addresses
              key={`addresses-${demoState}`}
              demoMode={isDemoPreview}
              demoState={demoState}
            />
          )}

          {activeTab === "gift" && (
            <GiftCards
              key={`gift-${demoState}-${viewParam}`}
              demoMode={!isLiveUser}
              demoState={demoState}
              initialView={viewParam}
              onCreditWallet={(amount, label, alreadyPersisted = false) =>
                handleWalletCharge(amount, label, alreadyPersisted)
              }
            />
          )}

          {activeTab === "wallet" && (
            <Wallet
              balance={sidebarWalletBalance}
              transactions={displayedTransactions}
              view={
                viewParam === "add"
                  ? "add"
                  : viewParam === "success"
                  ? "success"
                  : "main"
              }
              lastChargedAmount={lastChargedAmount}
              isSubmitting={chargeWallet.isPending}
              chargeError={walletChargeError}
              onChangeView={(nextView) => {
                setWalletChargeError("");
                return nextView === "main"
                  ? navigateProfile("wallet")
                  : navigateProfile("wallet", { view: nextView });
              }}
              onChargeSuccess={(amount) =>
                handleWalletCharge(amount, "پرداخت آنلاین")
              }
              onOpenOrder={(orderId) =>
                navigateProfile("orders", { orderId })
              }
            />
          )}

          {activeTab === "club" && (
            <CustomerClub points={loyaltyPoints} clubData={isLiveUser ? liveClub : null} />
          )}
        </main>
      </div>
    </div>
  );
}

export default function ProfilePage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-[1340px] mx-auto px-4 py-16 text-center text-[#6F7285] text-[13px] yekanImp">
          در حال بارگذاری...
        </div>
      }
    >
      <ProfileContent />
    </Suspense>
  );
}

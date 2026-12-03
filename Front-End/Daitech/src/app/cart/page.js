"use client";

import React, { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import solarDelivery from "../../../public/images/icon/solar-delivery.svg";
import {
  useCart,
  useAddToCart,
  useUpdateCartItem,
  useRemoveCartItem,
  useWishlist,
  useToggleWishlist,
} from "@/hooks/useStorefront";
import { useCurrentUser } from "@/hooks/useAuth";
import {
  useAddresses,
  useCreateAddress,
  useDeleteAddress,
  useShippingMethods,
  useValidateCoupon,
  useValidateGiftCard,
  useCheckoutExtras,
  usePlaceOrder,
  useClearCart,
} from "@/hooks/useCheckout";

const STEPS = [
  { key: "basket", num: "۱", label: "سبد خرید" },
  { key: "shipping", num: "۲", label: "اطلاعات ارسال" },
  { key: "payment", num: "۳", label: "پرداخت" },
];

const DELIVERY_SLOTS = [
  "فردا — ۹ صبح تا ۱۴",
  "فردا — ۱۴ تا ۲۱",
  "پس‌فردا — ۹ صبح تا ۱۴",
  "پس‌فردا — ۱۴ تا ۲۱",
];

export default function CartPage() {
  const { data: cartData, isLoading: cartLoading } = useCart();
  const addToCart = useAddToCart();
  const updateCartItem = useUpdateCartItem();
  const removeCartItem = useRemoveCartItem();
  const clearCart = useClearCart();
  const { data: wishlistData } = useWishlist();
  const toggleWishlist = useToggleWishlist();

  const { data: currentUser } = useCurrentUser();
  const { data: addresses = [], isLoading: addressesLoading } = useAddresses();
  const createAddress = useCreateAddress();
  const deleteAddress = useDeleteAddress();
  const { data: shippingMethods = [] } = useShippingMethods();
  const { data: extrasData } = useCheckoutExtras();
  const validateCoupon = useValidateCoupon();
  const validateGiftCard = useValidateGiftCard();
  const placeOrder = usePlaceOrder();

  const [step, setStep] = useState("basket"); // basket | shipping | payment | success
  const [errorMsg, setErrorMsg] = useState("");

  // Buyer info state (Figma Step 2)
  const [buyerType, setBuyerType] = useState("individual");
  const [buyerInfo, setBuyerInfo] = useState({
    firstName: "",
    lastName: "",
    nationalCode: "",
    company: "",
    economicCode: "",
  });

  // Shipping (Ship To) state
  const [selectedAddressId, setSelectedAddressId] = useState(null);
  const [showNewAddressForm, setShowNewAddressForm] = useState(false);
  const [newAddr, setNewAddr] = useState({
    firstName: "",
    lastName: "",
    phoneNumber: "",
    province: "تهران",
    city: "تهران",
    address1: "",
    zipPostalCode: "",
  });

  // Billing (Bill To) state — completely separate from Ship To when unchecked
  const [billingSameAsShipping, setBillingSameAsShipping] = useState(true);
  const [selectedBillingAddressId, setSelectedBillingAddressId] = useState(null);
  const [showNewBillingForm, setShowNewBillingForm] = useState(false);
  const [newBillingAddr, setNewBillingAddr] = useState({
    firstName: "",
    lastName: "",
    phoneNumber: "",
    province: "تهران",
    city: "تهران",
    address1: "",
    zipPostalCode: "",
    company: "",
    nationalCode: "",
  });

  const [shippingMethodId, setShippingMethodId] = useState("post");
  const [deliveryDate, setDeliveryDate] = useState(DELIVERY_SLOTS[0]);
  const [shippingNotes, setShippingNotes] = useState("");

  // Payment, Coupon & Gift Card state (Figma Step 3)
  const [paymentMethod, setPaymentMethod] = useState("online"); // online | wallet | snapppay | cod
  const [paymentGateway, setPaymentGateway] = useState("behpardakht"); // behpardakht | saman
  const [couponInput, setCouponInput] = useState("");
  const [appliedCoupon, setAppliedCoupon] = useState(null);
  const [couponMsg, setCouponMsg] = useState(null);
  const [giftCardInput, setGiftCardInput] = useState("");
  const [appliedGiftCard, setAppliedGiftCard] = useState(null);
  const [giftCardMsg, setGiftCardMsg] = useState(null);

  // Completed order receipt
  const [completedOrder, setCompletedOrder] = useState(null);

  const items = cartData?.items || [];
  const totalItems = cartData?.totalItems || 0;
  const subtotal = Number(cartData?.totalPrice || 0);
  const productDiscount = Number(cartData?.totalDiscount || 0);
  const wishlistIds = wishlistData?.productIds || [];

  const loyalty = extrasData?.loyalty || {
    tierName: "سطح برنزی",
    pointsBalance: 0,
    estimatedPoints: subtotal > 0 ? Math.max(1, Math.floor(subtotal / 1000000)) : 0,
    tierDiscount: subtotal >= 1000000 ? 50000 : 0,
  };
  const upsells = extrasData?.upsells || [];
  const recommended = extrasData?.recommended || [];

  // Pre-fill buyer & address form with logged-in user info
  useEffect(() => {
    if (!currentUser) return;
    setBuyerInfo((prev) => ({
      firstName: prev.firstName || currentUser.firstName || "",
      lastName: prev.lastName || currentUser.lastName || "",
      nationalCode: prev.nationalCode || currentUser.nationalCode || "",
      company: prev.company || currentUser.company || "",
      economicCode: prev.economicCode || currentUser.economicCode || "",
    }));
    setNewAddr((prev) => ({
      ...prev,
      firstName: prev.firstName || currentUser.firstName || "",
      lastName: prev.lastName || currentUser.lastName || "",
      phoneNumber: prev.phoneNumber || currentUser.phone || "",
    }));
    setNewBillingAddr((prev) => ({
      ...prev,
      firstName: prev.firstName || currentUser.firstName || "",
      lastName: prev.lastName || currentUser.lastName || "",
      phoneNumber: prev.phoneNumber || currentUser.phone || "",
      company: prev.company || currentUser.company || "",
      nationalCode: prev.nationalCode || currentUser.nationalCode || "",
    }));
    if (currentUser.useLegalInfo) setBuyerType("legal");
  }, [currentUser]);

  // Auto-select first saved address
  useEffect(() => {
    if (addresses.length > 0 && !selectedAddressId) {
      setSelectedAddressId(addresses[0].id);
      setShowNewAddressForm(false);
    } else if (!addressesLoading && addresses.length === 0) {
      setShowNewAddressForm(true);
    }
  }, [addresses, addressesLoading, selectedAddressId]);

  const activeShippingMethod = useMemo(() => {
    return (
      shippingMethods.find((m) => m.id === shippingMethodId) || {
        id: "post",
        title: "ارسال با پست پیشتاز",
        cost: 100000,
      }
    );
  }, [shippingMethods, shippingMethodId]);

  const shippingCost = step === "basket" ? 0 : Number(activeShippingMethod.cost || 0);
  const clubDiscount = Number(loyalty.tierDiscount || 0);
  const couponDiscount = Number(appliedCoupon?.discountAmount || 0);
  const giftCardDiscount = Number(appliedGiftCard?.appliedAmount || 0);
  const finalPayable = Math.max(
    0,
    subtotal + shippingCost - clubDiscount - couponDiscount - giftCardDiscount
  );

  const selectedAddress = addresses.find((a) => a.id === selectedAddressId) || null;
  const selectedBillingAddress = billingSameAsShipping
    ? selectedAddress
    : addresses.find((a) => a.id === selectedBillingAddressId) || null;

  const handleSaveNewAddress = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    if (!newAddr.firstName.trim() || !newAddr.phoneNumber.trim() || !newAddr.address1.trim()) {
      setErrorMsg("لطفاً نام تحویل‌گیرنده (Ship To)، شماره تماس و نشانی کامل پستی را وارد کنید.");
      return;
    }
    try {
      const saved = await createAddress.mutateAsync(newAddr);
      if (saved?.id) {
        setSelectedAddressId(saved.id);
        setShowNewAddressForm(false);
      }
    } catch (err) {
      setErrorMsg(err?.response?.data?.message || "خطا در ذخیره آدرس تحویل‌گیرنده.");
    }
  };

  const handleSaveNewBillingAddress = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    if (
      !newBillingAddr.firstName.trim() ||
      !newBillingAddr.phoneNumber.trim() ||
      !newBillingAddr.address1.trim()
    ) {
      setErrorMsg("لطفاً نام شخص/شرکت صورت‌حساب (Bill To)، شماره تماس و نشانی کامل را وارد کنید.");
      return;
    }
    try {
      const saved = await createAddress.mutateAsync({
        ...newBillingAddr,
        company: buyerType === "legal" ? newBillingAddr.company || buyerInfo.company : "",
        nationalCode: newBillingAddr.nationalCode || buyerInfo.nationalCode,
      });
      if (saved?.id) {
        setSelectedBillingAddressId(saved.id);
        setShowNewBillingForm(false);
      }
    } catch (err) {
      setErrorMsg(err?.response?.data?.message || "خطا در ذخیره آدرس صورت‌حساب.");
    }
  };

  const handleApplyCoupon = async (e) => {
    e.preventDefault();
    setCouponMsg(null);
    if (!couponInput.trim()) return;
    try {
      const res = await validateCoupon.mutateAsync({
        code: couponInput.trim(),
        subtotal,
      });
      setAppliedCoupon(res);
      setCouponMsg({ ok: true, text: res.message || "کد تخفیف اعمال شد." });
    } catch (err) {
      setAppliedCoupon(null);
      setCouponMsg({
        ok: false,
        text: err?.response?.data?.message || "کد تخفیف معتبر نیست.",
      });
    }
  };

  const handleApplyGiftCard = async (e) => {
    e.preventDefault();
    setGiftCardMsg(null);
    if (!giftCardInput.trim()) return;
    try {
      const maxRemaining = Math.max(0, subtotal + shippingCost - clubDiscount - couponDiscount);
      const res = await validateGiftCard.mutateAsync({
        code: giftCardInput.trim(),
        subtotal: maxRemaining,
      });
      setAppliedGiftCard(res);
      setGiftCardMsg({ ok: true, text: res.message || "کارت هدیه اعمال شد." });
    } catch (err) {
      setAppliedGiftCard(null);
      setGiftCardMsg({
        ok: false,
        text: err?.response?.data?.message || "کد کارت هدیه معتبر نیست.",
      });
    }
  };

  const handleProceedFromShipping = async () => {
    setErrorMsg("");
    let shipId = selectedAddressId;

    if (!shipId) {
      if (!newAddr.firstName.trim() || !newAddr.phoneNumber.trim() || !newAddr.address1.trim()) {
        setErrorMsg("لطفاً آدرس تحویل‌گیرنده (Ship To) را انتخاب یا فرم آن را کامل کنید.");
        return;
      }
      try {
        const saved = await createAddress.mutateAsync(newAddr);
        shipId = saved?.id;
        setSelectedAddressId(shipId);
        setShowNewAddressForm(false);
      } catch (err) {
        setErrorMsg(err?.response?.data?.message || "خطا در ثبت آدرس تحویل‌گیرنده.");
        return;
      }
    }

    if (!billingSameAsShipping) {
      let billId = selectedBillingAddressId;
      if (!billId) {
        if (
          !newBillingAddr.firstName.trim() ||
          !newBillingAddr.phoneNumber.trim() ||
          !newBillingAddr.address1.trim()
        ) {
          setErrorMsg(
            "لطفاً آدرس صورت‌حساب (Bill To) را انتخاب یا فرم آدرس صورت‌حساب جدید را کامل کنید."
          );
          return;
        }
        try {
          const savedBill = await createAddress.mutateAsync({
            ...newBillingAddr,
            company: buyerType === "legal" ? newBillingAddr.company || buyerInfo.company : "",
            nationalCode: newBillingAddr.nationalCode || buyerInfo.nationalCode,
          });
          billId = savedBill?.id;
          setSelectedBillingAddressId(billId);
          setShowNewBillingForm(false);
        } catch (err) {
          setErrorMsg(err?.response?.data?.message || "خطا در ثبت آدرس صورت‌حساب.");
          return;
        }
      }
    }

    setStep("payment");
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const handlePlaceOrder = async () => {
    setErrorMsg("");
    if (!selectedAddressId) {
      setErrorMsg("آدرس تحویل‌گیرنده (Ship To) انتخاب نشده است.");
      setStep("shipping");
      return;
    }
    if (!billingSameAsShipping && !selectedBillingAddressId) {
      setErrorMsg("آدرس صورت‌حساب (Bill To) انتخاب نشده است.");
      setStep("shipping");
      return;
    }

    try {
      const order = await placeOrder.mutateAsync({
        addressId: selectedAddressId,
        shippingAddressId: selectedAddressId,
        billingSameAsShipping,
        billingAddressId: billingSameAsShipping ? null : selectedBillingAddressId,
        shippingMethodId,
        paymentMethod,
        paymentGateway,
        couponCode: appliedCoupon?.code || "",
        giftCardCode: appliedGiftCard?.code || "",
        buyerType,
        buyerInfo,
        deliveryDate,
        shippingNotes,
      });
      setCompletedOrder(order);
      setStep("success");
      window.scrollTo({ top: 0, behavior: "smooth" });
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "خطا در ثبت سفارش. لطفاً دوباره تلاش کنید."
      );
    }
  };

  // STEP 4: Order Confirmation Receipt
  if (step === "success" && completedOrder) {
    return (
      <div className="max-w-[920px] mx-auto px-4 py-10 space-y-6 yekanImp">
        <div className="bg-white border border-green-200 rounded-[20px] p-7 sm:p-8 text-center space-y-4 shadow-xs">
          <div className="w-16 h-16 mx-auto rounded-full bg-green-100 text-green-600 flex items-center justify-center text-3xl font-bold">
            ✓
          </div>
          <h1 className="text-[20px] font-[700] text-[#292A33]">
            سفارش شما با موفقیت ثبت شد!
          </h1>
          <p className="text-[13px] text-[#6F7285]">
            کد پیگیری سفارش شما در سیستم دای‌تک ثبت شده و در حال آماده‌سازی است.
          </p>

          <div className="inline-flex flex-wrap items-center justify-center gap-4 bg-[#F9F9FD] border border-[#E6E7EF] rounded-[14px] px-5 py-3 text-[13px] faNum">
            <div>
              <span className="text-[#6F7285]">شماره سفارش: </span>
              <strong className="text-[#F57313]">{completedOrder.orderNumber}</strong>
            </div>
            <span className="text-[#E6E7EF]">|</span>
            <div>
              <span className="text-[#6F7285]">وضعیت سفارش: </span>
              <strong className="text-[#292A33]">{completedOrder.orderStatus}</strong>
            </div>
            <span className="text-[#E6E7EF]">|</span>
            <div>
              <span className="text-[#6F7285]">وضعیت پرداخت: </span>
              <strong className="text-green-600">{completedOrder.paymentStatus}</strong>
            </div>
            {Number(completedOrder.earnedPoints || 0) > 0 && (
              <>
                <span className="text-[#E6E7EF]">|</span>
                <div className="text-[#F57313] font-[600]">
                  +{completedOrder.earnedPoints} امتیاز باشگاه مشتریان
                </div>
              </>
            )}
          </div>
        </div>

        <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-5">
          <h2 className="text-[16px] font-[600] text-[#292A33] border-b border-[#E6E7EF] pb-3">
            جزئیات سفارش
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4 text-[13px]">
            <div className="bg-[#F9F9FD] rounded-[12px] p-4 space-y-1.5 border border-[#E6E7EF]/60">
              <p className="text-[#F57313] text-[12px] font-[600]">
                تحویل‌گیرنده و آدرس ارسال (Ship To)
              </p>
              <p className="font-[600] text-[#292A33]">
                {(completedOrder.shippingAddress || completedOrder.address)?.receiver} —{" "}
                <span className="faNum">
                  {(completedOrder.shippingAddress || completedOrder.address)?.phoneNumber}
                </span>
              </p>
              <p className="text-[#6F7285] leading-6">
                {(completedOrder.shippingAddress || completedOrder.address)?.province
                  ? `${(completedOrder.shippingAddress || completedOrder.address).province}، `
                  : ""}
                {(completedOrder.shippingAddress || completedOrder.address)?.city}،{" "}
                {(completedOrder.shippingAddress || completedOrder.address)?.address1}
              </p>
              {(completedOrder.shippingAddress || completedOrder.address)?.zipPostalCode && (
                <p className="text-[12px] text-[#6F7285] faNum">
                  کد پستی:{" "}
                  {(completedOrder.shippingAddress || completedOrder.address).zipPostalCode}
                </p>
              )}
            </div>

            <div className="bg-[#F9F9FD] rounded-[12px] p-4 space-y-1.5 border border-[#E6E7EF]/60">
              <p className="text-[#292A33] text-[12px] font-[600]">
                صورت‌حساب و صدور فاکتور (Bill To)
              </p>
              <p className="font-[600] text-[#292A33]">
                {(completedOrder.billingAddress || completedOrder.address)?.receiver} —{" "}
                <span className="faNum">
                  {(completedOrder.billingAddress || completedOrder.address)?.phoneNumber}
                </span>
              </p>
              {(completedOrder.billingAddress || completedOrder.address)?.company && (
                <p className="text-[12px] text-[#292A33]">
                  شرکت: {(completedOrder.billingAddress || completedOrder.address).company}
                </p>
              )}
              <p className="text-[#6F7285] leading-6">
                {(completedOrder.billingAddress || completedOrder.address)?.province
                  ? `${(completedOrder.billingAddress || completedOrder.address).province}، `
                  : ""}
                {(completedOrder.billingAddress || completedOrder.address)?.city}،{" "}
                {(completedOrder.billingAddress || completedOrder.address)?.address1}
              </p>
            </div>

            <div className="bg-[#F9F9FD] rounded-[12px] p-4 space-y-1.5 border border-[#E6E7EF]/60">
              <p className="text-[#6F7285] text-[12px] font-[600]">نحوه ارسال و پرداخت</p>
              <p className="font-[600] text-[#292A33]">{completedOrder.shippingMethod}</p>
              <p className="text-[#6F7285]">{completedOrder.paymentMethod}</p>
              {completedOrder.notes && (
                <p className="text-[12px] text-[#6F7285]">{completedOrder.notes}</p>
              )}
            </div>
          </div>

          <div className="divide-y divide-[#E6E7EF]/70">
            {(completedOrder.items || []).map((it, idx) => (
              <div key={idx} className="py-3 flex items-center justify-between gap-3">
                <div className="flex items-center gap-3 min-w-0">
                  <img
                    src={it.image || "/images/blog1.png"}
                    alt={it.title}
                    className="w-12 h-12 rounded-[8px] object-contain bg-[#F9F9FD] p-1 border border-[#E6E7EF]/60 shrink-0"
                  />
                  <div className="min-w-0">
                    <p className="text-[13px] font-[500] text-[#292A33] truncate">{it.title}</p>
                    <p className="text-[11px] text-[#6F7285] faNum">
                      تعداد: {it.quantity}
                      {it.variantLabel ? ` • ${it.variantLabel}` : ""}
                    </p>
                  </div>
                </div>
                <span className="text-[13px] font-[600] text-[#292A33] faNum shrink-0">
                  {Number(it.lineTotal || 0).toLocaleString()} تومان
                </span>
              </div>
            ))}
          </div>

          <div className="border-t border-[#E6E7EF] pt-4 space-y-2 text-[13px] faNum">
            <div className="flex justify-between text-[#6F7285]">
              <span>جمع کالاها</span>
              <span>{Number(completedOrder.subtotal || 0).toLocaleString()} تومان</span>
            </div>
            <div className="flex justify-between text-[#6F7285]">
              <span>هزینه ارسال</span>
              <span>
                {Number(completedOrder.shippingCost || 0) > 0
                  ? `${Number(completedOrder.shippingCost).toLocaleString()} تومان`
                  : "رایگان / پس‌کرایه"}
              </span>
            </div>
            {Number(completedOrder.clubDiscount || 0) > 0 && (
              <div className="flex justify-between text-green-600">
                <span>تخفیف رتبه باشگاه مشتریان</span>
                <span>− {Number(completedOrder.clubDiscount).toLocaleString()} تومان</span>
              </div>
            )}
            {Number(completedOrder.couponDiscount || 0) > 0 && (
              <div className="flex justify-between text-green-600">
                <span>تخفیف کد تخفیف</span>
                <span>− {Number(completedOrder.couponDiscount).toLocaleString()} تومان</span>
              </div>
            )}
            {Number(completedOrder.giftCardDiscount || 0) > 0 && (
              <div className="flex justify-between text-green-600">
                <span>کارت هدیه اعمال‌شده</span>
                <span>− {Number(completedOrder.giftCardDiscount).toLocaleString()} تومان</span>
              </div>
            )}
            <div className="flex justify-between text-[15px] font-[700] text-[#F57313] pt-2 border-t border-[#E6E7EF]">
              <span>مبلغ نهایی سفارش</span>
              <span>{Number(completedOrder.total || 0).toLocaleString()} تومان</span>
            </div>
          </div>

          <div className="flex flex-wrap justify-center gap-3 pt-2">
            <Link
              href="/profile?tab=orders"
              className="px-6 py-2.5 rounded-[10px] bg-[#F57313] hover:bg-[#e2650c] text-white text-[13px] font-[500]"
            >
              مشاهده در تاریخچه سفارشات
            </Link>
            <Link
              href="/store"
              className="px-6 py-2.5 rounded-[10px] border border-[#E6E7EF] hover:border-[#F57313] text-[#292A33] text-[13px]"
            >
              ادامه خرید در فروشگاه
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="max-w-[1340px] mx-auto px-4 py-8 space-y-6 yekanImp">
      {/* Stepper */}
      <div className="bg-white border border-[#E6E7EF] rounded-[16px] p-4 flex flex-wrap items-center justify-center gap-2 sm:gap-4">
        {STEPS.map((s, idx) => {
          const stepIndex = STEPS.findIndex((x) => x.key === step);
          const isCurrent = s.key === step;
          const isDone = idx < stepIndex;
          const canJump = idx <= stepIndex && items.length > 0;
          return (
            <React.Fragment key={s.key}>
              <button
                type="button"
                disabled={!canJump}
                onClick={() => canJump && setStep(s.key)}
                className={`flex items-center gap-2 px-4 py-2 rounded-[10px] text-[13px] transition-all ${
                  isCurrent
                    ? "bg-[#FFF3EB] border border-[#F57313] text-[#F57313] font-[600]"
                    : isDone
                    ? "bg-green-50 border border-green-200 text-green-700 cursor-pointer"
                    : "bg-[#F9F9FD] border border-[#E6E7EF] text-[#6F7285]"
                }`}
              >
                <span className="w-6 h-6 rounded-full bg-white border border-current flex items-center justify-center text-[11px] font-bold">
                  {isDone ? "✓" : s.num}
                </span>
                <span>{s.label}</span>
              </button>
              {idx < STEPS.length - 1 && (
                <div className="hidden sm:block w-10 h-[2px] bg-[#E6E7EF]" />
              )}
            </React.Fragment>
          );
        })}
      </div>

      {errorMsg && (
        <div className="bg-red-50 border border-red-200 text-red-600 rounded-[12px] px-4 py-3 text-[13px]">
          {errorMsg}
        </div>
      )}

      {cartLoading ? (
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-20 text-center text-[#6F7285]">
          در حال بارگذاری سبد خرید...
        </div>
      ) : items.length === 0 ? (
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-20 px-4 text-center space-y-4">
          <p className="text-[18px] font-[600] text-[#292A33]">سبد خرید شما خالی است</p>
          <p className="text-[13px] text-[#6F7285]">
            محصولات مورد نظر خود را از فروشگاه دای‌تک انتخاب و به سبد خرید اضافه کنید.
          </p>
          <Link
            href="/store"
            className="inline-block px-6 py-3 rounded-[10px] bg-[#F57313] hover:bg-[#e2650c] text-white text-[13px] font-[500]"
          >
            مشاهده محصولات فروشگاه
          </Link>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
            {/* Main Step Column */}
            <div className="lg:col-span-8 space-y-5">
              {/* STEP 1: BASKET */}
              {step === "basket" && (
                <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-5">
                  <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-4">
                    <div className="flex items-center gap-2">
                      <span className="w-2.5 h-2.5 rounded-sm bg-[#F57313]" />
                      <h1 className="text-[17px] font-[700] text-[#292A33]">
                        سبد خرید{" "}
                        <span className="text-[13px] font-normal text-[#6F7285] faNum">
                          ({totalItems} کالا)
                        </span>
                      </h1>
                    </div>
                    <button
                      type="button"
                      disabled={clearCart.isPending}
                      onClick={() => clearCart.mutate()}
                      className="text-[12px] bg-[#FFF3EB] text-[#F57313] hover:bg-red-50 hover:text-red-600 px-3 py-1.5 rounded-[8px] cursor-pointer transition-colors"
                    >
                      پاک کردن سبد خرید 🗑
                    </button>
                  </div>

                  <div className="divide-y divide-[#E6E7EF]/70">
                    {items.map((item) => {
                      const hasOff = Number(item.price) > Number(item.effectivePrice);
                      const isFav = wishlistIds.includes(Number(item.productId));
                      return (
                        <div
                          key={item.id}
                          className="py-5 flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4"
                        >
                          <div className="flex items-center gap-4 min-w-0 flex-1">
                            <Link
                              href={`/store/${item.productId}`}
                              className="w-24 h-24 rounded-[14px] bg-[#F9F9FD] border border-[#E6E7EF] p-2 flex items-center justify-center shrink-0"
                            >
                              <img
                                src={item.image || "/images/blog1.png"}
                                alt={item.title}
                                className="max-h-full max-w-full object-contain"
                              />
                            </Link>

                            <div className="min-w-0 space-y-1.5">
                              <Link
                                href={`/store/${item.productId}`}
                                className="text-[14px] font-[600] text-[#292A33] hover:text-[#F57313] block"
                              >
                                {item.title}
                              </Link>
                              <div className="flex flex-wrap items-center gap-2 text-[11px] text-[#6F7285]">
                                {item.variantLabel && (
                                  <span className="bg-[#FFF3EB] text-[#F57313] px-2.5 py-0.5 rounded-full font-[500]">
                                    تنوع: {item.variantLabel}
                                  </span>
                                )}
                                <span>{item.warrantyTitle}</span>
                                <span className="text-green-600">موجود در انبار فروشگاه</span>
                              </div>
                            </div>
                          </div>

                          <div className="flex flex-col items-end justify-between gap-3 w-full sm:w-auto">
                            {/* Figma per-item Wishlist button */}
                            <button
                              type="button"
                              disabled={toggleWishlist.isPending}
                              onClick={() => toggleWishlist.mutate(item.productId)}
                              className={`text-[11px] px-3 py-1 rounded-[8px] border cursor-pointer transition-colors ${
                                isFav
                                  ? "border-[#F57313] bg-[#FFF3EB] text-[#F57313] font-[500]"
                                  : "border-[#E6E7EF] text-[#6F7285] hover:border-[#F57313] hover:text-[#F57313]"
                              }`}
                            >
                              {isFav ? "در موردعلاقه‌ها ♥" : "اضافه به موردعلاقه ♡"}
                            </button>

                            <div className="flex items-center justify-between sm:justify-end w-full gap-4">
                              <div className="text-left faNum">
                                {hasOff && (
                                  <p className="text-[11px] text-[#6F7285] line-through">
                                    {Number(item.price * item.quantity).toLocaleString()} تومان
                                  </p>
                                )}
                                <p className="text-[15px] font-[700] text-[#F57313]">
                                  {Number(item.lineTotal || 0).toLocaleString()}{" "}
                                  <span className="text-[11px] font-normal">تومان</span>
                                </p>
                              </div>

                              <div className="flex items-center gap-1.5">
                                <button
                                  type="button"
                                  disabled={updateCartItem.isPending || removeCartItem.isPending}
                                  onClick={() =>
                                    item.quantity <= 1
                                      ? removeCartItem.mutate(item.id)
                                      : updateCartItem.mutate({
                                          itemId: item.id,
                                          quantity: item.quantity - 1,
                                        })
                                  }
                                  className="w-8 h-8 rounded-[8px] border border-[#E6E7EF] bg-[#F9F9FD] hover:border-[#F57313] text-[#292A33] font-bold cursor-pointer"
                                >
                                  {item.quantity <= 1 ? "🗑" : "−"}
                                </button>
                                <span className="w-8 text-center text-[13px] font-[600] text-[#292A33] faNum">
                                  {item.quantity}
                                </span>
                                <button
                                  type="button"
                                  disabled={
                                    updateCartItem.isPending ||
                                    (item.stockQuantity > 0 && item.quantity >= item.stockQuantity)
                                  }
                                  onClick={() =>
                                    updateCartItem.mutate({
                                      itemId: item.id,
                                      quantity: item.quantity + 1,
                                    })
                                  }
                                  className="w-8 h-8 rounded-[8px] border border-[#E6E7EF] bg-[#F9F9FD] hover:border-[#F57313] disabled:opacity-40 text-[#292A33] font-bold cursor-pointer"
                                >
                                  +
                                </button>
                              </div>
                            </div>
                          </div>
                        </div>
                      );
                    })}
                  </div>
                </div>
              )}

              {/* STEP 2: SHIPPING & BUYER INFO */}
              {step === "shipping" && (
                <div className="space-y-5">
                  {!currentUser && (
                    <div className="bg-[#FFF3EB] border border-[#F57313]/30 rounded-[14px] px-4 py-3 flex flex-wrap items-center justify-between gap-2 text-[13px]">
                      <span className="text-[#292A33]">
                        برای ذخیره آدرس‌ها، امتیاز باشگاه مشتریان و پیگیری سفارش وارد حساب کاربری شوید.
                      </span>
                      <Link
                        href="/login?redirect=/cart"
                        className="text-[#F57313] font-[600] hover:underline"
                      >
                        ورود یا ثبت‌نام ←
                      </Link>
                    </div>
                  )}

                  {/* Buyer Info & Billing Address (Bill To) */}
                  <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4">
                    <div className="flex flex-wrap items-center justify-between gap-3">
                      <div>
                        <h2 className="text-[15px] font-[600] text-[#292A33]">
                          اطلاعات خریدار و صدور فاکتور (Bill To)
                        </h2>
                        <p className="text-[11px] text-[#6F7285] mt-0.5">
                          فاکتور رسمی سفارش به نام و مشخصات این بخش صادر می‌شود
                        </p>
                      </div>
                      <div className="flex gap-2">
                        {[
                          { key: "individual", label: "خریدار حقیقی" },
                          { key: "legal", label: "خریدار حقوقی (شرکت/سازمان)" },
                        ].map((opt) => (
                          <button
                            key={opt.key}
                            type="button"
                            onClick={() => setBuyerType(opt.key)}
                            className={`px-3.5 py-2 rounded-[10px] text-[12px] border cursor-pointer transition-colors ${
                              buyerType === opt.key
                                ? "bg-[#FFF3EB] border-[#F57313] text-[#F57313] font-[600]"
                                : "bg-[#F9F9FD] border-[#E6E7EF] text-[#6F7285]"
                            }`}
                          >
                            {opt.label}
                          </button>
                        ))}
                      </div>
                    </div>

                    <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
                      <input
                        type="text"
                        value={buyerInfo.firstName}
                        onChange={(e) =>
                          setBuyerInfo((p) => ({ ...p, firstName: e.target.value }))
                        }
                        placeholder="نام خریدار"
                        className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white focus:border-[#F57313] px-3 text-[13px] focus:outline-none"
                      />
                      <input
                        type="text"
                        value={buyerInfo.lastName}
                        onChange={(e) =>
                          setBuyerInfo((p) => ({ ...p, lastName: e.target.value }))
                        }
                        placeholder="نام خانوادگی خریدار"
                        className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white focus:border-[#F57313] px-3 text-[13px] focus:outline-none"
                      />
                      <input
                        type="text"
                        value={buyerInfo.nationalCode}
                        onChange={(e) =>
                          setBuyerInfo((p) => ({ ...p, nationalCode: e.target.value }))
                        }
                        placeholder="کد ملی / شناسه ملی"
                        className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white focus:border-[#F57313] px-3 text-[13px] focus:outline-none faNum"
                      />
                      {buyerType === "legal" && (
                        <>
                          <input
                            type="text"
                            value={buyerInfo.company}
                            onChange={(e) =>
                              setBuyerInfo((p) => ({ ...p, company: e.target.value }))
                            }
                            placeholder="نام شرکت / سازمان"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white focus:border-[#F57313] px-3 text-[13px] focus:outline-none sm:col-span-2"
                          />
                          <input
                            type="text"
                            value={buyerInfo.economicCode}
                            onChange={(e) =>
                              setBuyerInfo((p) => ({ ...p, economicCode: e.target.value }))
                            }
                            placeholder="کد اقتصادی"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] focus:bg-white focus:border-[#F57313] px-3 text-[13px] focus:outline-none faNum"
                          />
                        </>
                      )}
                    </div>

                    {/* Toggle: Billing Address Same As Shipping Address */}
                    <div className="pt-2 border-t border-[#E6E7EF]/70 space-y-3">
                      <label className="flex items-center gap-2.5 cursor-pointer text-[13px] text-[#292A33] select-none">
                        <input
                          type="checkbox"
                          checked={billingSameAsShipping}
                          onChange={(e) => {
                            const same = e.target.checked;
                            setBillingSameAsShipping(same);
                            if (!same && addresses.length === 0) {
                              setShowNewBillingForm(true);
                            }
                          }}
                          className="w-4 h-4 accent-[#F57313] cursor-pointer"
                        />
                        <span>
                          آدرس صورت‌حساب (Bill To) با آدرس تحویل‌گیرنده (Ship To) یکسان است
                        </span>
                      </label>

                      {!billingSameAsShipping && (
                        <div className="bg-[#F9F9FD] border border-[#E6E7EF] rounded-[14px] p-4 space-y-3">
                          <div className="flex items-center justify-between">
                            <span className="text-[13px] font-[600] text-[#292A33]">
                              انتخاب آدرس مجزای صورت‌حساب (Bill To)
                            </span>
                            <button
                              type="button"
                              onClick={() => setShowNewBillingForm((v) => !v)}
                              className="text-[12px] bg-[#FFF3EB] text-[#F57313] px-3 py-1 rounded-[8px] font-[500] cursor-pointer"
                            >
                              {showNewBillingForm
                                ? "بستن فرم صورت‌حساب"
                                : "+ افزودن آدرس صورت‌حساب جدید"}
                            </button>
                          </div>

                          {addresses.length > 0 && (
                            <div className="space-y-2">
                              {addresses.map((addr) => {
                                const active = addr.id === selectedBillingAddressId;
                                return (
                                  <div
                                    key={`bill-${addr.id}`}
                                    onClick={() => setSelectedBillingAddressId(addr.id)}
                                    className={`p-3 rounded-[12px] border cursor-pointer transition-all text-[12px] ${
                                      active
                                        ? "border-[#F57313] bg-[#FFF3EB]/60"
                                        : "border-[#E6E7EF] bg-white hover:border-[#F57313]/50"
                                    }`}
                                  >
                                    <div className="flex items-center gap-2">
                                      <span
                                        className={`w-3.5 h-3.5 rounded-full border-2 flex items-center justify-center ${
                                          active ? "border-[#F57313]" : "border-gray-300"
                                        }`}
                                      >
                                        {active && (
                                          <span className="w-1.5 h-1.5 rounded-full bg-[#F57313]" />
                                        )}
                                      </span>
                                      <span className="font-[600] text-[#292A33]">
                                        {addr.receiver}
                                      </span>
                                      <span className="text-[#6F7285] faNum">
                                        ({addr.phoneNumber})
                                      </span>
                                    </div>
                                    <p className="text-[#6F7285] pr-5 mt-0.5">
                                      {addr.province ? `${addr.province}، ` : ""}
                                      {addr.city}، {addr.address1}
                                    </p>
                                  </div>
                                );
                              })}
                            </div>
                          )}

                          {showNewBillingForm && (
                            <form
                              onSubmit={handleSaveNewBillingAddress}
                              className="bg-white border border-[#E6E7EF] rounded-[12px] p-4 space-y-3"
                            >
                              <p className="text-[12px] font-[600] text-[#292A33]">
                                ثبت آدرس جدید صورت‌حساب (Bill To)
                              </p>
                              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                                <input
                                  type="text"
                                  value={newBillingAddr.firstName}
                                  onChange={(e) =>
                                    setNewBillingAddr((p) => ({ ...p, firstName: e.target.value }))
                                  }
                                  placeholder="نام شخص / نماینده صورت‌حساب *"
                                  className="h-[40px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3 text-[12px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                                />
                                <input
                                  type="text"
                                  value={newBillingAddr.lastName}
                                  onChange={(e) =>
                                    setNewBillingAddr((p) => ({ ...p, lastName: e.target.value }))
                                  }
                                  placeholder="نام خانوادگی"
                                  className="h-[40px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3 text-[12px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                                />
                                <input
                                  type="tel"
                                  value={newBillingAddr.phoneNumber}
                                  onChange={(e) =>
                                    setNewBillingAddr((p) => ({ ...p, phoneNumber: e.target.value }))
                                  }
                                  placeholder="شماره تماس صورت‌حساب *"
                                  className="h-[40px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3 text-[12px] focus:bg-white focus:border-[#F57313] focus:outline-none faNum"
                                />
                                <input
                                  type="text"
                                  value={newBillingAddr.zipPostalCode}
                                  onChange={(e) =>
                                    setNewBillingAddr((p) => ({
                                      ...p,
                                      zipPostalCode: e.target.value,
                                    }))
                                  }
                                  placeholder="کد پستی صورت‌حساب"
                                  className="h-[40px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3 text-[12px] focus:bg-white focus:border-[#F57313] focus:outline-none faNum"
                                />
                                <input
                                  type="text"
                                  value={newBillingAddr.province}
                                  onChange={(e) =>
                                    setNewBillingAddr((p) => ({ ...p, province: e.target.value }))
                                  }
                                  placeholder="استان"
                                  className="h-[40px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3 text-[12px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                                />
                                <input
                                  type="text"
                                  value={newBillingAddr.city}
                                  onChange={(e) =>
                                    setNewBillingAddr((p) => ({ ...p, city: e.target.value }))
                                  }
                                  placeholder="شهر"
                                  className="h-[40px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3 text-[12px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                                />
                              </div>
                              <textarea
                                rows={2}
                                value={newBillingAddr.address1}
                                onChange={(e) =>
                                  setNewBillingAddr((p) => ({ ...p, address1: e.target.value }))
                                }
                                placeholder="نشانی کامل صورت‌حساب *"
                                className="w-full rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] p-3 text-[12px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                              />
                              <div className="flex justify-end">
                                <button
                                  type="submit"
                                  disabled={createAddress.isPending}
                                  className="px-4 py-2 rounded-[10px] bg-[#F57313] hover:bg-[#e2650c] text-white text-[12px] font-[500] cursor-pointer"
                                >
                                  {createAddress.isPending
                                    ? "در حال ذخیره..."
                                    : "ثبت و انتخاب آدرس صورت‌حساب"}
                                </button>
                              </div>
                            </form>
                          )}
                        </div>
                      )}
                    </div>
                  </section>

                  {/* Saved Addresses + New Address Form (Ship To) */}
                  <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <div>
                        <h2 className="text-[15px] font-[600] text-[#292A33]">
                          آدرس و مشخصات تحویل‌گیرنده سفارش (Ship To)
                        </h2>
                        <p className="text-[11px] text-[#6F7285] mt-0.5">
                          اگر سفارش را برای فرد دیگری می‌خرید، نام و نشانی تحویل‌گیرنده را اینجا ثبت یا انتخاب کنید
                        </p>
                      </div>
                      <button
                        type="button"
                        onClick={() => setShowNewAddressForm((v) => !v)}
                        className="text-[12px] bg-[#FFF3EB] text-[#F57313] px-3 py-1.5 rounded-[8px] font-[500] cursor-pointer"
                      >
                        {showNewAddressForm ? "بستن فرم تحویل‌گیرنده" : "+ افزودن تحویل‌گیرنده / آدرس جدید"}
                      </button>
                    </div>

                    {addresses.length > 0 && (
                      <div className="space-y-2.5">
                        {addresses.map((addr) => {
                          const active = addr.id === selectedAddressId;
                          return (
                            <div
                              key={addr.id}
                              onClick={() => setSelectedAddressId(addr.id)}
                              className={`p-4 rounded-[14px] border cursor-pointer transition-all flex items-start justify-between gap-3 ${
                                active
                                  ? "border-[#F57313] bg-[#FFF3EB]/50"
                                  : "border-[#E6E7EF] bg-[#F9F9FD] hover:border-[#F57313]/50"
                              }`}
                            >
                              <div className="space-y-1 text-[13px]">
                                <div className="flex items-center gap-2">
                                  <span
                                    className={`w-4 h-4 rounded-full border-2 flex items-center justify-center ${
                                      active ? "border-[#F57313]" : "border-gray-300"
                                    }`}
                                  >
                                    {active && (
                                      <span className="w-2 h-2 rounded-full bg-[#F57313]" />
                                    )}
                                  </span>
                                  <span className="font-[600] text-[#292A33]">
                                    {addr.receiver}
                                  </span>
                                  <span className="text-[#6F7285] faNum">
                                    ({addr.phoneNumber})
                                  </span>
                                </div>
                                <p className="text-[#6F7285] pr-6">
                                  {addr.province ? `${addr.province}، ` : ""}
                                  {addr.city}، {addr.address1}
                                </p>
                                {addr.zipPostalCode && (
                                  <p className="text-[11px] text-[#6F7285] pr-6 faNum">
                                    کد پستی: {addr.zipPostalCode}
                                  </p>
                                )}
                              </div>

                              <button
                                type="button"
                                onClick={(e) => {
                                  e.stopPropagation();
                                  deleteAddress.mutate(addr.id);
                                  if (selectedAddressId === addr.id) setSelectedAddressId(null);
                                }}
                                className="text-[11px] text-red-500 hover:underline cursor-pointer shrink-0"
                              >
                                حذف
                              </button>
                            </div>
                          );
                        })}
                      </div>
                    )}

                    {showNewAddressForm && (
                      <form
                        onSubmit={handleSaveNewAddress}
                        className="bg-[#F9F9FD] border border-[#E6E7EF] rounded-[14px] p-4 space-y-3"
                      >
                        <p className="text-[13px] font-[600] text-[#292A33]">ثبت نشانی جدید</p>
                        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                          <input
                            type="text"
                            value={newAddr.firstName}
                            onChange={(e) =>
                              setNewAddr((p) => ({ ...p, firstName: e.target.value }))
                            }
                            placeholder="نام گیرنده *"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] focus:outline-none focus:border-[#F57313]"
                          />
                          <input
                            type="text"
                            value={newAddr.lastName}
                            onChange={(e) =>
                              setNewAddr((p) => ({ ...p, lastName: e.target.value }))
                            }
                            placeholder="نام خانوادگی گیرنده"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] focus:outline-none focus:border-[#F57313]"
                          />
                          <input
                            type="tel"
                            value={newAddr.phoneNumber}
                            onChange={(e) =>
                              setNewAddr((p) => ({ ...p, phoneNumber: e.target.value }))
                            }
                            placeholder="شماره موبایل گیرنده *"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] focus:outline-none focus:border-[#F57313] faNum"
                          />
                          <input
                            type="text"
                            value={newAddr.zipPostalCode}
                            onChange={(e) =>
                              setNewAddr((p) => ({ ...p, zipPostalCode: e.target.value }))
                            }
                            placeholder="کد پستی (۱۰ رقمی)"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] focus:outline-none focus:border-[#F57313] faNum"
                          />
                          <input
                            type="text"
                            value={newAddr.province}
                            onChange={(e) =>
                              setNewAddr((p) => ({ ...p, province: e.target.value }))
                            }
                            placeholder="استان"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] focus:outline-none focus:border-[#F57313]"
                          />
                          <input
                            type="text"
                            value={newAddr.city}
                            onChange={(e) =>
                              setNewAddr((p) => ({ ...p, city: e.target.value }))
                            }
                            placeholder="شهر"
                            className="h-[42px] rounded-[10px] border border-[#E6E7EF] bg-white px-3 text-[13px] focus:outline-none focus:border-[#F57313]"
                          />
                        </div>
                        <textarea
                          rows={2}
                          value={newAddr.address1}
                          onChange={(e) =>
                            setNewAddr((p) => ({ ...p, address1: e.target.value }))
                          }
                          placeholder="نشانی کامل پستی (خیابان، کوچه، پلاک، واحد) *"
                          className="w-full rounded-[10px] border border-[#E6E7EF] bg-white p-3 text-[13px] focus:outline-none focus:border-[#F57313]"
                        />
                        <div className="flex justify-end">
                          <button
                            type="submit"
                            disabled={createAddress.isPending}
                            className="px-5 py-2 rounded-[10px] bg-[#F57313] hover:bg-[#e2650c] text-white text-[12px] font-[500] cursor-pointer"
                          >
                            {createAddress.isPending ? "در حال ذخیره..." : "ثبت و انتخاب این آدرس"}
                          </button>
                        </div>
                      </form>
                    )}
                  </section>

                  {/* Shipping Method */}
                  <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-3">
                    <h2 className="text-[15px] font-[600] text-[#292A33]">روش ارسال</h2>
                    <div className="space-y-2.5">
                      {shippingMethods.map((m) => {
                        const active = m.id === shippingMethodId;
                        return (
                          <button
                            key={m.id}
                            type="button"
                            onClick={() => setShippingMethodId(m.id)}
                            className={`w-full text-right p-4 rounded-[12px] border flex items-center justify-between gap-3 cursor-pointer transition-all ${
                              active
                                ? "border-[#F57313] bg-[#FFF3EB]/60"
                                : "border-[#E6E7EF] bg-[#F9F9FD] hover:border-[#F57313]/50"
                            }`}
                          >
                            <div>
                              <p className="text-[13px] font-[600] text-[#292A33]">{m.title}</p>
                              <p className="text-[11px] text-[#6F7285] mt-0.5">{m.description}</p>
                            </div>
                            <span className="text-[13px] font-[600] text-[#F57313] faNum shrink-0">
                              {Number(m.cost) > 0
                                ? `${Number(m.cost).toLocaleString()} تومان`
                                : m.id === "tipax"
                                ? "پس‌کرایه"
                                : "رایگان"}
                            </span>
                          </button>
                        );
                      })}
                    </div>
                  </section>

                  {/* Delivery Slot & Notes */}
                  <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4">
                    <h2 className="text-[15px] font-[600] text-[#292A33]">
                      زمان ارسال و توضیحات
                    </h2>
                    <div className="flex flex-wrap gap-2">
                      {DELIVERY_SLOTS.map((slot) => (
                        <button
                          key={slot}
                          type="button"
                          onClick={() => setDeliveryDate(slot)}
                          className={`px-3.5 py-2 rounded-[10px] text-[12px] cursor-pointer transition-colors faNum ${
                            deliveryDate === slot
                              ? "bg-[#F57313] text-white font-[500]"
                              : "bg-[#F1F1FB] text-[#292A33] hover:bg-[#FFF3EB]"
                          }`}
                        >
                          {slot}
                        </button>
                      ))}
                    </div>
                    <textarea
                      rows={2}
                      value={shippingNotes}
                      onChange={(e) => setShippingNotes(e.target.value)}
                      placeholder="در مورد نحوه ارسال نکته‌ای دارید؟ اینجا بنویسید..."
                      className="w-full rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] p-3 text-[13px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                    />
                  </section>
                </div>
              )}

              {/* STEP 3: PAYMENT, COUPON, GIFT CARD & ORDER SUMMARY (Figma) */}
              {step === "payment" && (
                <div className="space-y-5">
                  {/* Payment Methods + Gateways */}
                  <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4">
                    <h2 className="text-[15px] font-[600] text-[#292A33]">نحوه پرداخت</h2>

                    {/* Online Gateways */}
                    <div
                      onClick={() => setPaymentMethod("online")}
                      className={`p-4 rounded-[14px] border cursor-pointer space-y-3 transition-all ${
                        paymentMethod === "online"
                          ? "border-[#F57313] bg-[#FFF3EB]/40"
                          : "border-[#E6E7EF] bg-[#F9F9FD]"
                      }`}
                    >
                      <div className="flex items-center gap-2.5">
                        <span
                          className={`w-4 h-4 rounded-full border-2 flex items-center justify-center ${
                            paymentMethod === "online" ? "border-[#F57313]" : "border-gray-300"
                          }`}
                        >
                          {paymentMethod === "online" && (
                            <span className="w-2 h-2 rounded-full bg-[#F57313]" />
                          )}
                        </span>
                        <div>
                          <p className="text-[13px] font-[600] text-[#292A33]">
                            درگاه‌های پرداخت آنلاین
                          </p>
                          <p className="text-[11px] text-[#6F7285]">
                            جهت پرداخت یکی از درگاه‌های زیر را انتخاب کنید
                          </p>
                        </div>
                      </div>

                      {paymentMethod === "online" && (
                        <div className="flex flex-wrap gap-3 pr-6">
                          {[
                            { id: "behpardakht", label: "به‌پرداخت ملت" },
                            { id: "saman", label: "سامان کیش" },
                          ].map((gw) => (
                            <button
                              key={gw.id}
                              type="button"
                              onClick={(e) => {
                                e.stopPropagation();
                                setPaymentGateway(gw.id);
                              }}
                              className={`px-4 py-2.5 rounded-[10px] border text-[12px] font-[500] cursor-pointer transition-all ${
                                paymentGateway === gw.id
                                  ? "border-[#F57313] bg-white text-[#F57313] shadow-xs"
                                  : "border-[#E6E7EF] bg-white text-[#6F7285] hover:border-[#F57313]/50"
                              }`}
                            >
                              {gw.label}
                            </button>
                          ))}
                        </div>
                      )}
                    </div>

                    {/* Other Methods (Wallet, SnappPay, COD) */}
                    {[
                      {
                        id: "wallet",
                        title: "استفاده از کیف پول دای‌تک",
                        desc: "پرداخت مستقیم از اعتبار حساب کاربری",
                      },
                      {
                        id: "snapppay",
                        title: "پرداخت اقساطی اسنپ‌پی",
                        desc: "پرداخت در ۴ قسط بدون پیش‌پرداخت",
                      },
                      {
                        id: "cod",
                        title: "پرداخت در محل (ویژه تهران)",
                        desc: "پرداخت وجه سفارش با کارت‌خوان سیار هنگام تحویل",
                      },
                    ].map((pm) => {
                      const active = paymentMethod === pm.id;
                      return (
                        <button
                          key={pm.id}
                          type="button"
                          onClick={() => setPaymentMethod(pm.id)}
                          className={`w-full text-right p-4 rounded-[14px] border flex items-start gap-2.5 cursor-pointer transition-all ${
                            active
                              ? "border-[#F57313] bg-[#FFF3EB]/40"
                              : "border-[#E6E7EF] bg-[#F9F9FD] hover:border-[#F57313]/50"
                          }`}
                        >
                          <span
                            className={`mt-1 w-4 h-4 rounded-full border-2 flex items-center justify-center shrink-0 ${
                              active ? "border-[#F57313]" : "border-gray-300"
                            }`}
                          >
                            {active && (
                              <span className="w-2 h-2 rounded-full bg-[#F57313]" />
                            )}
                          </span>
                          <div>
                            <p className="text-[13px] font-[600] text-[#292A33]">{pm.title}</p>
                            <p className="text-[11px] text-[#6F7285] mt-0.5">{pm.desc}</p>
                          </div>
                        </button>
                      );
                    })}
                  </section>

                  {/* Coupon + Gift Card (Figma side-by-side box) */}
                  <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4">
                    <h2 className="text-[15px] font-[600] text-[#292A33]">
                      کد تخفیف یا کارت هدیه دارید؟
                    </h2>

                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                      {/* Discount Coupon */}
                      <form onSubmit={handleApplyCoupon} className="space-y-2">
                        <label className="block text-[12px] text-[#6F7285]">
                          کد تخفیف را وارد نمایید
                        </label>
                        <div className="flex gap-2">
                          <input
                            type="text"
                            value={couponInput}
                            onChange={(e) => setCouponInput(e.target.value)}
                            placeholder="مثلاً DAITECH10"
                            className="flex-1 h-[42px] rounded-[10px] border border-[#E6E7EF] bg-[#F1F1FB] focus:bg-white px-3 text-[13px] focus:border-[#F57313] focus:outline-none"
                          />
                          <button
                            type="submit"
                            disabled={validateCoupon.isPending}
                            className="px-4 h-[42px] rounded-[10px] border border-[#F57313] text-[#F57313] hover:bg-[#F57313] hover:text-white text-[12px] font-[500] cursor-pointer transition-colors"
                          >
                            {validateCoupon.isPending ? "..." : "بررسی"}
                          </button>
                        </div>
                        {couponMsg && (
                          <p
                            className={`text-[11px] ${
                              couponMsg.ok ? "text-green-600" : "text-red-500"
                            }`}
                          >
                            {couponMsg.text}
                          </p>
                        )}
                      </form>

                      {/* Gift Card */}
                      <form onSubmit={handleApplyGiftCard} className="space-y-2">
                        <label className="block text-[12px] text-[#6F7285]">
                          کد کارت هدیه را وارد نمایید
                        </label>
                        <div className="flex gap-2">
                          <input
                            type="text"
                            value={giftCardInput}
                            onChange={(e) => setGiftCardInput(e.target.value)}
                            placeholder="مثلاً GIFT500"
                            className="flex-1 h-[42px] rounded-[10px] border border-[#E6E7EF] bg-[#F1F1FB] focus:bg-white px-3 text-[13px] focus:border-[#F57313] focus:outline-none"
                          />
                          <button
                            type="submit"
                            disabled={validateGiftCard.isPending}
                            className="px-4 h-[42px] rounded-[10px] border border-[#F57313] text-[#F57313] hover:bg-[#F57313] hover:text-white text-[12px] font-[500] cursor-pointer transition-colors"
                          >
                            {validateGiftCard.isPending ? "..." : "اعمال"}
                          </button>
                        </div>
                        {giftCardMsg && (
                          <p
                            className={`text-[11px] ${
                              giftCardMsg.ok ? "text-green-600" : "text-red-500"
                            }`}
                          >
                            {giftCardMsg.text}
                          </p>
                        )}
                      </form>
                    </div>
                  </section>

                  {/* Figma Order Summary Card in Step 3 */}
                  <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4">
                    <div className="flex items-center justify-between">
                      <h2 className="text-[15px] font-[600] text-[#292A33]">خلاصه سفارش</h2>
                      <button
                        type="button"
                        onClick={() => setStep("shipping")}
                        className="text-[12px] text-[#F57313] hover:underline cursor-pointer"
                      >
                        ویرایش اطلاعات ارسال
                      </button>
                    </div>

                    <div className="bg-[#FFF3EB] text-[#F57313] rounded-[10px] px-4 py-2.5 text-[12px] font-[500] faNum">
                      🚚 {activeShippingMethod.title} — {deliveryDate}
                    </div>

                    <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-[12px]">
                      {selectedAddress && (
                        <div className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[12px] p-3 space-y-1">
                          <p className="text-[#F57313] font-[600]">تحویل‌گیرنده (Ship To)</p>
                          <p className="font-[600] text-[#292A33]">
                            {selectedAddress.receiver} —{" "}
                            <span className="faNum">{selectedAddress.phoneNumber}</span>
                          </p>
                          <p className="text-[#6F7285]">
                            {selectedAddress.province ? `${selectedAddress.province}، ` : ""}
                            {selectedAddress.city}، {selectedAddress.address1}
                          </p>
                        </div>
                      )}
                      {selectedBillingAddress && (
                        <div className="bg-[#F9F9FD] border border-[#E6E7EF]/70 rounded-[12px] p-3 space-y-1">
                          <p className="text-[#292A33] font-[600]">صورت‌حساب (Bill To)</p>
                          <p className="font-[600] text-[#292A33]">
                            {selectedBillingAddress.receiver} —{" "}
                            <span className="faNum">{selectedBillingAddress.phoneNumber}</span>
                          </p>
                          <p className="text-[#6F7285]">
                            {selectedBillingAddress.province
                              ? `${selectedBillingAddress.province}، `
                              : ""}
                            {selectedBillingAddress.city}، {selectedBillingAddress.address1}
                          </p>
                        </div>
                      )}
                    </div>

                    <div className="divide-y divide-[#E6E7EF]/70">
                      {items.map((item) => (
                        <div
                          key={item.id}
                          className="py-3 flex items-center justify-between gap-3 text-[13px]"
                        >
                          <div className="flex items-center gap-3 min-w-0">
                            <img
                              src={item.image || "/images/blog1.png"}
                              alt={item.title}
                              className="w-11 h-11 rounded-[8px] object-contain bg-[#F9F9FD] p-1 border border-[#E6E7EF]/60 shrink-0"
                            />
                            <div className="min-w-0">
                              <p className="font-[500] text-[#292A33] truncate">{item.title}</p>
                              {item.variantLabel && (
                                <p className="text-[11px] text-[#6F7285]">{item.variantLabel}</p>
                              )}
                            </div>
                          </div>
                          <div className="flex items-center gap-3 shrink-0 faNum">
                            <span className="bg-[#FFF3EB] text-[#F57313] px-2.5 py-0.5 rounded-full text-[11px] font-[600]">
                              {item.quantity} عدد
                            </span>
                            <span className="font-[600] text-[#292A33]">
                              {Number(item.lineTotal || 0).toLocaleString()} تومان
                            </span>
                          </div>
                        </div>
                      ))}
                    </div>
                  </section>
                </div>
              )}
            </div>

            {/* Left Sticky Sidebar Column (Summary + Ranking/Club + Upsells per Figma) */}
            <aside className="lg:col-span-4 space-y-4 lg:sticky lg:top-6">
              {/* 1. Order Summary Box */}
              <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4 text-[13px] faNum">
                <h2 className="text-[15px] font-[700] text-[#292A33] border-b border-[#E6E7EF] pb-3">
                  سبد خرید ({totalItems} محصول)
                </h2>

                <div className="space-y-2.5">
                  <div className="flex justify-between text-[#6F7285]">
                    <span>جمع قیمت کالاها</span>
                    <span>{(subtotal + productDiscount).toLocaleString()} تومان</span>
                  </div>

                  {productDiscount > 0 && (
                    <div className="flex justify-between text-green-600">
                      <span>جمع تخفیف‌ها</span>
                      <span>− {productDiscount.toLocaleString()} تومان</span>
                    </div>
                  )}

                  {clubDiscount > 0 && (
                    <div className="flex justify-between text-green-600">
                      <span>تخفیف بر اساس رتبه ({loyalty.tierName})</span>
                      <span>− {clubDiscount.toLocaleString()} تومان</span>
                    </div>
                  )}

                  {step !== "basket" && (
                    <div className="flex justify-between text-[#6F7285]">
                      <span>هزینه ارسال</span>
                      <span>
                        {shippingCost > 0
                          ? `${shippingCost.toLocaleString()} تومان`
                          : shippingMethodId === "tipax"
                          ? "پس‌کرایه"
                          : "رایگان"}
                      </span>
                    </div>
                  )}

                  {couponDiscount > 0 && (
                    <div className="flex justify-between text-green-600">
                      <span>کد تخفیف ({appliedCoupon?.code})</span>
                      <span>− {couponDiscount.toLocaleString()} تومان</span>
                    </div>
                  )}

                  {giftCardDiscount > 0 && (
                    <div className="flex justify-between text-green-600">
                      <span>کارت هدیه ({appliedGiftCard?.code})</span>
                      <span>− {giftCardDiscount.toLocaleString()} تومان</span>
                    </div>
                  )}
                </div>

                <div className="border-t border-[#E6E7EF] pt-3 flex justify-between items-center text-[15px] font-[700] text-[#F57313]">
                  <span>جمع سبد خرید</span>
                  <span>{finalPayable.toLocaleString()} تومان</span>
                </div>

                {step === "basket" && (
                  <button
                    type="button"
                    onClick={() => {
                      setErrorMsg("");
                      setStep("shipping");
                      window.scrollTo({ top: 0, behavior: "smooth" });
                    }}
                    className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] text-white rounded-[10px] font-[600] cursor-pointer transition-colors"
                  >
                    مرحله بعدی سفارش
                  </button>
                )}

                {step === "shipping" && (
                  <div className="space-y-2">
                    <button
                      type="button"
                      onClick={handleProceedFromShipping}
                      className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] text-white rounded-[10px] font-[600] cursor-pointer transition-colors"
                    >
                      مرحله بعدی سفارش
                    </button>
                    <button
                      type="button"
                      onClick={() => setStep("basket")}
                      className="w-full h-[38px] border border-[#E6E7EF] text-[#6F7285] hover:text-[#292A33] rounded-[10px] text-[12px] cursor-pointer"
                    >
                      بازگشت به سبد خرید
                    </button>
                  </div>
                )}

                {step === "payment" && (
                  <div className="space-y-2">
                    <button
                      type="button"
                      disabled={placeOrder.isPending}
                      onClick={handlePlaceOrder}
                      className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] disabled:bg-gray-300 text-white rounded-[10px] font-[600] cursor-pointer transition-colors"
                    >
                      {placeOrder.isPending ? "در حال ثبت سفارش..." : "پرداخت و ثبت سفارش"}
                    </button>
                    <button
                      type="button"
                      onClick={() => setStep("shipping")}
                      className="w-full h-[38px] border border-[#E6E7EF] text-[#6F7285] hover:text-[#292A33] rounded-[10px] text-[12px] cursor-pointer"
                    >
                      بازگشت به مرحله ارسال
                    </button>
                  </div>
                )}

                <div className="flex items-center gap-2 pt-1 text-[11px] text-[#6F7285]">
                  <Image src={solarDelivery} alt="delivery" width={20} height={20} />
                  <span>
                    هزینه‌ی ارسال پس از انتخاب نحوه‌ی ارسال، به مبلغ کل اضافه می‌شود.
                  </span>
                </div>
              </div>

              {/* 2. Figma Customer Club / Ranking Box (Step 1 & 2) */}
              {step !== "payment" && (
                <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-5 space-y-3 text-[13px] faNum">
                  <div className="flex items-center justify-between">
                    <span className="text-[#6F7285]">سطح شما</span>
                    <span className="bg-[#FFF3EB] text-[#F57313] px-3 py-1 rounded-full text-[11px] font-[600]">
                      ★ {loyalty.tierName}
                    </span>
                  </div>
                  <div className="border-t border-[#F1F1FB] pt-2.5 flex items-center justify-between">
                    <span className="text-[#6F7285]">امتیاز شما</span>
                    <span className="font-[600] text-[#292A33]">
                      {loyalty.pointsBalance} امتیاز
                    </span>
                  </div>
                  <div className="border-t border-[#F1F1FB] pt-2.5 flex items-center justify-between">
                    <span className="text-[#6F7285]">امتیاز شما از این خرید</span>
                    <span className="font-[600] text-[#F57313]">
                      +{loyalty.estimatedPoints} امتیاز
                    </span>
                  </div>
                  <div className="border-t border-[#F1F1FB] pt-2.5 flex items-center justify-between">
                    <span className="text-[#6F7285]">تخفیف بر اساس رتبه</span>
                    <span className="font-[600] text-green-600">
                      {clubDiscount.toLocaleString()} تومان
                    </span>
                  </div>
                </div>
              )}

              {/* 3. Figma Upsell / Cross-Sell Quick-Add Box (Step 1) */}
              {step === "basket" && upsells.length > 0 && (
                <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-5 space-y-3">
                  <p className="text-[12px] font-[600] text-[#292A33]">
                    با افزودن یکی از این کالاها، امتیاز بیشتری بگیرید!
                  </p>
                  <div className="space-y-2.5">
                    {upsells.map((u) => (
                      <div
                        key={u.id}
                        className="flex items-center justify-between gap-2 p-2.5 rounded-[12px] border border-[#E6E7EF]/70 bg-[#F9F9FD]"
                      >
                        <div className="flex items-center gap-2.5 min-w-0">
                          <img
                            src={u.image || "/images/blog1.png"}
                            alt={u.title}
                            className="w-10 h-10 object-contain rounded-[8px] bg-white p-1 shrink-0"
                          />
                          <div className="min-w-0">
                            <Link
                              href={`/store/${u.id}`}
                              className="text-[11px] font-[500] text-[#292A33] hover:text-[#F57313] truncate block"
                            >
                              {u.title}
                            </Link>
                            <p className="text-[11px] text-[#F57313] font-[600] faNum">
                              {Number(u.price || 0).toLocaleString()} تومان
                            </p>
                          </div>
                        </div>
                        <button
                          type="button"
                          disabled={addToCart.isPending}
                          onClick={() => addToCart.mutate({ productId: u.id, quantity: 1 })}
                          title="افزودن به سبد خرید"
                          className="w-8 h-8 rounded-[8px] bg-[#FFF3EB] hover:bg-[#F57313] text-[#F57313] hover:text-white font-bold text-base flex items-center justify-center shrink-0 cursor-pointer transition-colors"
                        >
                          +
                        </button>
                      </div>
                    ))}
                  </div>
                </div>
              )}
            </aside>
          </div>

          {/* 4. Figma Bottom Recommended Products Section (Step 1) */}
          {step === "basket" && recommended.length > 0 && (
            <section className="pt-4 space-y-4">
              <div className="flex items-center gap-2">
                <span className="w-2.5 h-2.5 rounded-sm bg-[#F57313]" />
                <h2 className="text-[16px] font-[700] text-[#292A33]">محصولات پیشنهادی</h2>
              </div>
              <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-4">
                {recommended.map((p) => (
                  <div
                    key={p.id}
                    className="bg-white border border-[#E6E7EF] hover:border-[#F57313] rounded-[16px] p-4 flex flex-col justify-between gap-3 transition-all"
                  >
                    <Link
                      href={`/store/${p.id}`}
                      className="h-[130px] flex items-center justify-center bg-[#F9F9FD] rounded-[12px] p-2"
                    >
                      <img
                        src={p.image || "/images/blog1.png"}
                        alt={p.title}
                        className="max-h-full max-w-full object-contain"
                      />
                    </Link>
                    <div className="space-y-1.5 text-center">
                      <Link
                        href={`/store/${p.id}`}
                        className="text-[12px] font-[500] text-[#292A33] hover:text-[#F57313] line-clamp-2 min-h-[34px]"
                      >
                        {p.title}
                      </Link>
                      <p className="text-[13px] font-[700] text-[#F57313] faNum">
                        {Number(p.price || 0).toLocaleString()} تومان
                      </p>
                    </div>
                    <Link
                      href={`/store/${p.id}`}
                      className="w-full py-2 rounded-[8px] bg-[#FFF3EB] hover:bg-[#F57313] text-[#F57313] hover:text-white text-[12px] font-[500] text-center transition-colors"
                    >
                      مشاهده و خرید
                    </Link>
                  </div>
                ))}
              </div>
            </section>
          )}
        </>
      )}
    </div>
  );
}

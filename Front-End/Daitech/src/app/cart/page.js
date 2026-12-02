"use client";

import React, { useEffect, useMemo, useState } from "react";
import Link from "next/link";
import Image from "next/image";
import solarDelivery from "../../../public/images/icon/solar-delivery.svg";
import {
  useCart,
  useUpdateCartItem,
  useRemoveCartItem,
} from "@/hooks/useStorefront";
import { useCurrentUser } from "@/hooks/useAuth";
import {
  useAddresses,
  useCreateAddress,
  useDeleteAddress,
  useShippingMethods,
  useValidateCoupon,
  usePlaceOrder,
  useClearCart,
} from "@/hooks/useCheckout";

const STEPS = [
  { key: "basket", num: "۱", label: "سبد خرید" },
  { key: "shipping", num: "۲", label: "اطلاعات ارسال و آدرس" },
  { key: "payment", num: "۳", label: "پرداخت و ثبت نهایی" },
];

const DELIVERY_SLOTS = [
  "فردا — ۹ صبح تا ۱۴",
  "فردا — ۱۴ تا ۲۱",
  "پس‌فردا — ۹ صبح تا ۱۴",
  "پس‌فردا — ۱۴ تا ۲۱",
];

const PAYMENT_METHODS = [
  {
    id: "online",
    title: "پرداخت آنلاین اینترنتی (درگاه بانکی)",
    description: "پرداخت آنی با کلیه کارت‌های عضو شتاب — پردازش فوری سفارش",
  },
  {
    id: "cod",
    title: "پرداخت در محل (ویژه شهر تهران)",
    description: "پرداخت وجه سفارش با کارت‌خوان سیار هنگام تحویل کالا",
  },
  {
    id: "bank_transfer",
    title: "کارت به کارت / حواله سازمانی",
    description: "مناسب خریدهای سازمانی و مبالغ بالا با صدور پیش‌فاکتور رسمی",
  },
];

export default function CartPage() {
  const { data: cartData, isLoading: cartLoading } = useCart();
  const updateCartItem = useUpdateCartItem();
  const removeCartItem = useRemoveCartItem();
  const clearCart = useClearCart();

  const { data: currentUser } = useCurrentUser();
  const { data: addresses = [], isLoading: addressesLoading } = useAddresses();
  const createAddress = useCreateAddress();
  const deleteAddress = useDeleteAddress();
  const { data: shippingMethods = [] } = useShippingMethods();
  const validateCoupon = useValidateCoupon();
  const placeOrder = usePlaceOrder();

  const [step, setStep] = useState("basket"); // basket | shipping | payment | success
  const [errorMsg, setErrorMsg] = useState("");

  // Shipping state
  const [buyerType, setBuyerType] = useState("individual");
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
  const [shippingMethodId, setShippingMethodId] = useState("post");
  const [deliveryDate, setDeliveryDate] = useState(DELIVERY_SLOTS[0]);
  const [shippingNotes, setShippingNotes] = useState("");

  // Payment & coupon state
  const [paymentMethod, setPaymentMethod] = useState("online");
  const [couponInput, setCouponInput] = useState("");
  const [appliedCoupon, setAppliedCoupon] = useState(null);
  const [couponMsg, setCouponMsg] = useState(null);

  // Completed order receipt
  const [completedOrder, setCompletedOrder] = useState(null);

  const items = cartData?.items || [];
  const totalItems = cartData?.totalItems || 0;
  const subtotal = Number(cartData?.totalPrice || 0);
  const productDiscount = Number(cartData?.totalDiscount || 0);

  // Pre-fill address form with logged-in user info
  useEffect(() => {
    if (!currentUser) return;
    setNewAddr((prev) => ({
      ...prev,
      firstName: prev.firstName || currentUser.firstName || "",
      lastName: prev.lastName || currentUser.lastName || "",
      phoneNumber: prev.phoneNumber || currentUser.phone || "",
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
  const couponDiscount = Number(appliedCoupon?.discountAmount || 0);
  const finalPayable = Math.max(0, subtotal + shippingCost - couponDiscount);

  const selectedAddress = addresses.find((a) => a.id === selectedAddressId) || null;

  const handleSaveNewAddress = async (e) => {
    e.preventDefault();
    setErrorMsg("");
    if (!newAddr.firstName.trim() || !newAddr.phoneNumber.trim() || !newAddr.address1.trim()) {
      setErrorMsg("لطفاً نام گیرنده، شماره تماس و نشانی کامل پستی را وارد کنید.");
      return;
    }
    try {
      const saved = await createAddress.mutateAsync(newAddr);
      if (saved?.id) {
        setSelectedAddressId(saved.id);
        setShowNewAddressForm(false);
      }
    } catch (err) {
      setErrorMsg(err?.response?.data?.message || "خطا در ذخیره آدرس.");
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

  const handleProceedFromShipping = async () => {
    setErrorMsg("");
    let addrId = selectedAddressId;

    if (!addrId) {
      if (!newAddr.firstName.trim() || !newAddr.phoneNumber.trim() || !newAddr.address1.trim()) {
        setErrorMsg("لطفاً یک آدرس انتخاب کنید یا فرم آدرس جدید را کامل نمایید.");
        return;
      }
      try {
        const saved = await createAddress.mutateAsync(newAddr);
        addrId = saved?.id;
        setSelectedAddressId(addrId);
        setShowNewAddressForm(false);
      } catch (err) {
        setErrorMsg(err?.response?.data?.message || "خطا در ثبت آدرس.");
        return;
      }
    }

    setStep("payment");
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const handlePlaceOrder = async () => {
    setErrorMsg("");
    if (!selectedAddressId) {
      setErrorMsg("آدرس دریافت سفارش انتخاب نشده است.");
      setStep("shipping");
      return;
    }

    try {
      const order = await placeOrder.mutateAsync({
        addressId: selectedAddressId,
        shippingMethodId,
        paymentMethod,
        couponCode: appliedCoupon?.code || "",
        buyerType,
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

  // Step 4: Order Confirmation Receipt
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
          </div>
        </div>

        {/* Receipt Details */}
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-5">
          <h2 className="text-[16px] font-[600] text-[#292A33] border-b border-[#E6E7EF] pb-3">
            جزئیات سفارش
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 text-[13px]">
            <div className="bg-[#F9F9FD] rounded-[12px] p-4 space-y-1.5">
              <p className="text-[#6F7285] text-[12px]">گیرنده و نشانی تحویل</p>
              <p className="font-[600] text-[#292A33]">
                {completedOrder.address?.receiver} —{" "}
                <span className="faNum">{completedOrder.address?.phoneNumber}</span>
              </p>
              <p className="text-[#6F7285] leading-6">
                {completedOrder.address?.province ? `${completedOrder.address.province}، ` : ""}
                {completedOrder.address?.city}، {completedOrder.address?.address1}
              </p>
              {completedOrder.address?.zipPostalCode && (
                <p className="text-[12px] text-[#6F7285] faNum">
                  کد پستی: {completedOrder.address.zipPostalCode}
                </p>
              )}
            </div>

            <div className="bg-[#F9F9FD] rounded-[12px] p-4 space-y-1.5">
              <p className="text-[#6F7285] text-[12px]">نحوه ارسال و پرداخت</p>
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
                    <p className="text-[13px] font-[500] text-[#292A33] truncate">
                      {it.title}
                    </p>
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
            {Number(completedOrder.couponDiscount || 0) > 0 && (
              <div className="flex justify-between text-green-600">
                <span>تخفیف کد تخفیف</span>
                <span>− {Number(completedOrder.couponDiscount).toLocaleString()} تومان</span>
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

      {/* Error banner */}
      {errorMsg && (
        <div className="bg-red-50 border border-red-200 text-red-600 rounded-[12px] px-4 py-3 text-[13px]">
          {errorMsg}
        </div>
      )}

      {/* Loading or Empty Cart */}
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
        <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
          {/* Right / Main Step Column */}
          <div className="lg:col-span-8 space-y-5">
            {/* STEP 1: BASKET */}
            {step === "basket" && (
              <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-5">
                <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-4">
                  <div className="flex items-center gap-2">
                    <span className="w-2.5 h-2.5 rounded-sm bg-[#F57313]" />
                    <h1 className="text-[17px] font-[700] text-[#292A33]">
                      سبد خرید شما{" "}
                      <span className="text-[13px] font-normal text-[#6F7285] faNum">
                        ({totalItems} کالا)
                      </span>
                    </h1>
                  </div>
                  <button
                    type="button"
                    disabled={clearCart.isPending}
                    onClick={() => clearCart.mutate()}
                    className="text-[12px] text-red-500 hover:underline cursor-pointer"
                  >
                    حذف کل سبد خرید
                  </button>
                </div>

                <div className="divide-y divide-[#E6E7EF]/70">
                  {items.map((item) => {
                    const hasOff = Number(item.price) > Number(item.effectivePrice);
                    return (
                      <div
                        key={item.id}
                        className="py-4 flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4"
                      >
                        <div className="flex items-center gap-4 min-w-0 flex-1">
                          <Link
                            href={`/store/${item.productId}`}
                            className="w-20 h-20 rounded-[12px] bg-[#F9F9FD] border border-[#E6E7EF] p-2 flex items-center justify-center shrink-0"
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
                              {item.sku && <span className="faNum">کد: {item.sku}</span>}
                            </div>
                          </div>
                        </div>

                        <div className="flex sm:flex-col items-center sm:items-end justify-between w-full sm:w-auto gap-3">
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

                          <div className="flex items-center gap-2">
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
                    );
                  })}
                </div>
              </div>
            )}

            {/* STEP 2: SHIPPING & ADDRESS */}
            {step === "shipping" && (
              <div className="space-y-5">
                {!currentUser && (
                  <div className="bg-[#FFF3EB] border border-[#F57313]/30 rounded-[14px] px-4 py-3 flex flex-wrap items-center justify-between gap-2 text-[13px]">
                    <span className="text-[#292A33]">
                      برای ذخیره آدرس‌ها و پیگیری راحت‌تر سفارش، پیشنهاد می‌شود وارد حساب کاربری شوید.
                    </span>
                    <Link
                      href="/login?redirect=/cart"
                      className="text-[#F57313] font-[600] hover:underline"
                    >
                      ورود یا ثبت‌نام ←
                    </Link>
                  </div>
                )}

                {/* Buyer Type */}
                <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-3">
                  <h2 className="text-[15px] font-[600] text-[#292A33]">نوع خریدار</h2>
                  <div className="flex gap-3">
                    {[
                      { key: "individual", label: "خریدار حقیقی" },
                      { key: "legal", label: "خریدار حقوقی (فاکتور رسمی)" },
                    ].map((opt) => (
                      <button
                        key={opt.key}
                        type="button"
                        onClick={() => setBuyerType(opt.key)}
                        className={`px-4 py-2.5 rounded-[10px] text-[13px] border cursor-pointer transition-colors ${
                          buyerType === opt.key
                            ? "bg-[#FFF3EB] border-[#F57313] text-[#F57313] font-[600]"
                            : "bg-[#F9F9FD] border-[#E6E7EF] text-[#6F7285]"
                        }`}
                      >
                        {opt.label}
                      </button>
                    ))}
                  </div>
                </section>

                {/* Saved Addresses + New Address Form */}
                <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4">
                  <div className="flex items-center justify-between">
                    <h2 className="text-[15px] font-[600] text-[#292A33]">
                      آدرس دریافت سفارش
                    </h2>
                    <button
                      type="button"
                      onClick={() => setShowNewAddressForm((v) => !v)}
                      className="text-[12px] bg-[#FFF3EB] text-[#F57313] px-3 py-1.5 rounded-[8px] font-[500] cursor-pointer"
                    >
                      {showNewAddressForm ? "بستن فرم آدرس جدید" : "+ افزودن آدرس جدید"}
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
                      <p className="text-[13px] font-[600] text-[#292A33]">
                        ثبت نشانی جدید
                      </p>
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
                    بازه زمان تحویل و توضیحات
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
                    placeholder="توضیحات تکمیلی برای پیک یا ارسال (اختیاری)..."
                    className="w-full rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] p-3 text-[13px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                  />
                </section>
              </div>
            )}

            {/* STEP 3: PAYMENT & COUPON */}
            {step === "payment" && (
              <div className="space-y-5">
                {/* Payment Methods */}
                <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-3">
                  <h2 className="text-[15px] font-[600] text-[#292A33]">
                    انتخاب روش پرداخت
                  </h2>
                  <div className="space-y-2.5">
                    {PAYMENT_METHODS.map((pm) => {
                      const active = pm.id === paymentMethod;
                      return (
                        <button
                          key={pm.id}
                          type="button"
                          onClick={() => setPaymentMethod(pm.id)}
                          className={`w-full text-right p-4 rounded-[12px] border flex items-start gap-3 cursor-pointer transition-all ${
                            active
                              ? "border-[#F57313] bg-[#FFF3EB]/60"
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
                            <p className="text-[11px] text-[#6F7285] mt-0.5">
                              {pm.description}
                            </p>
                          </div>
                        </button>
                      );
                    })}
                  </div>
                </section>

                {/* Discount Coupon */}
                <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-3">
                  <h2 className="text-[15px] font-[600] text-[#292A33]">کد تخفیف</h2>
                  <form onSubmit={handleApplyCoupon} className="flex gap-2">
                    <input
                      type="text"
                      value={couponInput}
                      onChange={(e) => setCouponInput(e.target.value)}
                      placeholder="کد تخفیف خود را وارد کنید..."
                      className="flex-1 h-[44px] rounded-[10px] border border-[#E6E7EF] bg-[#F9F9FD] px-3.5 text-[13px] focus:bg-white focus:border-[#F57313] focus:outline-none"
                    />
                    <button
                      type="submit"
                      disabled={validateCoupon.isPending}
                      className="px-5 h-[44px] rounded-[10px] bg-[#292A33] hover:bg-[#F57313] text-white text-[13px] font-[500] cursor-pointer transition-colors"
                    >
                      {validateCoupon.isPending ? "بررسی..." : "اعمال کد"}
                    </button>
                  </form>
                  {couponMsg && (
                    <p
                      className={`text-[12px] ${
                        couponMsg.ok ? "text-green-600" : "text-red-500"
                      }`}
                    >
                      {couponMsg.text}
                    </p>
                  )}
                </section>

                {/* Final Review */}
                <section className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-3 text-[13px]">
                  <div className="flex items-center justify-between border-b border-[#E6E7EF] pb-3">
                    <h2 className="text-[15px] font-[600] text-[#292A33]">
                      بازبینی نهایی سفارش
                    </h2>
                    <button
                      type="button"
                      onClick={() => setStep("shipping")}
                      className="text-[12px] text-[#F57313] hover:underline cursor-pointer"
                    >
                      ویرایش اطلاعات ارسال
                    </button>
                  </div>

                  {selectedAddress && (
                    <div className="text-[#6F7285] space-y-1">
                      <p>
                        <strong className="text-[#292A33]">گیرنده:</strong>{" "}
                        {selectedAddress.receiver} ({selectedAddress.phoneNumber})
                      </p>
                      <p>
                        <strong className="text-[#292A33]">نشانی:</strong>{" "}
                        {selectedAddress.province ? `${selectedAddress.province}، ` : ""}
                        {selectedAddress.city}، {selectedAddress.address1}
                      </p>
                      <p>
                        <strong className="text-[#292A33]">ارسال:</strong>{" "}
                        {activeShippingMethod.title} ({deliveryDate})
                      </p>
                    </div>
                  )}
                </section>
              </div>
            )}
          </div>

          {/* Left Sticky Summary Column */}
          <aside className="lg:col-span-4 lg:sticky lg:top-6">
            <div className="bg-white border border-[#E6E7EF] rounded-[20px] p-6 space-y-4 text-[13px] faNum">
              <h2 className="text-[15px] font-[700] text-[#292A33] border-b border-[#E6E7EF] pb-3">
                خلاصه سفارش ({totalItems} کالا)
              </h2>

              <div className="space-y-2.5">
                <div className="flex justify-between text-[#6F7285]">
                  <span>جمع قیمت کالاها</span>
                  <span>{(subtotal + productDiscount).toLocaleString()} تومان</span>
                </div>

                {productDiscount > 0 && (
                  <div className="flex justify-between text-green-600">
                    <span>سود شما از تخفیف کالاها</span>
                    <span>− {productDiscount.toLocaleString()} تومان</span>
                  </div>
                )}

                {step !== "basket" && (
                  <div className="flex justify-between text-[#6F7285]">
                    <span>هزینه ارسال ({activeShippingMethod.title})</span>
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
              </div>

              <div className="border-t border-[#E6E7EF] pt-3 flex justify-between items-center text-[15px] font-[700] text-[#F57313]">
                <span>مبلغ قابل پرداخت</span>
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
                  ادامه و ثبت اطلاعات ارسال
                </button>
              )}

              {step === "shipping" && (
                <div className="space-y-2">
                  <button
                    type="button"
                    onClick={handleProceedFromShipping}
                    className="w-full h-[48px] bg-[#F57313] hover:bg-[#e2650c] text-white rounded-[10px] font-[600] cursor-pointer transition-colors"
                  >
                    ادامه به مرحله پرداخت
                  </button>
                  <button
                    type="button"
                    onClick={() => setStep("basket")}
                    className="w-full h-[40px] border border-[#E6E7EF] text-[#6F7285] hover:text-[#292A33] rounded-[10px] text-[12px] cursor-pointer"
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
                    {placeOrder.isPending
                      ? "در حال ثبت سفارش..."
                      : "ثبت نهایی و پرداخت سفارش"}
                  </button>
                  <button
                    type="button"
                    onClick={() => setStep("shipping")}
                    className="w-full h-[40px] border border-[#E6E7EF] text-[#6F7285] hover:text-[#292A33] rounded-[10px] text-[12px] cursor-pointer"
                  >
                    بازگشت به مرحله ارسال
                  </button>
                </div>
              )}

              <div className="flex items-center gap-2 pt-1 text-[11px] text-[#6F7285]">
                <Image src={solarDelivery} alt="delivery" width={20} height={20} />
                <span>
                  کالاهای موجود در سبد خرید شما پس از ثبت نهایی سفارش از انبار رزرو و ارسال می‌شوند.
                </span>
              </div>
            </div>
          </aside>
        </div>
      )}
    </div>
  );
}

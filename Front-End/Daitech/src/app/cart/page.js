"use client";

import React, { Suspense, useEffect, useMemo, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import {
  useCart,
  useAddToCart,
  useUpdateCartItem,
  useRemoveCartItem,
  useWishlist,
  useToggleWishlist,
} from "@/hooks/useStorefront";
import { useProducts } from "@/hooks/useProducts";
import { useCurrentUser, useUpdateProfile } from "@/hooks/useAuth";
import { useWallet, useGiftCards } from "@/hooks/useProfileData";
import CartStepIndicator from "../../../components/checkout/CartStepIndicator";
import CartItem from "../../../components/checkout/cart/CartItem";
import CartSummary from "../../../components/checkout/cart/CartSummary";
import CartRankingBox from "../../../components/checkout/cart/CartRankingBox";
import CartUpsellSuggestions from "../../../components/checkout/cart/CartUpsellSuggestions";
import EmptyCartView from "../../../components/checkout/cart/EmptyCartView";
import RecommendedProductsSlider from "../../../components/checkout/cart/RecommendedProductsSlider";
import CheckoutShippingStep from "../../../components/checkout/CheckoutShippingStep";
import CheckoutPaymentStep from "../../../components/checkout/CheckoutPaymentStep";
import OrderResponseView from "../../../components/checkout/OrderResponseView";
import {
  BuyerInfoModal,
  ChooseAddressModal,
  AddEditAddressModal,
  LocationPickerModal,
  GiftCardModal,
} from "../../../components/checkout/CheckoutModals";
import {
  CHECKOUT_DELIVERY_SLOTS,
  DEMO_BUYER_FILLED,
  DEMO_BUYER_INDIVIDUAL_ONLY,
  DEMO_CHECKOUT_ADDRESSES,
  DEMO_SHIPPING_METHODS,
  DEMO_GIFT_CARDS,
} from "../../../components/checkout/checkoutDemoData";
import {
  useAddresses,
  useCreateAddress,
  useUpdateAddress,
  useShippingMethods,
  usePaymentMethods,
  useBnplEligibility,
  useValidateCoupon,
  useValidateGiftCard,
  useCheckoutExtras,
  usePlaceOrder,
  useClearCart,
} from "@/hooks/useCheckout";

function ClearCartTrashIcon() {
  return (
    <svg
      width="20"
      height="20"
      viewBox="0 0 25 25"
      fill="none"
      xmlns="http://www.w3.org/2000/svg"
      className="shrink-0"
      aria-hidden="true"
    >
      <path
        d="M20 6L19.38 16.025C19.222 18.586 19.143 19.867 18.5 20.788C18.1826 21.2432 17.7739 21.6273 17.3 21.916C16.343 22.5 15.06 22.5 12.494 22.5C9.924 22.5 8.639 22.5 7.68 21.915C7.20589 21.6257 6.79721 21.2409 6.48 20.785C5.838 19.863 5.76 18.58 5.606 16.015L5 6M3.5 6H21.5M16.556 6L15.873 4.592C15.42 3.656 15.193 3.189 14.802 2.897C14.7151 2.83232 14.6232 2.77479 14.527 2.725C14.094 2.5 13.574 2.5 12.535 2.5C11.469 2.5 10.936 2.5 10.495 2.734C10.3975 2.78621 10.3045 2.84642 10.217 2.914C9.822 3.217 9.601 3.702 9.159 4.671L8.553 6"
        stroke="currentColor"
        strokeWidth="1.5"
        strokeLinecap="round"
        strokeLinejoin="round"
      />
    </svg>
  );
}

const DEFAULT_SLOT_VALUE = `${CHECKOUT_DELIVERY_SLOTS[0].dayLabel} بازه ${CHECKOUT_DELIVERY_SLOTS[0].timeLabel}`;

function CartPageContent() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const allowDemoPreview = process.env.NODE_ENV !== "production";
  const viewParam = allowDemoPreview ? searchParams.get("view") : null; // "empty" | "filled" | null
  const stepParam = searchParams.get("step"); // "basket" | "shipping" | "payment" | "success" | "failed" | null
  const demoParam = allowDemoPreview ? searchParams.get("demo") : null; // "filled" | "empty" | null
  const modalParam = searchParams.get("modal"); // "choose-address" | "add-address" | "location" | "buyer-info" | "gift-card" | null
  const discountParam = searchParams.get("discount"); // "open" | null

  const { data: cartData, isLoading: cartLoading } = useCart();
  const addToCart = useAddToCart();
  const updateCartItem = useUpdateCartItem();
  const removeCartItem = useRemoveCartItem();
  const clearCart = useClearCart();
  const { data: wishlistData } = useWishlist();
  const toggleWishlist = useToggleWishlist();

  const { data: catalogData, isLoading: catalogLoading } = useProducts({
    page: 1,
    pageSize: 10,
    sort: "latest",
    filters: {},
  });

  const { data: currentUser, isLoading: checkingUser } = useCurrentUser();
  const isLoggedIn = Boolean(currentUser);
  const updateProfile = useUpdateProfile();
  const { data: liveAddresses = [] } = useAddresses();
  const createAddress = useCreateAddress();
  const updateAddress = useUpdateAddress();
  const { data: liveShippingMethods = [] } = useShippingMethods();
  const { data: configuredPaymentMethods = [] } = usePaymentMethods();
  const { data: extrasData } = useCheckoutExtras();
  const { data: liveWalletData } = useWallet(Boolean(currentUser) && !demoParam);
  const { data: liveGiftCardsData } = useGiftCards(Boolean(currentUser) && !demoParam);
  const validateCoupon = useValidateCoupon();
  const validateGiftCard = useValidateGiftCard();
  const placeOrder = usePlaceOrder();

  const isDemoCheckout = Boolean(demoParam);
  const isEmptyShippingDemo = stepParam === "shipping" && demoParam === "empty";

  const initialStep =
    stepParam === "shipping" ||
    stepParam === "payment" ||
    stepParam === "success" ||
    stepParam === "failed"
      ? stepParam
      : "basket";

  const [step, setStep] = useState(initialStep);
  const [errorMsg, setErrorMsg] = useState("");

  // Sync step & preview modals when URL query params change
  useEffect(() => {
    if (
      stepParam === "basket" ||
      stepParam === "shipping" ||
      stepParam === "payment" ||
      stepParam === "success" ||
      stepParam === "failed"
    ) {
      setStep(stepParam);
    }
  }, [stepParam]);

  // Require login/register before accessing checkout steps (shipping / payment)
  const redirectToLoginForCheckout = (targetStep = "shipping") => {
    const callbackUrl = `/cart?step=${targetStep}`;
    router.push(`/login?redirect=${encodeURIComponent(callbackUrl)}`);
  };

  useEffect(() => {
    if (
      !checkingUser &&
      !isLoggedIn &&
      !isDemoCheckout &&
      (step === "shipping" || step === "payment")
    ) {
      const callbackUrl = `/cart?step=${step}`;
      router.replace(`/login?redirect=${encodeURIComponent(callbackUrl)}`);
    }
  }, [checkingUser, isLoggedIn, isDemoCheckout, step, router]);

  // Buyer info state (Bill To — Single Buyer's Individual & Legal tax identities)
  const [buyerType, setBuyerType] = useState(
    demoParam === "filled" ? "legal" : "individual"
  );
  const [buyerInfo, setBuyerInfo] = useState(
    demoParam === "filled"
      ? DEMO_BUYER_FILLED
      : demoParam === "empty"
      ? DEMO_BUYER_INDIVIDUAL_ONLY
      : {
          firstName: "",
          lastName: "",
          nationalCode: "",
          phone: "",
          email: "",
          gender: "مرد",
          birthDate: "",
          ibanNumber: "",
          company: "",
          economicCode: "",
          companyNationalId: "",
          registrationNumber: "",
          landlinePhone: "",
          legalProvince: "تهران",
          legalCity: "تهران",
          legalAddress: "",
          legalZipPostalCode: "",
        }
  );

  // Demo local addresses for interactive preview mode
  const [demoAddresses, setDemoAddresses] = useState(
    isEmptyShippingDemo ? [] : DEMO_CHECKOUT_ADDRESSES
  );

  useEffect(() => {
    if (demoParam === "filled") {
      setBuyerType("legal");
      setBuyerInfo(DEMO_BUYER_FILLED);
      setDemoAddresses(DEMO_CHECKOUT_ADDRESSES);
      setSelectedAddressId(DEMO_CHECKOUT_ADDRESSES[0].id);
    } else if (demoParam === "empty") {
      setBuyerType("individual");
      setBuyerInfo(DEMO_BUYER_INDIVIDUAL_ONLY);
      setDemoAddresses([]);
      setSelectedAddressId(null);
    }
  }, [demoParam]);

  const addresses = isDemoCheckout ? demoAddresses : liveAddresses;
  const [selectedAddressId, setSelectedAddressId] = useState(
    isDemoCheckout && !isEmptyShippingDemo ? DEMO_CHECKOUT_ADDRESSES[0].id : null
  );

  // Checkout Modals State (Figma 679:3041, 679:3406, 775:5518, 1105:8157)
  const [buyerModalOpen, setBuyerModalOpen] = useState(modalParam === "buyer-info");
  const [buyerModalMode, setBuyerModalMode] = useState("legal");
  const [chooseAddressOpen, setChooseAddressOpen] = useState(
    modalParam === "choose-address"
  );
  const [addAddressOpen, setAddAddressOpen] = useState(modalParam === "add-address");
  const [editingAddress, setEditingAddress] = useState(null);
  const [locationPickerOpen, setLocationPickerOpen] = useState(
    modalParam === "location"
  );
  const [pickedLocation, setPickedLocation] = useState(null);
  const [giftCardModalOpen, setGiftCardModalOpen] = useState(
    modalParam === "gift-card"
  );

  useEffect(() => {
    setBuyerModalOpen(modalParam === "buyer-info");
    setChooseAddressOpen(modalParam === "choose-address");
    setAddAddressOpen(modalParam === "add-address");
    setLocationPickerOpen(modalParam === "location");
    setGiftCardModalOpen(modalParam === "gift-card");
  }, [modalParam]);

  // Shipping Method, Delivery Slot & Notes
  const shippingMethods =
    liveShippingMethods.length > 0 ? liveShippingMethods : DEMO_SHIPPING_METHODS;
  const [shippingMethodId, setShippingMethodId] = useState("post");
  const [deliveryDate, setDeliveryDate] = useState(DEFAULT_SLOT_VALUE);
  const [shippingNotes, setShippingNotes] = useState("");

  // Payment, Coupon & Gift Card state
  const [paymentMethod, setPaymentMethod] = useState("online");
  const [paymentGateway, setPaymentGateway] = useState("behpardakht");
  const [paymentInitialized, setPaymentInitialized] = useState(false);

  const onlineGateways = useMemo(() => {
    const live = configuredPaymentMethods.filter((m) => m.category === "online_gateway");
    if (live.length > 0) return live;
    if (isDemoCheckout) {
      return [
        { id: "behpardakht", title: "به‌پرداخت ملت", category: "online_gateway", providerType: "behpardakht", logoUrl: "/images/checkout/behpardakht-mellat.png", isSandbox: false },
        { id: "saman", title: "سامان کیش", category: "online_gateway", providerType: "saman", logoUrl: "/images/checkout/saman-kish.png", isSandbox: false },
      ];
    }
    return [];
  }, [configuredPaymentMethods, isDemoCheckout]);

  const installmentGateways = useMemo(() => {
    const live = configuredPaymentMethods.filter((m) => m.category === "installment");
    if (live.length > 0) return live;
    if (isDemoCheckout) {
      return [
        { id: "snapppay", title: "اسنپ‌پی (SnappPay)", category: "installment", providerType: "snapppay", logoUrl: "/images/checkout/snapppay.png", installmentCount: 4, installmentSubtitle: "پرداخت در ۴ قسط ماهانه بدون پیش‌پرداخت و سود", isSandbox: true },
        { id: "digipay", title: "دیجی‌پی (DigiPay)", category: "installment", providerType: "digipay", logoUrl: "/images/checkout/digipay.svg", installmentCount: 4, installmentSubtitle: "خرید اقساطی ۴ ماهه با اعتبار دیجی‌پی", isSandbox: true },
        { id: "torobpay", title: "ترب‌پی (TorobPay)", category: "installment", providerType: "torobpay", logoUrl: "/images/checkout/torobpay.svg", installmentCount: 4, installmentSubtitle: "پرداخت در ۴ قسط ماهانه با اعتبار ترب‌پی", isSandbox: true },
      ];
    }
    return [];
  }, [configuredPaymentMethods, isDemoCheckout]);

  const otherPaymentMethods = useMemo(
    () =>
      configuredPaymentMethods.filter(
        (m) => m.category !== "online_gateway" && m.category !== "installment"
      ),
    [configuredPaymentMethods]
  );

  useEffect(() => {
    if (paymentInitialized || configuredPaymentMethods.length === 0) return;
    const defaultItem =
      configuredPaymentMethods.find((m) => m.isDefault) || configuredPaymentMethods[0];
    if (defaultItem) {
      if (defaultItem.category === "online_gateway") {
        setPaymentMethod("online");
        setPaymentGateway(defaultItem.id);
      } else if (defaultItem.category === "installment") {
        setPaymentMethod("installment");
        setPaymentGateway(defaultItem.id);
      } else {
        setPaymentMethod(defaultItem.id);
        if (onlineGateways[0]) setPaymentGateway(onlineGateways[0].id);
      }
      setPaymentInitialized(true);
    }
  }, [configuredPaymentMethods, onlineGateways, paymentInitialized]);

  const [discountSectionOpen, setDiscountSectionOpen] = useState(
    discountParam === "open"
  );
  useEffect(() => {
    if (discountParam === "open") setDiscountSectionOpen(true);
  }, [discountParam]);

  const [couponInput, setCouponInput] = useState("");
  const [appliedCoupon, setAppliedCoupon] = useState(null);
  const [couponMsg, setCouponMsg] = useState(null);
  const [giftCardInput, setGiftCardInput] = useState("");
  const [appliedGiftCard, setAppliedGiftCard] = useState(null);
  const [giftCardMsg, setGiftCardMsg] = useState(null);

  // Completed order receipt
  const [completedOrder, setCompletedOrder] = useState(null);

  // Interactive preview state when inspecting ?view=filled OR ?demo=filled / ?demo=empty with empty live cart
  const [previewItems, setPreviewItems] = useState(null);
  const [previewFavIds, setPreviewFavIds] = useState([]);

  const realItems = cartData?.items || [];
  const isFilledPreviewMode =
    (viewParam === "filled" || isDemoCheckout) &&
    !cartLoading &&
    realItems.length === 0;
  const isEmptyPreviewMode = viewParam === "empty";

  const catalogProducts = useMemo(
    () => (Array.isArray(catalogData?.products) ? catalogData.products : []),
    [catalogData]
  );

  // Seed preview items with 2-3 real catalog products
  useEffect(() => {
    if (!isFilledPreviewMode || previewItems !== null || catalogProducts.length === 0) {
      return;
    }
    const sorted = [...catalogProducts].sort((a, b) => {
      const aOff = Number(a.off) > 0 && Number(a.price) > Number(a.off) ? 1 : 0;
      const bOff = Number(b.off) > 0 && Number(b.price) > Number(b.off) ? 1 : 0;
      return bOff - aOff;
    });
    const count = step === "payment" ? 3 : 2;
    const picked = sorted.slice(0, count).map((p, idx) => {
      const orig = Number(p.price || 0);
      const off = Number(p.off || 0);
      const eff = off > 0 && off < orig ? off : orig;
      const qty = idx === 0 && step === "payment" ? 2 : 1;
      return {
        id: `preview-${p.id}-${idx}`,
        productId: p.id,
        title: p.title,
        image: p.image,
        price: orig,
        effectivePrice: eff,
        quantity: qty,
        stockQuantity: 10,
        warrantyTitle: "گارانتی خدمات ۲۴ ماهه دای‌تک",
        lineTotal: eff * qty,
      };
    });
    setPreviewItems(picked);
  }, [isFilledPreviewMode, previewItems, catalogProducts, step]);

  const items = isEmptyPreviewMode
    ? []
    : isFilledPreviewMode
    ? previewItems || []
    : realItems;

  const totalItems = useMemo(() => {
    if (isFilledPreviewMode) {
      return items.reduce((acc, it) => acc + Number(it.quantity || 1), 0);
    }
    return cartData?.totalItems || 0;
  }, [isFilledPreviewMode, items, cartData]);

  const subtotal = useMemo(() => {
    if (isFilledPreviewMode) {
      return items.reduce(
        (acc, it) =>
          acc + Number(it.effectivePrice ?? it.price ?? 0) * Number(it.quantity || 1),
        0
      );
    }
    return Number(cartData?.totalPrice || 0);
  }, [isFilledPreviewMode, items, cartData]);

  const productDiscount = useMemo(() => {
    if (isFilledPreviewMode) {
      return items.reduce((acc, it) => {
        const orig = Number(it.price || 0);
        const eff = Number(it.effectivePrice ?? orig);
        return acc + Math.max(0, orig - eff) * Number(it.quantity || 1);
      }, 0);
    }
    return Number(cartData?.totalDiscount || 0);
  }, [isFilledPreviewMode, items, cartData]);

  const wishlistIds = isFilledPreviewMode
    ? previewFavIds
    : wishlistData?.productIds || [];

  const loyalty = useMemo(() => {
    if (!isLoggedIn) {
      return null;
    }
    if (isFilledPreviewMode) {
      return {
        tierName: extrasData?.loyalty?.tierName || "سطح برنزی",
        pointsBalance: extrasData?.loyalty?.pointsBalance || 200,
        estimatedPoints: subtotal > 0 ? Math.max(6, Math.floor(subtotal / 1000000)) : 0,
        tierDiscount: subtotal >= 1000000 ? 50000 : 0,
      };
    }
    return (
      extrasData?.loyalty || {
        tierName: "عضو عادی",
        pointsBalance: 0,
        estimatedPoints: subtotal > 0 ? Math.max(1, Math.floor(subtotal / 1000000)) : 0,
        tierDiscount: 0,
      }
    );
  }, [isLoggedIn, isFilledPreviewMode, extrasData, subtotal]);

  const upsells = useMemo(() => {
    const inCartProductIds = new Set(items.map((it) => Number(it.productId)));
    const apiUpsells = Array.isArray(extrasData?.upsells) ? extrasData.upsells : [];
    const filteredApi = apiUpsells.filter((u) => !inCartProductIds.has(Number(u.id)));
    if (filteredApi.length >= 3) return filteredApi.slice(0, 3);

    const merged = [...filteredApi];
    for (const p of catalogProducts) {
      if (merged.length >= 3) break;
      if (
        !inCartProductIds.has(Number(p.id)) &&
        !merged.some((m) => Number(m.id) === Number(p.id))
      ) {
        merged.push({
          id: p.id,
          title: p.title,
          price:
            Number(p.off) > 0 && Number(p.off) < Number(p.price)
              ? Number(p.off)
              : Number(p.price || 0),
          image: p.image,
        });
      }
    }
    return merged.slice(0, 3);
  }, [extrasData, items, catalogProducts]);

  // Hydrate buyer info from logged-in user (when NOT in static demo override)
  useEffect(() => {
    if (!currentUser || isDemoCheckout) return;
    setBuyerInfo((prev) => ({
      ...prev,
      firstName: prev.firstName || currentUser.firstName || "",
      lastName: prev.lastName || currentUser.lastName || "",
      nationalCode: prev.nationalCode || currentUser.nationalCode || "",
      phone: prev.phone || currentUser.phone || "",
      email: prev.email || currentUser.email || "",
      gender: prev.gender || currentUser.gender || "مرد",
      birthDate: prev.birthDate || currentUser.birthDate || "",
      ibanNumber: prev.ibanNumber || currentUser.ibanNumber || "",
      company: prev.company || currentUser.company || currentUser.legalProfile?.company || "",
      economicCode:
        prev.economicCode || currentUser.economicCode || currentUser.legalProfile?.economicCode || "",
      companyNationalId:
        prev.companyNationalId ||
        currentUser.companyNationalId ||
        currentUser.nationalId ||
        currentUser.legalProfile?.companyNationalId ||
        "",
      registrationNumber:
        prev.registrationNumber ||
        currentUser.registrationNumber ||
        currentUser.legalProfile?.registrationNumber ||
        "",
      landlinePhone:
        prev.landlinePhone ||
        currentUser.landlinePhone ||
        currentUser.legalProfile?.landlinePhone ||
        "",
      legalProvince: prev.legalProvince || currentUser.legalProvince || "تهران",
      legalCity: prev.legalCity || currentUser.legalCity || "تهران",
      legalAddress: prev.legalAddress || currentUser.legalAddress || "",
      legalZipPostalCode: prev.legalZipPostalCode || currentUser.legalZipPostalCode || "",
    }));
    if (currentUser.useLegalInfo) setBuyerType("legal");
  }, [currentUser, isDemoCheckout]);

  // Auto-select default/first saved address in live mode
  useEffect(() => {
    if (isDemoCheckout) return;
    if (liveAddresses.length > 0 && !selectedAddressId) {
      const def = liveAddresses.find((a) => a.isDefault) || liveAddresses[0];
      setSelectedAddressId(def.id);
    }
  }, [liveAddresses, selectedAddressId, isDemoCheckout]);

  const activeShippingMethod = useMemo(() => {
    return (
      shippingMethods.find((m) => m.id === shippingMethodId) ||
      shippingMethods[0] || {
        id: "post",
        title: "ارسال با پست پیشتاز",
        cost: 100000,
      }
    );
  }, [shippingMethods, shippingMethodId]);

  const selectedAddress =
    addresses.find((a) => a.id === selectedAddressId) || null;

  // Enforce Tehran-only restriction on Express shipping in UI
  useEffect(() => {
    if (!selectedAddress || shippingMethodId !== "express") return;
    const prov = String(selectedAddress.province || "").trim();
    const city = String(selectedAddress.city || "").trim();
    if (!prov && !city) return;
    const isTehran =
      prov.includes("تهران") ||
      city.includes("تهران") ||
      prov.toLowerCase().includes("tehran") ||
      city.toLowerCase().includes("tehran");
    if (!isTehran) {
      setShippingMethodId("post");
    }
  }, [selectedAddress, shippingMethodId]);

  const shippingCost =
    step === "basket" || !selectedAddress ? 0 : Number(activeShippingMethod.cost || 0);
  const clubDiscount = isLoggedIn ? Number(loyalty?.tierDiscount || 0) : 0;
  const upsellExtraDiscount = useMemo(() => {
    if (isFilledPreviewMode) {
      const distinctIds = new Set(items.map((it) => Number(it.productId)));
      if (distinctIds.size < 2) return 0;
      const minLine = Math.min(
        ...items.map((it) =>
          Number(
            it.lineTotal ??
              Number(it.effectivePrice ?? it.price ?? 0) * Number(it.quantity || 1)
          )
        )
      );
      return Math.round(minLine * 0.05);
    }
    return Number(cartData?.upsellExtraDiscount ?? extrasData?.upsellExtraDiscount ?? 0);
  }, [isFilledPreviewMode, items, cartData, extrasData]);

  const couponDiscount = Number(appliedCoupon?.discountAmount || 0);
  const giftCardDiscount = Number(appliedGiftCard?.appliedAmount || 0);
  const finalPayable = Math.max(
    0,
    subtotal + shippingCost - clubDiscount - upsellExtraDiscount - couponDiscount - giftCardDiscount
  );

  const { data: bnplEligibility = [] } = useBnplEligibility(
    finalPayable,
    step === "payment" && finalPayable > 0
  );

  // Basket handlers
  const handleUpdateQty = (item, nextQty) => {
    if (isFilledPreviewMode) {
      if (nextQty <= 0) {
        setPreviewItems((prev) => (prev || []).filter((x) => x.id !== item.id));
      } else {
        setPreviewItems((prev) =>
          (prev || []).map((x) =>
            x.id === item.id
              ? {
                  ...x,
                  quantity: nextQty,
                  lineTotal: Number(x.effectivePrice ?? x.price ?? 0) * nextQty,
                }
              : x
          )
        );
      }
      return;
    }
    if (nextQty <= 0) removeCartItem.mutate(item.id);
    else updateCartItem.mutate({ id: item.id, quantity: nextQty });
  };

  const handleClearAll = () => {
    if (isFilledPreviewMode) {
      setPreviewItems([]);
      return;
    }
    clearCart.mutate();
  };

  const handleToggleItemWishlist = (productId) => {
    const numId = Number(productId);
    if (isFilledPreviewMode) {
      setPreviewFavIds((prev) =>
        prev.includes(numId) ? prev.filter((id) => id !== numId) : [...prev, numId]
      );
      return;
    }
    toggleWishlist.mutate(productId);
  };

  const handleQuickAddUpsell = (u) => {
    if (isFilledPreviewMode) {
      const unitPrice = Number(u.price || 0);
      setPreviewItems((prev) => {
        const list = prev || [];
        const existing = list.find((x) => Number(x.productId) === Number(u.id));
        if (existing) {
          const nextQty = Number(existing.quantity || 1) + 1;
          return list.map((x) =>
            Number(x.productId) === Number(u.id)
              ? {
                  ...x,
                  quantity: nextQty,
                  lineTotal: Number(x.effectivePrice ?? x.price ?? 0) * nextQty,
                }
              : x
          );
        }
        return [
          ...list,
          {
            id: `preview-${u.id}-${Date.now()}`,
            productId: u.id,
            title: u.title,
            image: u.image,
            price: unitPrice,
            effectivePrice: unitPrice,
            quantity: 1,
            stockQuantity: 10,
            warrantyTitle: "گارانتی خدمات ۲۴ ماهه دای‌تک",
            lineTotal: unitPrice,
          },
        ];
      });
      return;
    }
    addToCart.mutate({ productId: u.id, quantity: 1 });
  };

  // Buyer modal save (non-destructive dual-identity update on /api/auth/profile)
  const handleSaveBuyerInfo = async (mode, form) => {
    setBuyerInfo((prev) => ({ ...prev, ...form }));
    setBuyerType(mode);

    if (currentUser && !isDemoCheckout) {
      const payload =
        mode === "legal"
          ? {
              firstName: form.firstName,
              lastName: form.lastName,
              company: form.company,
              economicCode: form.economicCode,
              companyNationalId: form.companyNationalId,
              registrationNumber: form.registrationNumber,
              landlinePhone: form.landlinePhone,
              legalZipPostalCode: form.legalZipPostalCode,
              email: form.email || undefined,
              useLegalInfo: true,
            }
          : {
              firstName: form.firstName,
              lastName: form.lastName,
              nationalCode: form.nationalCode,
              phone: form.phone || undefined,
              email: form.email || undefined,
              gender: form.gender || undefined,
              birthDate: form.birthDate || undefined,
              ibanNumber: form.ibanNumber || undefined,
              useLegalInfo: false,
            };
      await updateProfile.mutateAsync(payload);
    }

    setBuyerModalOpen(false);
  };

  // Add / Edit Ship-To Address modal save
  const handleSaveAddressModal = async (form, existingId) => {
    if (isDemoCheckout) {
      const receiver = `${form.firstName || ""} ${form.lastName || ""}`.trim();
      if (existingId) {
        setDemoAddresses((prev) =>
          prev.map((a) => (a.id === existingId ? { ...a, ...form, receiver } : a))
        );
        setSelectedAddressId(existingId);
      } else {
        const nextId = Date.now();
        const created = { id: nextId, ...form, receiver, isDefault: demoAddresses.length === 0 };
        setDemoAddresses((prev) => [created, ...prev]);
        setSelectedAddressId(nextId);
      }
      setAddAddressOpen(false);
      setEditingAddress(null);
      return;
    }

    if (existingId) {
      const updated = await updateAddress.mutateAsync({ id: existingId, ...form });
      if (updated?.id) setSelectedAddressId(updated.id);
    } else {
      const saved = await createAddress.mutateAsync(form);
      if (saved?.id) setSelectedAddressId(saved.id);
    }
    setAddAddressOpen(false);
    setEditingAddress(null);
  };

  // Coupon & Gift Card handlers
  const handleApplyCoupon = async (e) => {
    e.preventDefault();
    setCouponMsg(null);
    if (!couponInput.trim()) return;
    if (isDemoCheckout) {
      if (couponInput.trim().toUpperCase().startsWith("DAITECH")) {
        const amt = 200000;
        setAppliedCoupon({ code: couponInput.trim().toUpperCase(), discountAmount: amt });
        setCouponMsg({ ok: true, text: "کد تخفیف اعمال شد." });
      } else {
        setAppliedCoupon(null);
        setCouponMsg({ ok: false, text: "کد تخفیف معتبر نیست!" });
      }
      return;
    }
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
        text: err?.response?.data?.message || "کد تخفیف معتبر نیست!",
      });
    }
  };

  const handleApplyGiftCard = async (e) => {
    e?.preventDefault?.();
    setGiftCardMsg(null);
    if (!giftCardInput.trim()) return;
    const maxRemaining = Math.max(
      0,
      subtotal + shippingCost - clubDiscount - upsellExtraDiscount - couponDiscount
    );
    if (isDemoCheckout) {
      const amt = Math.min(200000, maxRemaining);
      setAppliedGiftCard({ code: giftCardInput.trim().toUpperCase(), appliedAmount: amt });
      setGiftCardMsg({ ok: true, text: "کارت هدیه اعمال شد." });
      setGiftCardModalOpen(false);
      return;
    }
    try {
      const res = await validateGiftCard.mutateAsync({
        code: giftCardInput.trim(),
        subtotal: maxRemaining,
      });
      setAppliedGiftCard(res);
      setGiftCardMsg({ ok: true, text: res.message || "کارت هدیه اعمال شد." });
      setGiftCardModalOpen(false);
    } catch (err) {
      setAppliedGiftCard(null);
      setGiftCardMsg({
        ok: false,
        text: err?.response?.data?.message || "کد کارت هدیه معتبر نیست!",
      });
    }
  };

  const handleSelectSavedGiftCard = (card) => {
    const maxRemaining = Math.max(
      0,
      subtotal + shippingCost - clubDiscount - upsellExtraDiscount - couponDiscount
    );
    const appliedAmount = Math.min(Number(card.remainingAmount ?? card.amount ?? 0), maxRemaining);
    setAppliedGiftCard({ code: card.code, appliedAmount });
    setGiftCardMsg({ ok: true, text: "کارت هدیه اعمال شد." });
    setGiftCardModalOpen(false);
  };

  // Step 2 -> Step 3 validation
  const handleProceedFromShipping = () => {
    setErrorMsg("");
    if (!selectedAddress) {
      setErrorMsg("برای ادامه فرآیند خرید، لطفا آدرس دریافت سفارش را وارد کنید.");
      return;
    }
    if (
      buyerType === "legal" &&
      (!buyerInfo.company?.trim() ||
        (!buyerInfo.economicCode?.trim() && !buyerInfo.companyNationalId?.trim()))
    ) {
      setErrorMsg("لطفاً اطلاعات خریدار حقوقی (نام شرکت و کد اقتصادی یا شناسه ملی) را تکمیل کنید.");
      setBuyerModalMode("legal");
      setBuyerModalOpen(true);
      return;
    }
    setStep("payment");
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  // Step 3 -> Place Order
  const handlePlaceOrder = async () => {
    setErrorMsg("");
    if (isFilledPreviewMode) {
      setErrorMsg(
        "در حالت پیش‌نمایش امکان ثبت سفارش واقعی وجود ندارد. لطفاً ابتدا کالاها را از فروشگاه به سبد خرید اضافه کنید."
      );
      return;
    }
    if (!selectedAddressId) {
      setErrorMsg("آدرس تحویل‌گیرنده انتخاب نشده است.");
      setStep("shipping");
      return;
    }

    try {
      const hasSeparateLegalAddress =
        buyerType === "legal" && Boolean(buyerInfo?.legalAddress?.trim());
      const result = await placeOrder.mutateAsync({
        addressId: selectedAddressId,
        shippingAddressId: selectedAddressId,
        billingSameAsShipping: !hasSeparateLegalAddress,
        billingAddressId: null,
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

      if (result?.requiresPaymentRedirect && result?.paymentRedirectUrl) {
        if (/^https?:\/\//i.test(result.paymentRedirectUrl)) {
          window.location.assign(result.paymentRedirectUrl);
        } else {
          router.push(result.paymentRedirectUrl);
        }
        return;
      }

      setCompletedOrder(result?.order || result);
      setStep("success");
      window.scrollTo({ top: 0, behavior: "smooth" });
    } catch (err) {
      setErrorMsg(
        err?.response?.data?.message || "خطا در ثبت سفارش. لطفاً دوباره تلاش کنید."
      );
    }
  };

  const isEffectiveLoading =
    !isEmptyPreviewMode &&
    (cartLoading || (isFilledPreviewMode && previewItems === null && catalogLoading));

  // STEP 4: Order Response (Success 669:3630 or Failed 672:2709)
  if (step === "success" || step === "failed") {
    return (
      <OrderResponseView
        status={step}
        order={completedOrder}
        onRetry={() => {
          setStep("payment");
          window.scrollTo({ top: 0, behavior: "smooth" });
        }}
        showStepper
      />
    );
  }

  // Prevent flashing checkout steps while auth is loading or redirecting guest to /login
  if (
    !isDemoCheckout &&
    (step === "shipping" || step === "payment") &&
    (checkingUser || !isLoggedIn)
  ) {
    return (
      <div className="max-w-[1340px] mx-auto px-4 py-12 yekanImp">
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-20 text-center text-[#6F7285] text-[14px]">
          {checkingUser
            ? "در حال بررسی وضعیت حساب کاربری..."
            : "در حال انتقال به صفحه ورود و ثبت‌نام..."}
        </div>
      </div>
    );
  }

  return (
    <div className="max-w-[1340px] mx-auto px-4 py-6 sm:py-8 space-y-[32px] lg:space-y-[40px] yekanImp">
      {/* 3-Step Stepper — Hidden when cart is empty (Figma 603:1882) */}
      {!isEmptyPreviewMode && !isEffectiveLoading && items.length > 0 && (
        <CartStepIndicator
          currentStep={step}
          onStepChange={(nextStep) => {
            if (
              (nextStep === "shipping" || nextStep === "payment") &&
              !isLoggedIn &&
              !isDemoCheckout
            ) {
              redirectToLoginForCheckout(nextStep);
              return;
            }
            setErrorMsg("");
            setStep(nextStep);
            window.scrollTo({ top: 0, behavior: "smooth" });
          }}
        />
      )}

      {errorMsg && (
        <div className="bg-red-50 border border-red-200 text-red-600 rounded-[12px] px-4 py-3 text-[13px]">
          {errorMsg}
        </div>
      )}

      {isEffectiveLoading ? (
        <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-20 text-center text-[#6F7285] text-[14px]">
          در حال بارگذاری سبد خرید...
        </div>
      ) : items.length === 0 ? (
        <EmptyCartView />
      ) : (
        <div className="space-y-12 lg:space-y-[70px]">
          {/* Main 2-Column RTL Layout: 983px Right + 20px Gap + 337px Left Sticky */}
          <div className="flex flex-col lg:flex-row items-start gap-[20px]">
            {/* Right Main Step Column */}
            <div className="w-full flex-1 min-w-0 space-y-[20px]">
              {/* STEP 1: BASKET (Figma 555:3838) */}
              {step === "basket" && (
                <section className="space-y-[20px]" aria-label="اقلام سبد خرید">
                  <div className="flex items-center justify-between gap-3 w-full">
                    <div className="flex items-center gap-[10px]">
                      <span className="w-[11px] h-[11px] rounded-[3px] bg-[#F57313] shrink-0" />
                      <h1 className="text-[16px] lg:text-[18px] font-[600] text-[#292A33]">
                        سبد خرید
                      </h1>
                    </div>

                    <button
                      type="button"
                      disabled={clearCart.isPending}
                      onClick={handleClearAll}
                      className="bg-[#FFF3EB] hover:bg-[#ffe7d6] text-[#F57313] h-[36px] px-[11px] py-[6px] rounded-full inline-flex items-center gap-[5px] text-[12px] sm:text-[13px] font-[400] transition-colors cursor-pointer disabled:opacity-50 shrink-0"
                    >
                      <span>پاک کردن سبد خرید</span>
                      <ClearCartTrashIcon />
                    </button>
                  </div>

                  <div className="flex flex-col gap-[20px]">
                    {items.map((item) => {
                      const isFav = wishlistIds.includes(Number(item.productId));
                      return (
                        <CartItem
                          key={item.id}
                          item={item}
                          isFav={isFav}
                          busy={updateCartItem.isPending || removeCartItem.isPending}
                          wishlistBusy={toggleWishlist.isPending}
                          onIncrement={() =>
                            handleUpdateQty(item, Number(item.quantity || 1) + 1)
                          }
                          onDecrementOrRemove={() =>
                            handleUpdateQty(item, Number(item.quantity || 1) - 1)
                          }
                          onToggleWishlist={() => handleToggleItemWishlist(item.productId)}
                        />
                      );
                    })}
                  </div>
                </section>
              )}

              {/* STEP 2: SHIPPING & BUYER INFO (Figma 621:3856 & 1040:14011) */}
              {step === "shipping" && (
                <CheckoutShippingStep
                  currentUser={currentUser}
                  isPreviewMode={isDemoCheckout}
                  buyerType={buyerType}
                  onBuyerTypeChange={setBuyerType}
                  buyerInfo={buyerInfo}
                  onOpenBuyerModal={(mode) => {
                    setBuyerModalMode(mode);
                    setBuyerModalOpen(true);
                  }}
                  selectedAddress={selectedAddress}
                  onOpenChooseAddressModal={() => setChooseAddressOpen(true)}
                  onOpenAddAddressModal={() => {
                    setEditingAddress(null);
                    setPickedLocation(null);
                    setAddAddressOpen(true);
                  }}
                  shippingMethods={shippingMethods}
                  shippingMethodId={shippingMethodId}
                  onSelectShippingMethod={setShippingMethodId}
                  shippingNotes={shippingNotes}
                  onShippingNotesChange={setShippingNotes}
                  deliveryDate={deliveryDate}
                  onDeliveryDateChange={setDeliveryDate}
                />
              )}

              {/* STEP 3: PAYMENT (Figma 669:2980 & 1049:6976) */}
              {step === "payment" && (
                <CheckoutPaymentStep
                  onlineGateways={onlineGateways}
                  installmentGateways={installmentGateways}
                  bnplEligibility={bnplEligibility}
                  otherPaymentMethods={otherPaymentMethods}
                  paymentMethod={paymentMethod}
                  paymentGateway={paymentGateway}
                  onSelectPaymentMethod={setPaymentMethod}
                  onSelectPaymentGateway={setPaymentGateway}
                  walletBalance={
                    isDemoCheckout
                      ? 1300000
                      : Number(
                          liveWalletData?.balance ??
                            currentUser?.walletBalance ??
                            0
                        )
                  }
                  payableTotal={finalPayable}
                  discountSectionOpen={discountSectionOpen}
                  onOpenDiscountSection={() => setDiscountSectionOpen(true)}
                  couponInput={couponInput}
                  onCouponInputChange={setCouponInput}
                  onApplyCoupon={handleApplyCoupon}
                  isValidatingCoupon={validateCoupon.isPending}
                  couponMsg={couponMsg}
                  appliedCoupon={appliedCoupon}
                  onRemoveCoupon={() => {
                    setAppliedCoupon(null);
                    setCouponInput("");
                    setCouponMsg(null);
                  }}
                  giftCardMsg={giftCardMsg}
                  appliedGiftCard={appliedGiftCard}
                  onRemoveGiftCard={() => {
                    setAppliedGiftCard(null);
                    setGiftCardInput("");
                    setGiftCardMsg(null);
                  }}
                  onOpenGiftCardModal={() => setGiftCardModalOpen(true)}
                  activeShippingMethod={activeShippingMethod}
                  deliveryDate={deliveryDate}
                  items={items}
                />
              )}
            </div>

            {/* Left Sticky Sidebar Column (337px on desktop) */}
            <aside className="w-full lg:w-[337px] shrink-0 flex flex-col gap-[20px] lg:sticky lg:top-6">
              <CartSummary
                step={step}
                totalItems={totalItems}
                totalDiscountDisplay={
                  productDiscount +
                  clubDiscount +
                  upsellExtraDiscount +
                  couponDiscount +
                  giftCardDiscount
                }
                shippingCost={shippingCost}
                shippingMethodId={shippingMethodId}
                hasSelectedAddress={Boolean(selectedAddress)}
                clubDiscount={clubDiscount}
                upsellExtraDiscount={upsellExtraDiscount}
                couponDiscount={couponDiscount}
                appliedCouponCode={appliedCoupon?.code || ""}
                giftCardDiscount={giftCardDiscount}
                appliedGiftCardCode={appliedGiftCard?.code || ""}
                finalPayable={finalPayable}
                isSubmitting={placeOrder.isPending}
                paymentDisabled={(() => {
                  const currentWalletBal = isDemoCheckout
                    ? 1300000
                    : Number(liveWalletData?.balance ?? currentUser?.walletBalance ?? 0);
                  if (paymentMethod === "wallet" && finalPayable > currentWalletBal) {
                    return true;
                  }
                  const isBnplMethod =
                    paymentMethod === "installment" ||
                    installmentGateways.some((g) => g.id === paymentMethod);
                  if (isBnplMethod) {
                    const activeId =
                      paymentMethod === "installment" ? paymentGateway : paymentMethod;
                    const elig = (Array.isArray(bnplEligibility) ? bnplEligibility : []).find(
                      (e) => String(e.id || "").toLowerCase() === String(activeId || "").toLowerCase()
                    );
                    if (elig && elig.eligible === false) return true;
                  }
                  return false;
                })()}
                paymentDisabledReason={(() => {
                  const currentWalletBal = isDemoCheckout
                    ? 1300000
                    : Number(liveWalletData?.balance ?? currentUser?.walletBalance ?? 0);
                  if (paymentMethod === "wallet" && finalPayable > currentWalletBal) {
                    return "موجودی کیف پول برای پرداخت کامل سفارش کافی نیست.";
                  }
                  const isBnplMethod =
                    paymentMethod === "installment" ||
                    installmentGateways.some((g) => g.id === paymentMethod);
                  if (isBnplMethod) {
                    const activeId =
                      paymentMethod === "installment" ? paymentGateway : paymentMethod;
                    const elig = (Array.isArray(bnplEligibility) ? bnplEligibility : []).find(
                      (e) => String(e.id || "").toLowerCase() === String(activeId || "").toLowerCase()
                    );
                    if (elig && elig.eligible === false) {
                      return elig.ineligibleReason || "مبلغ سفارش خارج از سقف مجاز این درگاه اقساطی است.";
                    }
                  }
                  return "";
                })()}
                onNextStep={() => {
                  if (step === "basket") {
                    if (!isLoggedIn && !isDemoCheckout) {
                      redirectToLoginForCheckout("shipping");
                      return;
                    }
                    setErrorMsg("");
                    setStep("shipping");
                    window.scrollTo({ top: 0, behavior: "smooth" });
                  } else if (step === "shipping") {
                    if (!isLoggedIn && !isDemoCheckout) {
                      redirectToLoginForCheckout("shipping");
                      return;
                    }
                    handleProceedFromShipping();
                  }
                }}
                onPrevStep={
                  step === "basket"
                    ? undefined
                    : () => {
                        setErrorMsg("");
                        setStep(step === "payment" ? "shipping" : "basket");
                        window.scrollTo({ top: 0, behavior: "smooth" });
                      }
                }
                onPlaceOrder={handlePlaceOrder}
              />

              {/* Customer Club / Loyalty Card — only shown when user is logged in, on Basket & Shipping steps */}
              {isLoggedIn && loyalty && step !== "payment" && (
                <CartRankingBox
                  tierName={loyalty.tierName}
                  pointsBalance={loyalty.pointsBalance}
                  estimatedPoints={loyalty.estimatedPoints}
                  tierDiscount={clubDiscount}
                />
              )}

              {/* Cross-Sell Upsell Suggestions — Basket only */}
              {step === "basket" && (
                <CartUpsellSuggestions
                  upsells={upsells}
                  onQuickAdd={handleQuickAddUpsell}
                  busy={addToCart.isPending}
                />
              )}
            </aside>
          </div>

          {/* Bottom Recommended Products 5-Card Slider — Basket only */}
          {step === "basket" && (
            <RecommendedProductsSlider
              excludeProductIds={items.map((it) => it.productId)}
            />
          )}
        </div>
      )}

      {/* Checkout Modals matching Figma 775:5518, 679:3041, 679:3406, 1105:8157 */}
      <BuyerInfoModal
        open={buyerModalOpen}
        mode={buyerModalMode}
        initialData={buyerInfo}
        isSaving={updateProfile.isPending}
        onClose={() => setBuyerModalOpen(false)}
        onSave={handleSaveBuyerInfo}
      />

      <ChooseAddressModal
        open={chooseAddressOpen}
        addresses={addresses}
        selectedAddressId={selectedAddressId}
        onClose={() => setChooseAddressOpen(false)}
        onSelect={(id) => setSelectedAddressId(id)}
        onAddNew={() => {
          setChooseAddressOpen(false);
          setEditingAddress(null);
          setPickedLocation(null);
          setAddAddressOpen(true);
        }}
        onEditAddress={(addr) => {
          setChooseAddressOpen(false);
          setEditingAddress(addr);
          const lat = addr.latitude ?? addr.lat;
          const lng = addr.longitude ?? addr.lng;
          setPickedLocation(lat && lng ? { lat, lng } : null);
          setAddAddressOpen(true);
        }}
      />

      <AddEditAddressModal
        open={addAddressOpen}
        editingAddress={editingAddress}
        isSaving={createAddress.isPending || updateAddress.isPending}
        pickedLocation={pickedLocation}
        onClose={() => {
          setAddAddressOpen(false);
          setEditingAddress(null);
        }}
        onOpenLocationPicker={() => {
          setAddAddressOpen(false);
          setLocationPickerOpen(true);
        }}
        onSave={handleSaveAddressModal}
      />

      <LocationPickerModal
        open={locationPickerOpen}
        initialPosition={pickedLocation}
        onClose={() => {
          setLocationPickerOpen(false);
          setAddAddressOpen(true);
        }}
        onConfirm={(pos) => {
          setPickedLocation(pos);
          setLocationPickerOpen(false);
          setAddAddressOpen(true);
        }}
      />

      <GiftCardModal
        open={giftCardModalOpen}
        giftCardInput={giftCardInput}
        onGiftCardInputChange={setGiftCardInput}
        onVerifyGiftCardCode={handleApplyGiftCard}
        onSelectSavedCard={handleSelectSavedGiftCard}
        isVerifying={validateGiftCard.isPending}
        giftCardMsg={giftCardMsg}
        savedCards={
          isDemoCheckout
            ? DEMO_GIFT_CARDS
            : Array.isArray(liveGiftCardsData?.cards)
            ? liveGiftCardsData.cards.filter((c) => c.status === "valid")
            : []
        }
        onClose={() => setGiftCardModalOpen(false)}
      />
    </div>
  );
}

export default function CartPage() {
  return (
    <Suspense
      fallback={
        <div className="max-w-[1340px] mx-auto px-4 py-12 yekanImp">
          <div className="bg-white border border-[#E6E7EF] rounded-[20px] py-20 text-center text-[#6F7285] text-[14px]">
            در حال بارگذاری سبد خرید...
          </div>
        </div>
      }
    >
      <CartPageContent />
    </Suspense>
  );
}

"use client";

import { useQuery } from "@tanstack/react-query";
import axiosInstance from "@/lib/axios";

/**
 * Default DaiTech headquarters coordinates (Valiasr Sq / Keshavarz Blvd, Tehran).
 */
export const DEFAULT_NESHAN_CENTER = {
  lat: 35.7097,
  lng: 51.4046,
};

/**
 * Coordinates of Iranian provincial capitals and major cities used as fallback
 * when an existing address does not have exact saved (latitude, longitude) yet.
 */
export const IRAN_CITY_COORDS = {
  تهران: { lat: 35.7097, lng: 51.4046 },
  کرج: { lat: 35.8400, lng: 50.9391 },
  البرز: { lat: 35.8400, lng: 50.9391 },
  اصفهان: { lat: 32.6546, lng: 51.6680 },
  مشهد: { lat: 36.2972, lng: 59.6067 },
  "خراسان رضوی": { lat: 36.2972, lng: 59.6067 },
  شیراز: { lat: 29.5918, lng: 52.5837 },
  فارس: { lat: 29.5918, lng: 52.5837 },
  تبریز: { lat: 38.0962, lng: 46.2738 },
  میانه: { lat: 37.4210, lng: 47.7150 },
  مراغه: { lat: 37.3919, lng: 46.2391 },
  مرند: { lat: 38.4329, lng: 45.7749 },
  "آذربایجان شرقی": { lat: 38.0962, lng: 46.2738 },
  ارومیه: { lat: 37.5527, lng: 45.0761 },
  "آذربایجان غربی": { lat: 37.5527, lng: 45.0761 },
  اهواز: { lat: 31.3183, lng: 48.6706 },
  خوزستان: { lat: 31.3183, lng: 48.6706 },
  رشت: { lat: 37.2808, lng: 49.5832 },
  گیلان: { lat: 37.2808, lng: 49.5832 },
  ساری: { lat: 36.5633, lng: 53.0601 },
  مازندران: { lat: 36.5633, lng: 53.0601 },
  قم: { lat: 34.6401, lng: 50.8764 },
  کرمانشاه: { lat: 34.3142, lng: 47.0650 },
  کرمان: { lat: 30.2839, lng: 57.0834 },
  یزد: { lat: 31.8974, lng: 54.3569 },
  همدان: { lat: 34.7982, lng: 48.5146 },
  اراک: { lat: 34.0954, lng: 49.7013 },
  مرکزی: { lat: 34.0954, lng: 49.7013 },
  قزوین: { lat: 36.2688, lng: 50.0041 },
  زنجان: { lat: 36.6769, lng: 48.4963 },
  اردبیل: { lat: 38.2498, lng: 48.2933 },
  بندرعباس: { lat: 27.1832, lng: 56.2666 },
  هرمزگان: { lat: 27.1832, lng: 56.2666 },
  بوشهر: { lat: 28.9234, lng: 50.8203 },
  زاهدان: { lat: 29.4963, lng: 60.8629 },
  "سیستان و بلوچستان": { lat: 29.4963, lng: 60.8629 },
  سنندج: { lat: 35.3219, lng: 46.9862 },
  کردستان: { lat: 35.3219, lng: 46.9862 },
  خرم‌آباد: { lat: 33.4878, lng: 48.3558 },
  لرستان: { lat: 33.4878, lng: 48.3558 },
  گرگان: { lat: 36.8456, lng: 54.4393 },
  گلستان: { lat: 36.8456, lng: 54.4393 },
  سمنان: { lat: 35.5769, lng: 53.3953 },
  بیرجند: { lat: 32.8663, lng: 59.2211 },
  "خراسان جنوبی": { lat: 32.8663, lng: 59.2211 },
  بجنورد: { lat: 37.4747, lng: 57.3290 },
  "خراسان شمالی": { lat: 37.4747, lng: 57.3290 },
  شهرکرد: { lat: 32.3256, lng: 50.8644 },
  "چهارمحال و بختیاری": { lat: 32.3256, lng: 50.8644 },
  یاسوج: { lat: 30.6684, lng: 51.5880 },
  "کهگیلویه و بویراحمد": { lat: 30.6684, lng: 51.5880 },
  ایلام: { lat: 33.6374, lng: 46.4227 },
  کاشان: { lat: 33.9850, lng: 51.4100 },
  کیش: { lat: 26.5325, lng: 53.9868 },
};

function normalizePersianKey(val) {
  return String(val || "")
    .trim()
    .replace(/ي/g, "ی")
    .replace(/ك/g, "ک");
}

/**
 * Resolves exact (lat, lng) from an address object, or falls back cleanly to city/province coords.
 */
export function resolveAddressPosition(addr, fallbackCenter = DEFAULT_NESHAN_CENTER) {
  const lat = Number(addr?.latitude ?? addr?.lat);
  const lng = Number(addr?.longitude ?? addr?.lng);
  if (Number.isFinite(lat) && Number.isFinite(lng) && lat !== 0 && lng !== 0) {
    return { lat, lng, isExact: true };
  }

  const cityKey = normalizePersianKey(addr?.city);
  if (cityKey && IRAN_CITY_COORDS[cityKey]) {
    return { ...IRAN_CITY_COORDS[cityKey], isExact: false };
  }

  const provKey = normalizePersianKey(addr?.province);
  if (provKey && IRAN_CITY_COORDS[provKey]) {
    return { ...IRAN_CITY_COORDS[provKey], isExact: false };
  }

  return {
    lat: fallbackCenter?.lat ?? DEFAULT_NESHAN_CENTER.lat,
    lng: fallbackCenter?.lng ?? DEFAULT_NESHAN_CENTER.lng,
    isExact: false,
  };
}

/**
 * Fetches central Neshan Maps Platform public configuration from backend (/api/maps/neshan/config).
 * Never contains ServiceApiKey (all REST/Static calls are proxied server-side).
 */
export function useNeshanConfig() {
  return useQuery({
    queryKey: ["neshan-map-config"],
    queryFn: async () => {
      try {
        const { data } = await axiosInstance.get("/maps/neshan/config");
        return data;
      } catch {
        return {
          enabled: true,
          provider: "neshan",
          hasWebKey: false,
          hasServiceKey: false,
          webKey: "",
          mapType: "dreamy",
          defaultCenter: DEFAULT_NESHAN_CENTER,
          defaultZoom: 15,
          storeLocation: {
            ...DEFAULT_NESHAN_CENTER,
            label: "فروشگاه تخصصی دای‌تک",
            address:
              "تهران، میدان ولیعصر، بلوار کشاورز، بعد از فلسطین، نبش کبکانیان، پلاک ۳، طبقه ۳، واحد ۱۳",
          },
          sdk: {
            jsUrl: "https://static.neshan.org/sdk/leaflet/v1.9.4/neshan-sdk/v1.0.8/index.js",
            cssUrl: "https://static.neshan.org/sdk/leaflet/v1.9.4/neshan-sdk/v1.0.8/index.css",
          },
        };
      }
    },
    staleTime: 5 * 60 * 1000,
    retry: 1,
  });
}

/**
 * Calls server-side proxied Neshan Reverse Geocoding API (/api/maps/neshan/reverse -> v5/reverse).
 */
export async function reverseGeocodeNeshan(lat, lng) {
  const { data } = await axiosInstance.get("/maps/neshan/reverse", {
    params: { lat, lng },
  });
  return data;
}

/**
 * Calls server-side proxied Neshan Place Search API (/api/maps/neshan/search -> v1/search).
 */
export async function searchNeshanPlaces(term, center = DEFAULT_NESHAN_CENTER) {
  const cleaned = String(term || "").trim();
  if (cleaned.length < 2) {
    return { provider: "neshan", count: 0, items: [] };
  }
  const { data } = await axiosInstance.get("/maps/neshan/search", {
    params: {
      term: cleaned,
      lat: center?.lat ?? DEFAULT_NESHAN_CENTER.lat,
      lng: center?.lng ?? DEFAULT_NESHAN_CENTER.lng,
    },
  });
  return data;
}

/**
 * Calls server-side proxied Neshan Forward Geocoding API (/api/maps/neshan/geocode -> v4/geocoding).
 */
export async function geocodeNeshanAddress(address) {
  const cleaned = String(address || "").trim();
  if (cleaned.length < 2) return null;
  const { data } = await axiosInstance.get("/maps/neshan/geocode", {
    params: { address: cleaned },
  });
  return data;
}

/**
 * Builds the backend-proxied Neshan Static Map image URL (/api/maps/neshan/static -> v4/static).
 * Safe to use directly in <img src="..." /> without exposing any API key.
 */
export function getNeshanStaticMapUrl({
  lat,
  lng,
  zoom = 15,
  width = 420,
  height = 300,
  type,
}) {
  const params = new URLSearchParams({
    lat: Number(lat).toFixed(6),
    lng: Number(lng).toFixed(6),
    zoom: String(zoom),
    width: String(width),
    height: String(height),
  });
  if (type) params.set("type", type);
  const apiBase = (process.env.NEXT_PUBLIC_API_BASE_URL || "/api").replace(/\/+$/, "");
  return `${apiBase}/maps/neshan/static?${params.toString()}`;
}

/**
 * Deep link to open a coordinate directly in Neshan Navigator app / web.
 */
export function getNeshanNavigationUrl(lat, lng) {
  const nLat = Number(lat);
  const nLng = Number(lng);
  if (!Number.isFinite(nLat) || !Number.isFinite(nLng)) {
    return `https://nshn.ir/?lat=${DEFAULT_NESHAN_CENTER.lat}&lng=${DEFAULT_NESHAN_CENTER.lng}`;
  }
  return `https://nshn.ir/?lat=${nLat.toFixed(6)}&lng=${nLng.toFixed(6)}`;
}

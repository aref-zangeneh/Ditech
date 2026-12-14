"use client";

import React, { useCallback, useEffect, useMemo, useRef, useState } from "react";
import clsx from "clsx";
import L from "leaflet";
import "leaflet/dist/leaflet.css";
import {
  DEFAULT_NESHAN_CENTER,
  getNeshanNavigationUrl,
  getNeshanStaticMapUrl,
  resolveAddressPosition,
  reverseGeocodeNeshan,
  searchNeshanPlaces,
  useNeshanConfig,
} from "@/hooks/useNeshanMap";

const DEFAULT_NESHAN_JS =
  "https://static.neshan.org/sdk/leaflet/v1.9.4/neshan-sdk/v1.0.8/index.js";
const DEFAULT_NESHAN_CSS =
  "https://static.neshan.org/sdk/leaflet/v1.9.4/neshan-sdk/v1.0.8/index.css";

let neshanSdkPromise = null;

/**
 * Loads the official Neshan Leaflet Web SDK once per browser session when a Web Map Key is configured.
 * Resolves to window.L (with Neshan map tile support) or null if offline/unavailable.
 */
function loadNeshanLeafletSdk(jsUrl = DEFAULT_NESHAN_JS, cssUrl = DEFAULT_NESHAN_CSS) {
  if (typeof window === "undefined") return Promise.resolve(null);
  if (window.__DAITECH_NESHAN_L__ && window.__DAITECH_NESHAN_L__.Map) {
    return Promise.resolve(window.__DAITECH_NESHAN_L__);
  }
  if (neshanSdkPromise) return neshanSdkPromise;

  neshanSdkPromise = new Promise((resolve) => {
    try {
      if (cssUrl && !document.querySelector('link[data-neshan-sdk="css"]')) {
        const link = document.createElement("link");
        link.rel = "stylesheet";
        link.href = cssUrl;
        link.setAttribute("data-neshan-sdk", "css");
        document.head.appendChild(link);
      }

      const existingScript = document.querySelector('script[data-neshan-sdk="js"]');
      if (existingScript) {
        if (window.L && window.L.Map) {
          window.__DAITECH_NESHAN_L__ = window.L;
          resolve(window.L);
          return;
        }
        existingScript.addEventListener("load", () => {
          window.__DAITECH_NESHAN_L__ = window.L || null;
          resolve(window.__DAITECH_NESHAN_L__);
        });
        existingScript.addEventListener("error", () => resolve(null));
        return;
      }

      const script = document.createElement("script");
      script.src = jsUrl || DEFAULT_NESHAN_JS;
      script.async = true;
      script.setAttribute("data-neshan-sdk", "js");
      const timer = window.setTimeout(() => resolve(null), 6500);
      script.onload = () => {
        window.clearTimeout(timer);
        if (window.L && window.L.Map) {
          window.__DAITECH_NESHAN_L__ = window.L;
          resolve(window.L);
        } else {
          resolve(null);
        }
      };
      script.onerror = () => {
        window.clearTimeout(timer);
        resolve(null);
      };
      document.head.appendChild(script);
    } catch {
      resolve(null);
    }
  });

  return neshanSdkPromise;
}

function createDaiTechPinIcon(leafletLib) {
  return leafletLib.divIcon({
    className: "daitech-neshan-pin",
    html: `<div style="position:relative;width:36px;height:44px;display:flex;align-items:center;justify-content:center;filter:drop-shadow(0 6px 10px rgba(245,115,19,0.35));">
      <svg width="36" height="44" viewBox="0 0 36 44" fill="none" xmlns="http://www.w3.org/2000/svg">
        <path d="M18 1.5C9.44 1.5 2.5 8.44 2.5 17C2.5 28.4 16.03 40.96 17.11 41.94C17.61 42.4 18.39 42.4 18.89 41.94C19.97 40.96 33.5 28.4 33.5 17C33.5 8.44 26.56 1.5 18 1.5Z" fill="#F57313" stroke="#FFFFFF" stroke-width="2.5"/>
        <circle cx="18" cy="17" r="6" fill="#FFFFFF"/>
        <circle cx="18" cy="17" r="2.5" fill="#F57313"/>
      </svg>
    </div>`,
    iconSize: [36, 44],
    iconAnchor: [18, 42],
    popupAnchor: [0, -38],
  });
}

function toPersianNum(str) {
  return String(str ?? "").replace(/\d/g, (d) => "۰۱۲۳۴۵۶۷۸۹"[Number(d)]);
}

function NeshanBadge({ isLiveTiles = false, compact = false }) {
  return (
    <span
      className={clsx(
        "inline-flex items-center gap-[5px] rounded-full bg-white/92 backdrop-blur-[4px] border border-[#E6E7EF] shadow-xs text-[#292A33] select-none pointer-events-none",
        compact ? "px-[8px] py-[2px] text-[10px]" : "px-[10px] py-[4px] text-[11px]"
      )}
    >
      <span
        className={clsx(
          "rounded-full shrink-0",
          compact ? "w-[6px] h-[6px]" : "w-[7px] h-[7px]",
          isLiveTiles ? "bg-[#14C753]" : "bg-[#2C6BFF]"
        )}
      />
      <span className="font-[500]">نقشه نشان</span>
    </span>
  );
}

/**
 * Lightweight Thumbnail Card (mode="thumbnail")
 * Uses backend-proxied Neshan Static Map API when ServiceApiKey is configured,
 * and gracefully falls back to a crisp Persian architectural street preview card.
 */
function NeshanThumbnail({
  position,
  address,
  city,
  province,
  zoom = 15,
  className = "",
  onClick,
  showNeshanLink = false,
}) {
  const { data: config } = useNeshanConfig();
  const [imgFailed, setImgFailed] = useState(false);

  const resolved = useMemo(() => {
    if (position?.lat && position?.lng) {
      return {
        lat: Number(position.lat),
        lng: Number(position.lng),
        isExact: true,
      };
    }
    return resolveAddressPosition(
      address || { city, province },
      config?.defaultCenter || DEFAULT_NESHAN_CENTER
    );
  }, [position, address, city, province, config]);

  const staticUrl = useMemo(() => {
    if (!config?.enabled || !config?.hasServiceKey || imgFailed) return null;
    return getNeshanStaticMapUrl({
      lat: resolved.lat,
      lng: resolved.lng,
      zoom,
      width: 460,
      height: 360,
      type: config?.mapType,
    });
  }, [config, resolved.lat, resolved.lng, zoom, imgFailed]);

  useEffect(() => {
    setImgFailed(false);
  }, [resolved.lat, resolved.lng, config?.hasServiceKey]);

  const displayLabel =
    city || address?.city || province || address?.province || "تهران";

  const WrapperTag = onClick ? "button" : "div";

  return (
    <WrapperTag
      type={onClick ? "button" : undefined}
      onClick={onClick}
      className={clsx(
        "relative overflow-hidden rounded-[16px] bg-[#F1F1FB] border border-[#E6E7EF]/70 flex items-center justify-center shrink-0 yekanImp",
        onClick && "cursor-pointer group hover:border-[#F57313]/50 transition-colors",
        className
      )}
    >
      {staticUrl ? (
        <img
          src={staticUrl}
          alt={`موقعیت ${displayLabel} روی نقشه نشان`}
          onError={() => setImgFailed(true)}
          className="absolute inset-0 w-full h-full object-cover"
          loading="lazy"
        />
      ) : (
        <>
          <svg
            viewBox="0 0 250 210"
            className="absolute inset-0 w-full h-full opacity-65"
            fill="none"
            xmlns="http://www.w3.org/2000/svg"
            aria-hidden="true"
          >
            <rect width="250" height="210" fill="#F4F5FC" />
            <path d="M0 44H250M0 112H250M0 172H250" stroke="#E2E5F6" strokeWidth="6" />
            <path d="M56 0V210M136 0V210M206 0V210" stroke="#E2E5F6" strokeWidth="6" />
            <path d="M12 198L238 22" stroke="#D9DDF2" strokeWidth="4.5" />
            <rect x="68" y="56" width="52" height="42" rx="7" fill="#E8EBF9" />
            <rect x="148" y="124" width="46" height="36" rx="7" fill="#E8EBF9" />
            <circle cx="136" cy="112" r="18" fill="#FFF3EB" opacity="0.9" />
          </svg>
          <div className="relative z-10 flex flex-col items-center gap-[6px]">
            <span className="w-[38px] h-[38px] rounded-full bg-white border border-[#F57313]/30 shadow-xs flex items-center justify-center group-hover:scale-105 transition-transform">
              <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                <path
                  d="M12 21C12 21 18.5 15.6 18.5 10.2C18.5 6.61 15.59 3.7 12 3.7C8.41 3.7 5.5 6.61 5.5 10.2C5.5 15.6 12 21 12 21Z"
                  fill="#FFF3EB"
                  stroke="#F57313"
                  strokeWidth="1.7"
                  strokeLinejoin="round"
                />
                <circle cx="12" cy="10.2" r="2.3" fill="#F57313" />
              </svg>
            </span>
            <span className="px-[10px] py-[2px] rounded-full bg-white/95 border border-[#E6E7EF] text-[11px] font-[500] text-[#292A33] shadow-2xs max-w-[150px] truncate">
              {displayLabel}
            </span>
          </div>
        </>
      )}

      {/* Subtle Neshan platform badge */}
      <div className="absolute bottom-[8px] right-[8px] z-10">
        <NeshanBadge isLiveTiles={Boolean(staticUrl)} compact />
      </div>

      {showNeshanLink && !onClick && (
        <a
          href={getNeshanNavigationUrl(resolved.lat, resolved.lng)}
          target="_blank"
          rel="noopener noreferrer"
          onClick={(e) => e.stopPropagation()}
          title="مسیریابی در نشان"
          className="absolute top-[8px] left-[8px] z-10 px-[8px] py-[3px] rounded-full bg-white/95 hover:bg-[#FFF3EB] border border-[#E6E7EF] hover:border-[#F57313]/40 text-[10px] font-[500] text-[#F57313] transition-colors"
        >
          مسیریابی
        </a>
      )}
    </WrapperTag>
  );
}

/**
 * Universal, reusable Neshan Maps Platform client component.
 *
 * Modes:
 * - "picker": Interactive map + Neshan Place Search + Draggable Pin + GPS + Live Reverse Geocoding
 * - "view": Interactive read-only map + DaiTech Pin + Popup + "مسیریابی در نشان" external button
 * - "thumbnail": Ultra-lightweight static map preview for address cards (uses Neshan Static Map API when configured)
 */
export default function NeshanMapClient({
  mode = "picker",
  position = null,
  address = null,
  city = "",
  province = "",
  zoom,
  mapType,
  className = "",
  markerTitle = "",
  markerAddress = "",
  showSearch = true,
  showMyLocation = true,
  showAddressBar = true,
  showNeshanNavButton = true,
  showNeshanLink = false,
  onLocationChange,
  onMapClick,
  onClick,
  viewOnly = false,
}) {
  const effectiveMode = viewOnly && mode === "picker" ? "view" : mode;
  const { data: config } = useNeshanConfig();

  // Fast path: lightweight thumbnail card
  if (effectiveMode === "thumbnail") {
    return (
      <NeshanThumbnail
        position={position}
        address={address}
        city={city}
        province={province}
        zoom={zoom || 15}
        className={className}
        onClick={onClick}
        showNeshanLink={showNeshanLink}
      />
    );
  }

  const initialPos = useMemo(() => {
    if (position?.lat && position?.lng) {
      return { lat: Number(position.lat), lng: Number(position.lng) };
    }
    if (address) {
      const r = resolveAddressPosition(address, config?.defaultCenter || DEFAULT_NESHAN_CENTER);
      return { lat: r.lat, lng: r.lng };
    }
    if (config?.defaultCenter?.lat && config?.defaultCenter?.lng) {
      return {
        lat: Number(config.defaultCenter.lat),
        lng: Number(config.defaultCenter.lng),
      };
    }
    return DEFAULT_NESHAN_CENTER;
  }, [position?.lat, position?.lng, address, config?.defaultCenter?.lat, config?.defaultCenter?.lng]);

  const effectiveZoom = zoom || config?.defaultZoom || 15;
  const isPicker = effectiveMode === "picker";

  const containerRef = useRef(null);
  const mapRef = useRef(null);
  const markerRef = useRef(null);
  const reverseTimerRef = useRef(null);
  const searchTimerRef = useRef(null);
  const onLocationChangeRef = useRef(onLocationChange);
  const onMapClickRef = useRef(onMapClick);

  onLocationChangeRef.current = onLocationChange;
  onMapClickRef.current = onMapClick;

  const [coords, setCoords] = useState(initialPos);
  const [isUsingNeshanTiles, setIsUsingNeshanTiles] = useState(false);
  const [mapReady, setMapReady] = useState(false);

  // Reverse geocoding state
  const [resolvedAddress, setResolvedAddress] = useState(null);
  const [reverseLoading, setReverseLoading] = useState(false);

  // Search state (picker mode)
  const [searchTerm, setSearchTerm] = useState("");
  const [searchResults, setSearchResults] = useState([]);
  const [searchLoading, setSearchLoading] = useState(false);
  const [searchOpen, setSearchOpen] = useState(false);
  const [gpsLoading, setGpsLoading] = useState(false);
  const [gpsError, setGpsError] = useState("");

  const triggerReverseGeocode = useCallback((lat, lng) => {
    if (!isPicker) return;
    if (reverseTimerRef.current) clearTimeout(reverseTimerRef.current);
    setReverseLoading(true);
    reverseTimerRef.current = setTimeout(async () => {
      try {
        const res = await reverseGeocodeNeshan(lat, lng);
        setResolvedAddress(res);
        onLocationChangeRef.current?.({
          lat,
          lng,
          formattedAddress: res?.formattedAddress || "",
          province: res?.province || "",
          city: res?.city || "",
          neighbourhood: res?.neighbourhood || "",
          routeName: res?.routeName || "",
          provider: res?.provider || "neshan",
        });
      } catch {
        onLocationChangeRef.current?.({ lat, lng });
      } finally {
        setReverseLoading(false);
      }
    }, 320);
  }, [isPicker]);

  const updatePoint = useCallback(
    (nextLat, nextLng, { pan = false, zoomTo = null } = {}) => {
      const lat = Number(Number(nextLat).toFixed(6));
      const lng = Number(Number(nextLng).toFixed(6));
      if (!Number.isFinite(lat) || !Number.isFinite(lng)) return;

      setCoords({ lat, lng });
      if (markerRef.current) {
        markerRef.current.setLatLng([lat, lng]);
      }
      if (pan && mapRef.current) {
        if (zoomTo) {
          mapRef.current.setView([lat, lng], zoomTo, { animate: false });
        } else {
          mapRef.current.panTo([lat, lng], { animate: false });
        }
        window.setTimeout(() => {
          try {
            mapRef.current?.invalidateSize();
          } catch {
            // ignore
          }
        }, 120);
      }
      onMapClickRef.current?.({ lat, lng });
      triggerReverseGeocode(lat, lng);
    },
    [triggerReverseGeocode]
  );

  // Sync external position prop changes cleanly
  useEffect(() => {
    if (!position?.lat || !position?.lng) return;
    const pLat = Number(position.lat);
    const pLng = Number(position.lng);
    if (!Number.isFinite(pLat) || !Number.isFinite(pLng)) return;
    if (Math.abs(pLat - coords.lat) < 0.00001 && Math.abs(pLng - coords.lng) < 0.00001) {
      return;
    }
    setCoords({ lat: pLat, lng: pLng });
    if (markerRef.current) markerRef.current.setLatLng([pLat, pLng]);
    if (mapRef.current) mapRef.current.panTo([pLat, pLng], { animate: true });
  }, [position?.lat, position?.lng]);

  // Initialize Leaflet / Neshan Web SDK map instance
  useEffect(() => {
    let cancelled = false;
    let createdMap = null;

    async function initMap() {
      if (!containerRef.current) return;

      const webKey = config?.enabled && config?.hasWebKey ? config?.webKey : "";
      let activeLib = L;
      let liveNeshan = false;

      if (webKey) {
        const loadedNeshanL = await loadNeshanLeafletSdk(
          config?.sdk?.jsUrl,
          config?.sdk?.cssUrl
        );
        if (cancelled) return;
        if (loadedNeshanL && loadedNeshanL.Map) {
          activeLib = loadedNeshanL;
          liveNeshan = true;
        }
      }

      if (cancelled || !containerRef.current) return;

      // Clear previous Leaflet container tag if remounting
      if (containerRef.current._leaflet_id) {
        containerRef.current._leaflet_id = null;
      }

      const startLat = coords.lat || initialPos.lat;
      const startLng = coords.lng || initialPos.lng;

      if (liveNeshan) {
        createdMap = new activeLib.Map(containerRef.current, {
          key: webKey,
          maptype: mapType || config?.mapType || "dreamy",
          poi: true,
          traffic: false,
          center: [startLat, startLng],
          zoom: effectiveZoom,
          scrollWheelZoom: isPicker,
          zoomControl: false,
          attributionControl: false,
        });
      } else {
        createdMap = activeLib.map(containerRef.current, {
          center: [startLat, startLng],
          zoom: effectiveZoom,
          scrollWheelZoom: isPicker,
          zoomControl: false,
          attributionControl: false,
        });
        activeLib
          .tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
            maxZoom: 19,
          })
          .addTo(createdMap);
      }

      const pinIcon = createDaiTechPinIcon(activeLib);
      const marker = activeLib
        .marker([startLat, startLng], {
          icon: pinIcon,
          draggable: isPicker,
        })
        .addTo(createdMap);

      if (!isPicker && (markerTitle || markerAddress)) {
        const safeTitle = String(markerTitle || "").replace(/[<>]/g, "");
        const safeAddr = String(markerAddress || "").replace(/[<>]/g, "");
        marker.bindPopup(
          `<div dir="rtl" style="font-family:inherit;text-align:right;min-width:170px;line-height:1.7;">
            ${safeTitle ? `<strong style="color:#292A33;font-size:13px;display:block;margin-bottom:2px;">${safeTitle}</strong>` : ""}
            ${safeAddr ? `<span style="color:#6F7285;font-size:11px;">${safeAddr}</span>` : ""}
          </div>`
        );
      }

      if (isPicker) {
        createdMap.on("click", (ev) => {
          if (ev?.latlng) {
            updatePoint(ev.latlng.lat, ev.latlng.lng);
          }
        });
        marker.on("dragend", () => {
          const ll = marker.getLatLng();
          if (ll) updatePoint(ll.lat, ll.lng);
        });
      }

      mapRef.current = createdMap;
      markerRef.current = marker;
      setIsUsingNeshanTiles(liveNeshan);
      setMapReady(true);

      // Ensure crisp layout after modal/container animations settle
      window.setTimeout(() => {
        if (!cancelled && createdMap) {
          try {
            createdMap.invalidateSize();
          } catch {}
        }
      }, 220);

      // Trigger initial reverse geocode in picker mode
      if (isPicker) {
        triggerReverseGeocode(startLat, startLng);
      }
    }

    initMap();

    return () => {
      cancelled = true;
      if (reverseTimerRef.current) clearTimeout(reverseTimerRef.current);
      if (searchTimerRef.current) clearTimeout(searchTimerRef.current);
      if (createdMap) {
        try {
          createdMap.remove();
        } catch {}
      }
      mapRef.current = null;
      markerRef.current = null;
    };
  }, [
    config?.enabled,
    config?.hasWebKey,
    config?.webKey,
    config?.mapType,
    mapType,
    isPicker,
    effectiveZoom,
    markerTitle,
    markerAddress,
  ]);

  // Debounced Neshan Place Search handler
  const handleSearchInput = (e) => {
    const val = e.target.value;
    setSearchTerm(val);
    if (searchTimerRef.current) clearTimeout(searchTimerRef.current);

    if (val.trim().length < 2) {
      setSearchResults([]);
      setSearchOpen(false);
      return;
    }

    setSearchLoading(true);
    setSearchOpen(true);
    searchTimerRef.current = setTimeout(async () => {
      try {
        const res = await searchNeshanPlaces(val.trim(), coords);
        setSearchResults(Array.isArray(res?.items) ? res.items : []);
      } catch {
        setSearchResults([]);
      } finally {
        setSearchLoading(false);
      }
    }, 350);
  };

  const handleSelectSearchResult = (item) => {
    const lat = Number(item?.location?.lat);
    const lng = Number(item?.location?.lng);
    setSearchOpen(false);
    setSearchTerm(item?.title || "");
    if (Number.isFinite(lat) && Number.isFinite(lng)) {
      updatePoint(lat, lng, { pan: true, zoomTo: 16 });
    }
  };

  const handleLocateMe = () => {
    setGpsError("");
    if (typeof navigator === "undefined" || !navigator.geolocation) {
      setGpsError("مرورگر شما از موقعیت‌یابی پشتیبانی نمی‌کند.");
      return;
    }
    setGpsLoading(true);
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        setGpsLoading(false);
        updatePoint(pos.coords.latitude, pos.coords.longitude, {
          pan: true,
          zoomTo: 16,
        });
      },
      () => {
        setGpsLoading(false);
        setGpsError("دسترسی به موقعیت فعلی مجاز نشد.");
      },
      { enableHighAccuracy: true, timeout: 8000 }
    );
  };

  const handleZoomIn = () => {
    if (mapRef.current) mapRef.current.zoomIn();
  };

  const handleZoomOut = () => {
    if (mapRef.current) mapRef.current.zoomOut();
  };

  return (
    <div
      className={clsx(
        "relative isolate z-0 w-full h-full min-h-[260px] rounded-[16px] overflow-hidden bg-[#F1F1FB] border border-[#E6E7EF] yekanImp",
        className
      )}
      dir="rtl"
    >
      {/* Map Canvas */}
      <div
        ref={containerRef}
        className="w-full h-full min-h-[260px] z-[1]"
        aria-label="نقشه تعاملی نشان"
      />

      {/* Loading overlay while map initializes */}
      {!mapReady && (
        <div className="absolute inset-0 z-[5] bg-[#F1F1FB]/85 flex flex-col items-center justify-center gap-2 text-[#6F7285] text-[12px]">
          <span className="w-6 h-6 rounded-full border-2 border-[#F57313] border-t-transparent animate-spin" />
          <span>در حال بارگذاری نقشه نشان...</span>
        </div>
      )}

      {/* PICKER MODE: Neshan Place Search Box */}
      {isPicker && showSearch && (
        <div className="absolute top-[12px] right-[12px] left-[62px] z-[500]">
          {/* Keep icons locked vertically to the 42px input, independent of dropdown height */}
          <div className="relative h-[42px]">
            <input
              type="text"
              value={searchTerm}
              onChange={handleSearchInput}
              onFocus={() => {
                if (searchResults.length > 0) setSearchOpen(true);
              }}
              placeholder="جست‌وجوی خیابان، محله یا شهر در نشان..."
              className="w-full h-[42px] rounded-[12px] bg-white/96 backdrop-blur-[6px] border border-[#E6E7EF] focus:border-[#F57313] shadow-sm pr-[38px] pl-[34px] text-[12px] text-[#292A33] placeholder:text-[#9CA0B3] focus:outline-none transition-colors"
            />
            <span className="absolute right-[12px] top-1/2 -translate-y-1/2 text-[#6F7285] pointer-events-none">
              <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                <circle cx="11" cy="11" r="7.5" stroke="currentColor" strokeWidth="1.8" />
                <path d="M20 20L16.5 16.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
              </svg>
            </span>
            {searchTerm && (
              <button
                type="button"
                onClick={() => {
                  setSearchTerm("");
                  setSearchResults([]);
                  setSearchOpen(false);
                }}
                aria-label="پاک کردن جست‌وجو"
                className="absolute left-[10px] top-1/2 -translate-y-1/2 text-[#9CA0B3] hover:text-[#292A33] cursor-pointer"
              >
                <svg width="14" height="14" viewBox="0 0 16 16" fill="none" aria-hidden="true">
                  <path d="M4 4L12 12M12 4L4 12" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" />
                </svg>
              </button>
            )}
          </div>

          {/* Autocomplete Dropdown (positioned cleanly below the 42px input) */}
          {searchOpen && (
            <div className="mt-[6px] w-full max-h-[210px] overflow-y-auto rounded-[12px] bg-white border border-[#E6E7EF] shadow-lg divide-y divide-[#F1F1FB]">
              {searchLoading ? (
                <div className="px-3.5 py-3 text-[12px] text-[#6F7285] text-center">
                  در حال جست‌وجو در نقشه نشان...
                </div>
              ) : searchResults.length === 0 ? (
                <div className="px-3.5 py-3 text-[12px] text-[#6F7285] text-center">
                  مکانی با این عنوان یافت نشد.
                </div>
              ) : (
                searchResults.map((item, idx) => (
                  <button
                    key={`${item.title}-${idx}`}
                    type="button"
                    onClick={() => handleSelectSearchResult(item)}
                    className="w-full px-3.5 py-2.5 text-right hover:bg-[#FFF3EB]/70 transition-colors flex flex-col gap-[2px] cursor-pointer"
                  >
                    <span className="text-[12px] font-[500] text-[#292A33] truncate">
                      {item.title}
                    </span>
                    {(item.address || item.region) && (
                      <span className="text-[11px] text-[#6F7285] truncate">
                        {item.address || item.region}
                      </span>
                    )}
                  </button>
                ))
              )}
            </div>
          )}
        </div>
      )}

      {/* PICKER MODE: Left Floating Controls Stack (GPS + Clean Custom Zoom In/Out — Zero Overlap) */}
      {isPicker && (
        <div className="absolute top-[12px] left-[12px] z-[500] flex flex-col gap-[8px]">
          {showMyLocation && (
            <button
              type="button"
              onClick={handleLocateMe}
              disabled={gpsLoading}
              title="موقعیت فعلی من"
              aria-label="موقعیت فعلی من"
              className="w-[42px] h-[42px] rounded-[12px] bg-white/96 hover:bg-[#FFF3EB] border border-[#E6E7EF] hover:border-[#F57313]/50 shadow-sm flex items-center justify-center text-[#292A33] hover:text-[#F57313] transition-colors cursor-pointer disabled:opacity-60"
            >
              {gpsLoading ? (
                <span className="w-4 h-4 rounded-full border-2 border-[#F57313] border-t-transparent animate-spin" />
              ) : (
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                  <circle cx="12" cy="12" r="3.5" stroke="currentColor" strokeWidth="1.8" />
                  <path
                    d="M12 2.5V5.5M12 18.5V21.5M2.5 12H5.5M18.5 12H21.5"
                    stroke="currentColor"
                    strokeWidth="1.8"
                    strokeLinecap="round"
                  />
                  <circle cx="12" cy="12" r="7.5" stroke="currentColor" strokeWidth="1.4" strokeOpacity="0.45" />
                </svg>
              )}
            </button>
          )}
          <div className="flex flex-col rounded-[12px] overflow-hidden bg-white/96 border border-[#E6E7EF] shadow-sm divide-y divide-[#E6E7EF]">
            <button
              type="button"
              onClick={handleZoomIn}
              aria-label="بزرگنمایی نقشه"
              title="بزرگنمایی"
              className="w-[42px] h-[36px] flex items-center justify-center text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313] transition-colors cursor-pointer"
            >
              <svg width="15" height="15" viewBox="0 0 16 16" fill="none" aria-hidden="true">
                <path d="M8 3.5V12.5M3.5 8H12.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
              </svg>
            </button>
            <button
              type="button"
              onClick={handleZoomOut}
              aria-label="کوچک‌نمایی نقشه"
              title="کوچک‌نمایی"
              className="w-[42px] h-[36px] flex items-center justify-center text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313] transition-colors cursor-pointer"
            >
              <svg width="15" height="15" viewBox="0 0 16 16" fill="none" aria-hidden="true">
                <path d="M3.5 8H12.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
              </svg>
            </button>
          </div>
        </div>
      )}

      {/* VIEW MODE: Top-Right Custom Zoom Controls + Top-Left External Navigation Button (Zero Overlap) */}
      {!isPicker && (
        <div className="absolute top-[12px] right-[12px] z-[500] flex flex-col rounded-[12px] overflow-hidden bg-white/96 border border-[#E6E7EF] shadow-sm divide-y divide-[#E6E7EF]">
          <button
            type="button"
            onClick={handleZoomIn}
            aria-label="بزرگنمایی نقشه"
            title="بزرگنمایی"
            className="w-[36px] h-[34px] flex items-center justify-center text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313] transition-colors cursor-pointer"
          >
            <svg width="14" height="14" viewBox="0 0 16 16" fill="none" aria-hidden="true">
              <path d="M8 3.5V12.5M3.5 8H12.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
            </svg>
          </button>
          <button
            type="button"
            onClick={handleZoomOut}
            aria-label="کوچک‌نمایی نقشه"
            title="کوچک‌نمایی"
            className="w-[36px] h-[34px] flex items-center justify-center text-[#292A33] hover:bg-[#FFF3EB] hover:text-[#F57313] transition-colors cursor-pointer"
          >
            <svg width="14" height="14" viewBox="0 0 16 16" fill="none" aria-hidden="true">
              <path d="M3.5 8H12.5" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" />
            </svg>
          </button>
        </div>
      )}

      {!isPicker && showNeshanNavButton && (
        <a
          href={getNeshanNavigationUrl(coords.lat, coords.lng)}
          target="_blank"
          rel="noopener noreferrer"
          className="absolute top-[12px] left-[12px] z-[500] h-[38px] px-[14px] rounded-[10px] bg-[#F57313] hover:bg-[#e0650b] text-white text-[12px] font-[500] shadow-md inline-flex items-center gap-[6px] transition-colors"
        >
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" aria-hidden="true">
            <path
              d="M3.5 11.2L20.2 3.8L12.8 20.5L11.2 12.8L3.5 11.2Z"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinejoin="round"
            />
          </svg>
          <span>مسیریابی در نشان</span>
        </a>
      )}

      {/* PICKER MODE: Live Reverse-Geocoded Persian Address Bar */}
      {isPicker && showAddressBar && (
        <div className="absolute bottom-[10px] right-[10px] left-[10px] z-[500] pointer-events-none flex flex-col gap-[6px]">
          {gpsError && (
            <div className="pointer-events-auto bg-red-50/95 border border-red-200 text-red-600 rounded-[10px] px-3 py-1.5 text-[11px] w-fit">
              {gpsError}
            </div>
          )}
          <div className="pointer-events-auto bg-white/95 backdrop-blur-[6px] border border-[#E6E7EF] rounded-[12px] px-[12px] py-[9px] shadow-sm flex items-center justify-between gap-[10px]">
            <div className="flex items-center gap-[8px] min-w-0 flex-1">
              <span className="w-[28px] h-[28px] rounded-[8px] bg-[#FFF3EB] text-[#F57313] flex items-center justify-center shrink-0">
                <svg width="15" height="15" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                  <path
                    d="M12 21C12 21 18.5 15.6 18.5 10.2C18.5 6.61 15.59 3.7 12 3.7C8.41 3.7 5.5 6.61 5.5 10.2C5.5 15.6 12 21 12 21Z"
                    stroke="currentColor"
                    strokeWidth="1.8"
                    strokeLinejoin="round"
                  />
                  <circle cx="12" cy="10.2" r="2.2" fill="currentColor" />
                </svg>
              </span>
              <div className="min-w-0 flex-1 text-right">
                {reverseLoading ? (
                  <span className="text-[11px] text-[#6F7285]">در حال تشخیص نشانی از نشان...</span>
                ) : (
                  <p className="text-[11px] sm:text-[12px] font-[500] text-[#292A33] truncate">
                    {resolvedAddress?.formattedAddress ||
                      `مختصات انتخاب‌شده: ${toPersianNum(coords.lat.toFixed(4))}، ${toPersianNum(coords.lng.toFixed(4))}`}
                  </p>
                )}
              </div>
            </div>
            <NeshanBadge isLiveTiles={isUsingNeshanTiles} compact />
          </div>
        </div>
      )}

      {/* VIEW MODE: Subtle Neshan platform badge */}
      {!isPicker && (
        <div className="absolute bottom-[10px] right-[10px] z-[500]">
          <NeshanBadge isLiveTiles={isUsingNeshanTiles} />
        </div>
      )}
    </div>
  );
}

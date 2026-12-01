"use client";
import Image from "next/image";
import Link from "next/link";
import React, { useState } from "react";
import logo from "../public/images/daitech_logo.png";
import speaker from "../public/images/speker_product.png";
import login from "../public/images/icon/login.svg";
import cart from "../public/images/icon/cart.svg";
import projector from "../public/images/icon/solar_projector.svg";
import arrowDown from "../public/images/icon/arrow-down-simple.svg";
import widget2 from "../public/images/icon/widget-2-linear.svg";
import ticket from "../public/images/icon/ticket-sale.svg";
import dot from "../public/images/icon/Frame-dot.svg";
import headphones from "../public/images/icon/headphones.svg";
import { Button, OutlinedInput, TextField } from "@mui/material";
import ProductCategory from "../components/menuNavbar/productCategory";
import MoreMenu from "../components/menuNavbar/moreMenu";
import CartMenu from "../components/menuNavbar/cartMenu";
import ProfileMenu from "../components/menuNavbar/profileMenu";
import arrowOrange from "../public/images/icon/arrow-left-orange.svg";
import sideBar from "../public/images/icon/sideBar.svg";
import search from "../public/images/icon/search.svg";
import user from "../public/images/icon/user-icon.svg";
import daitech from "../public/images/daitech-naav.png";

const Navbar = () => {
  const [isHovered, setIsHovered] = useState(false);
  const [moreHover, setMoreHover] = useState(false);
  const [cartHover, setCartHover] = useState(false);
  const [profileHover, setProfileHover] = useState(false);
  const [focused, setFocused] = useState(false);
  const [sideBarMenu, setSideBarMenu] = useState(false);

  return (
    <>
      <div className="relative lg:block hidden">
        <nav className="max-w-screen-xl flex flex-wrap gap-[15px] items-center justify-between mx-[277px] mt-5 mb-[15px]">
          <div className="flex items-center justify-between w-full">
            <div className="flex gap-[30px] items-center relative">
              <Link href="/">
                <Image src={logo} alt="logo" width={200} height={44} />
              </Link>
              <div className="relative w-[626px]">
                {!focused && (
                  <OutlinedInput
                    placeholder="جستجو..."
                    onFocus={() => setFocused(true)}
                    onBlur={() => setFocused(false)}
                    sx={{
                      fontFamily: "Yekan Bakh",
                      borderRadius: "10px",
                      backgroundColor: focused ? "#FFFFFF" : "#F1F1FB",
                      color: "#6F7285",
                      width: "100%",
                      height: "44px",
                      "& .MuiOutlinedInput-notchedOutline": {
                        borderColor: "#F1F1FB",
                      },
                      "&:hover .MuiOutlinedInput-notchedOutline": {
                        borderColor: "#F1F1FB",
                      },
                      "&.Mui-focused .MuiOutlinedInput-notchedOutline": {
                        borderColor: "#F1F1FB",
                      },
                    }}
                  />
                )}

                {focused && (
                  <div onMouseLeave={() => setFocused(false)}>
                    <div className="flex flex-col gap-[10px] absolute top-[-20px] left-0 right-0 bg-white border border-[#E6E7EF] rounded-[16px] shadow-md px-6 py-4 z-50">
                      <TextField
                        variant="standard"
                        placeholder="جستجو..."
                        onFocus={() => setFocused(true)}
                        onBlur={() => setFocused(false)}
                        InputProps={{
                          disableUnderline: true,
                          sx: {
                            fontFamily: "Yekan Bakh",
                            fontSize: "13px",
                            backgroundColor: focused ? "#FFFFFF" : "#F1F1FB",
                            borderRadius: "10px",
                            color: "#6F7285",
                            height: "30px",
                            transition: "background-color 0.2s ease",
                            "&:hover": {},
                            "&.Mui-focused": {
                              backgroundColor: "#FFFFFF",
                            },
                          },
                        }}
                        sx={{
                          width: "100%",
                        }}
                      />
                      <div className="border-t border-[#E6E7EF] flex flex-col justify-end items-center w-full px-[10px]  relative"></div>
                      <div className="flex justify-between items-center">
                        <p className="text-[13px] text-[#6F7285] mb-3 font-[400] text-center flex justify-start items-start">
                          جستجوهای پرطرفدار
                        </p>
                        <div className="flex gap-[7px] justify-end items-center cursor-pointer">
                          <span className="text-[13px] text-[#F57313] font-[400]">
                            مشاهده نتایج
                          </span>
                          <Image src={arrowOrange} alt="arrowOrange" />
                        </div>
                      </div>

                      <div className="border-t border-[#E6E7EF] flex flex-col justify-end items-center w-full px-[10px]  relative"></div>

                      <div className="flex flex-wrap gap-2 cursor-pointer py-[10px]">
                        {[
                          "پروژکتور اداری",
                          "پروژکتور خانگی",
                          "پروژکتور سینمایی",
                        ].map((item, index) => (
                          <span
                            key={index}
                            className="px-3 py-1 bg-[#F1F1FB] rounded-full text-[13px] font-[400] text-[#6F7285]"
                          >
                            {item}
                          </span>
                        ))}
                      </div>
                      <div className="border-t border-[#E6E7EF] flex flex-col justify-end items-center w-full px-[10px] relative"></div>

                      <div className="flex flex-col gap-2 justify-start items-start cursor-pointer">
                        <span className="text-[13px] text-[#6F7285] mb-3 font-[400] text-right">
                          محصولات
                        </span>
                        <div className="flex gap-[11px] justify-start items-center">
                          <Image
                            src={speaker}
                            alt="speaker"
                            width={45}
                            height={45}
                          />
                          <span className="text-[13px] text-[#292A33] font-[400]">
                            لورم ایپسوم متن ساخت...
                          </span>
                        </div>
                        <div className="flex gap-[11px] justify-start items-center">
                          <Image
                            src={speaker}
                            alt="speaker"
                            width={45}
                            height={45}
                          />
                          <span className="text-[13px] text-[#292A33] font-[400]">
                            لورم ایپسوم متن ساخت...
                          </span>
                        </div>
                        <div className="flex gap-[11px] justify-start items-center">
                          <Image
                            src={speaker}
                            alt="speaker"
                            width={45}
                            height={45}
                          />
                          <span className="text-[13px] text-[#292A33] font-[400]">
                            لورم ایپسوم متن ساخت...
                          </span>
                        </div>
                      </div>
                    </div>
                  </div>
                )}
              </div>
            </div>
            <div className="flex gap-4 items-end justify-end w-full">
              <Link
                href="/cart"
                className="text-[#292A33] border-[1px] border-solid hover:bg-[#F1F1FB] border-[#E6E7EF] py-[10px] px-[12px] rounded-[10px] cursor-pointer"
                onMouseEnter={() => setCartHover(true)}
              >
                <Image src={cart} alt="cart" />
              </Link>
              <Link href="/profile">
                <Button
                  variant="outlined"
                  startIcon={<Image src={login} alt="login" className="ml-2" />}
                  sx={{
                    color: "#292A33",
                    fontFamily: "Yekan Bakh",
                    border: "1px solid #E6E7EF",
                    padding: "10px 12px",
                    borderRadius: "10px",
                  }}
                  onMouseEnter={() => setProfileHover(true)}
                >
                  ورود یا ثبت‌نام
                </Button>
              </Link>
            </div>
          </div>
          <div className="flex justify-between items-center w-full">
            <div className="flex justify-center items-start gap-[30px]">
              <Link
                href="/store"
                className="flex items-center gap-[7px] py-[10px] cursor-pointer"
                onMouseEnter={() => setIsHovered(true)}
              >
                <Image src={projector} alt="projector" width={24} height={24} />
                <span className="text-[13px] font-[400] text-[ #292A33] ">
                  دسته‌بندی محصولات
                </span>
                <Image src={arrowDown} alt="arrowDown" />
              </Link>
              <span className="mt-[15px] border-solid border-r-[2px] w-[12px] h-[12px] border-[#E6E7EF] "></span>
              <div className="flex items-center gap-[5px] py-[10px] cursor-pointer">
                <Image src={widget2} alt="widget2" width={24} height={24} />
                <span className="text-[13px] font-[400] text-[ #292A33] ">
                  برندها
                </span>
                <Image src={arrowDown} alt="arrowDown" />
              </div>
              <div className="flex items-center gap-[5px] py-[10px] cursor-pointer">
                <Image src={ticket} alt="ticket" width={24} height={24} />
                <span className="text-[13px] font-[400] text-[ #292A33] ">
                  تخفیف‌های شگفت‌انگیز
                </span>
              </div>
              <div className="flex items-center gap-[5px] py-[10px] cursor-pointer">
                <span className="text-[13px] font-[400] text-[ #292A33] ">
                  گارانتی محصولات
                </span>
              </div>
              <div className="flex items-center gap-[5px] py-[10px] cursor-pointer">
                <span className="text-[13px] font-[400] text-[ #292A33] ">
                  خرید سازمانی
                </span>
              </div>
              <div className="flex items-center gap-[5px] py-[10px] cursor-pointer">
                <span className="text-[13px] font-[400] text-[ #292A33] ">
                  برد هوشمند
                </span>
              </div>
              <div
                className="flex items-center gap-[7px] py-[10px] cursor-pointer"
                onMouseEnter={() => setMoreHover(true)}
              >
                <Image src={dot} alt="dot" />
                <span className="text-[13px] font-[400] text-[ #292A33] ">
                  سایر
                </span>
                <Image src={arrowDown} alt="arrowDown" />
              </div>
            </div>
            <div className="flex gap-[5px] justify-center items-center">
              <span className="text-[13px] font-[400] text-[#292A33] ">
                پشتیبانی و مشاوره خرید
              </span>
              <div className="bg-[#FFF3EB] text-nowrap flex items-center justify-center gap-[5px] py-[6px] px-[11px] rounded-[130px]">
                <span className="font-[600] text-[13px] text-center text-[#F57313]">
                  ۰۲۱-۹۱۳۱۴۰۱۴
                </span>
                <Image
                  src={headphones}
                  alt="headphones"
                  width={24}
                  height={24}
                />
              </div>
            </div>
          </div>
        </nav>
        <div className="absolute z-40 ">
          {isHovered && <ProductCategory setIsHovered={setIsHovered} />}
        </div>
        <div className="absolute z-40 left-[470px]">
          {moreHover && <MoreMenu setMoreHover={setMoreHover} />}
        </div>
        <div className="absolute z-40 left-[310px]">
          {cartHover && <CartMenu setCartHover={setCartHover} />}
        </div>
        <div className="absolute z-40 left-[310px]">
          {profileHover && <ProfileMenu setProfileHover={setProfileHover} />}
        </div>
      </div>
      <div className="lg:hidden flex p-4 w-full">
        <div className="flex justify-between items-center gap-4">
          <div className="flex gap-[10px]">
            <div
              className="border-[#E6E7EF] border-solid border-[1px] rounded-[10px] p-[10px]"
              onClick={() => setSideBarMenu()}
            >
              <Image src={sideBar} alt="sideBar" width={24} height={24} />
            </div>
            <div className="border-[#E6E7EF] border-solid border-[1px] rounded-[10px] p-[10px]">
              <Image src={search} alt="search" width={24} height={24} />
            </div>
          </div>
          <Image src={daitech} alt="daitech" width={140} height={35} />
          <div className="flex gap-[10px]">
            <div className="border-[#E6E7EF] border-solid border-[1px] rounded-[10px] p-[10px]">
              <Image src={cart} alt="cart" width={24} height={24} />
            </div>
            <div className="border-[#E6E7EF] border-solid border-[1px] rounded-[10px] py-[10px] px-[14px]">
              <Image src={user} alt="user" width={14} height={14} />
            </div>
          </div>
        </div>
      </div>
    </>
  );
};

export default Navbar;

'use client'

import {useState} from 'react';
import CustomModal from '../common/Modal.js';
import Image from "next/image"
import BuyerTypeSection from "./shipping/BuyerTypeSection";
import LeafletMap from "../common/LeafletMap";
import RadioCheckbox from "../common/RadioCheckBox";
import loc from "@/../public/images/icon/location.svg"
import AddressList from "./shipping/AddressList";
import AddAddressModal from "./AddAddressModal";
import LocationModal from "./shipping/LocationModal";
const CartShippingStep = () => {
    const [buyerType, setBuyerType] = useState('individual');
    const [shipMethod, setShipMethod] = useState('post');
    const [selfPickup, setSelfPickup] = useState(false);
    const [notes, setNotes] = useState('');
    const [selectedDate, setSelectedDate] = useState('شنبه ۱۵ اردیبهشت');
    const [lat, setLat] = useState()
    const [lng, setLng] = useState()
    const [markerPosition, setMarkerPosition] = useState({lat: 35.6892, lng: 51.3890}); // Tehran as example
    const [showAddressModal, setShowAddressModal] = useState(false);

    const handleMapClick = (coords) => {
        setLat(coords.lat)
        setLng(coords.lng)
        setMarkerPosition(coords);
    };
    const mockData = [
        {
            id: 1,
            receiver: "امیرحسین صفری",
            postalCode: "۶۷۱۷۶۹۷۲۵۷",
            address: "تهران، خیابان ولیعصر، کوچه مثال، پلاک ۱۲",
        },
        {
            id: 2,
            receiver: "مریم رحیمی",
            postalCode: "۱۲۳۴۵۶۷۸۹۰",
            address: "کرج، میدان آزادی، بلوار مثال، پلاک ۳۴",
        },
    ];
    const handleSelect = (d) => {
        console.log(d)
    }


    const [showAddNewAddressModal, setShowAddAddressModal] = useState(false);
    const [showLocationModal, setShowLocationModal] = useState(false);
    const [location, setLocation] = useState();

    return (
        <div className="space-y-4">
            <section className="p-4 bg-white rounded-xl border border-gray-200">
                <h3 className="text-gray-700 font-medium">اطلاعات خریدار</h3>
                <BuyerTypeSection/>
                {/*<FormControlLabel*/}
                {/*    control={*/}
                {/*        <Checkbox*/}
                {/*            checked={buyerType === 'company'}*/}
                {/*            onChange={() => setBuyerType('company')}*/}
                {/*        />*/}
                {/*    }*/}
                {/*    label="خریدار حقوقی"*/}
                {/*/>*/}
                {/*<FormControlLabel*/}
                {/*    control={*/}
                {/*        <Checkbox*/}
                {/*            checked={buyerType === 'individual'}*/}
                {/*            onChange={() => setBuyerType('individual')}*/}
                {/*        />*/}
                {/*    }*/}
                {/*    label="خریدار حقیقی"*/}
                {/*/>*/}
                {/*<div className="mt-2 space-y-2">*/}
                {/*    <TextField label="نام و نام‌خانوادگی" fullWidth size="small" />*/}
                {/*    <TextField label="شناسه ملی" fullWidth size="small" />*/}
                {/*    {buyerType === 'company' && (*/}
                {/*        <>*/}
                {/*            <TextField label="نام شرکت" fullWidth size="small" />*/}
                {/*            <TextField label="کد اقتصادی" fullWidth size="small" />*/}
                {/*        </>*/}
                {/*    )}*/}
                {/*</div>*/}
            </section>

            <section className="p-4 bg-white rounded-xl border border-gray-200 flex items-center gap-4">
                <div className="flex-0 w-24 h-24 bg-gray-100 rounded-md"/>
                <div className={"flex flex-row justify-between items-center w-full"}>
                    <div className={'flex flex-col justify-start items-start'}>
                        <div className="flex justify-between items-center gap-2">
                            <span className="font-medium">آدرس دریافت سفارش</span>
                            <div onClick={() => setShowAddressModal(true)} className="text-orange-500 text-sm bg-orange-100 rounded-full flex flex-row justify-between items-center gap-1 px-3 py-1 cursor-pointer">
                                <Image width={24} height={24} alt={'loc'} src={loc}/>
                                تغییر آدرس
                            </div>
                        </div>
                        <div className={'mt-2'}>
                            <p className={'text-gray-400 text-sm'}>
                                گیرنده
                            </p>
                            <p className="text-gray-600 text-sm ">
                                امیرحسین صفری
                            </p>
                        </div>
                        <div className={'mt-2'}>
                            <p className={'text-gray-400 text-sm'}>
                                آدرس پستی
                            </p>
                            <p className="text-gray-600 text-sm ">
                                تهران ...
                            </p>
                        </div>
                        <div className={'mt-2'}>
                            <p className={'text-gray-400 text-sm'}>
                                کدپستی
                            </p>
                            <p className="text-gray-600 text-sm ">
                                ۶۷۱۷۶۹۷۲۵۷
                            </p>
                        </div>
                    </div>
                    <div className={'rounded-lg w-[190px] h-full flex flex-col justify-center'}>
                        <LeafletMap viewOnly className={'rounded-lg min-w-[190px]! min-h-[190px]!'}
                                    position={markerPosition} onMapClick={handleMapClick}/>
                    </div>
                </div>
            </section>

            <section
                className="flex flex-col justify-start items-start p-4 bg-white rounded-xl border border-gray-200 gap-4">
                <h3 className="text-gray-700 font-medium mb-2">روش ارسال</h3>
                <div className={'flex flex-col justify-start items-start gap-3'}>
                    <RadioCheckbox
                        label="ارسال با پست پیشتاز"
                        description=" ۱۰۰,۰۰۰ تومان"
                        checked={shipMethod === 'post'}
                        onChange={() => setShipMethod('post')}
                    />
                    <RadioCheckbox
                        label="ارسال با تیپاکس"
                        description="پرداخت هنگام تحویل"
                        checked={shipMethod === 'courier'}
                        onChange={() => setShipMethod('courier')}
                    />
                    <RadioCheckbox
                        label="اکسپرس ویژه تهران"
                        description="۲۰۰,۰۰۰ تومان"
                        checked={shipMethod === 'express'}
                        onChange={() => setShipMethod('express')}
                    />
                </div>
            </section>

            <section className="p-4 bg-white rounded-xl border border-gray-200">
                <h3 className="text-gray-700 font-medium mb-2">
                    توضیحات نحوه ارسال
                </h3>
                <textarea
                    value={notes}
                    onChange={e => setNotes(e.target.value)}
                    placeholder="در مورد نحوه ارسال نکته‌ای دارید؟ اینجا بنویسید:"
                    className="w-full h-20 p-2 bg-gray-100 rounded-md text-sm focus:outline-none"
                />
            </section>

            <section className="p-4 bg-white rounded-xl border border-gray-200">
                <h3 className="text-gray-700 font-medium mb-2">زمان ارسال</h3>
                <div className="flex gap-2 overflow-x-auto">
                    {['دوشنبه 17 اردیبهشت', 'یکشنبه 16 اردیبهشت', 'شنبه 15 اردیبهشت'].map(date => (
                        <button
                            key={date}
                            className={`px-4 py-2 rounded-xl text-sm ${
                                date === selectedDate
                                    ? 'bg-orange-500 text-white'
                                    : 'bg-gray-100 text-gray-700'
                            }`}
                            onClick={() => setSelectedDate(date)}
                        >
                            {date} — ۹ صبح تا ۱۲ شب
                        </button>
                    ))}
                </div>
            </section>
            {/*<Modal open={showAddressModal} onClose={() => setShowAddressModal(false)}>*/}
            {/*    <AddressList onSelect={(selected) => {*/}
            {/*        console.log('Selected address:', selected);*/}
            {/*        setShowAddressModal(false);*/}
            {/*    }}/>*/}
            {/*</Modal>*/}

            <CustomModal open={showAddressModal} onClose={() => setShowAddressModal(false)} title="انتخاب آدرس">
                <AddressList addresses={mockData} onSelect={handleSelect} setShowAddAddressModal={() => {
                    setShowAddressModal(false)
                    setShowAddAddressModal(true)
                }}/>
            </CustomModal>

            <AddAddressModal location={location || null} open={showAddNewAddressModal} onClose={() => setShowAddAddressModal(false)} setShowLocationModal={() => {
                setShowAddAddressModal(false)
                setShowLocationModal(true)
            }} />
            <LocationModal open={showLocationModal} onClose={() => setShowLocationModal(false)} setLocation={(loc) => {
                setShowAddAddressModal(true)
                setShowLocationModal(false)
                setLocation(loc)
            }} />
        </div>
    );
};

export default CartShippingStep;

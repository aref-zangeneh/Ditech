'use client'
import CustomModal from "../../common/Modal";
import LeafletMap from "../../common/LeafletMap";
import {useState} from "react";

const LocationModal = ({open, onClose, setLocation}) => {
    const [loc, setLoc] = useState()

    return (
        <CustomModal open={open} onClose={onClose} className={'w-fit!'} title="افزودن آدرس">
            <div className="space-y-6 flex flex-col justify-center items-start">

                <LeafletMap className={'rounded-lg w-[500px]! h-[500px]!'}
                            position={loc} onMapClick={(e) => setLoc(Object(e))}/>
                <div className={'flex flex-row justify-between items center w-full gap-4'}>
                    <button
                        disabled={!loc}
                        onClick={() => {if (loc && typeof loc === "object")setLocation(loc)}}
                        className="flex-1 bg-orange-500 hover:bg-orange-600 text-white font-medium py-3 rounded-xl transition duration-200 disabled:opacity-50 cursor-pointer"
                    >
                        ثبت آدرس
                    </button>
                    <button
                        onClick={onClose}
                        className="flex-1 w-full border border-gray-300 bg-white hover:bg-gray-600 hover:text-white text-gray-800 font-medium py-3 rounded-xl transition duration-200 cursor-pointer yekanImp"
                    >
                        انصراف
                    </button>
                </div>
            </div>

        </CustomModal>
    )
}
export default LocationModal;

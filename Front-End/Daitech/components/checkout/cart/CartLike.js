'use client'
import FavoriteBorderIcon from "@mui/icons-material/FavoriteBorder";

const CartLike = () => {
    return (
        <div className="flex gap-2 text-sm items-center p-3 rounded-xl border border-gray-200 ">
            <span className="text-gray-400">اضافه به موردعلاقه</span>
            <FavoriteBorderIcon fontSize="small"/>
        </div>
    );
};

export default CartLike;

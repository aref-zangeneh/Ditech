'use client'

import DeleteIcon from "@mui/icons-material/Delete";

const CartItemQuantity = () => {
    return (
        <div className="flex items-center gap-2">
            <button className="cursor-pointer bg-gray-100 w-8 h-8 rounded-md flex items-center justify-center">
                <DeleteIcon fontSize="small" className="text-gray-500 cursor-pointer"/>
            </button>

            <button className="cursor-pointer bg-gray-100 w-8 h-8 rounded-md flex items-center justify-center">-</button>
            <div className={'w-8 h-8 faNumImp border border-gray-200 border-dotted rounded-md flex flex-row justify-center items-center'}>1</div>
            <button className="cursor-pointer bg-gray-100 w-8 h-8 rounded-md flex items-center justify-center">+</button>

        </div>
    );
};

export default CartItemQuantity;

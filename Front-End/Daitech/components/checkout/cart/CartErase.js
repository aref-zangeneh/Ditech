
import DeleteIcon from "@mui/icons-material/Delete";

const CartErase = () => {
    return (
        <div className={'flex flex-row px-2 py-1 gap-1 items-center rounded-full bg-orange-100'}>
            <span className="text-orange-700 text-xs">
                      پاک کردن از سبد خرید
                    </span>
            <DeleteIcon fontSize="small" className="text-orange-700 cursor-pointer"/>
        </div>
    )
}

export default CartErase

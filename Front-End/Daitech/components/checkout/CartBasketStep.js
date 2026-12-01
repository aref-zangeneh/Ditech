'use client';
import CartItem from './cart/CartItem';
import CartErase from './cart/CartErase';

const CartBasketStep = ({ cart, onUpdateQuantity, onRemove }) => (
    <div className="space-y-4">
        <div className="flex justify-between items-center">
            <div className="flex items-center gap-2">
                <div className="bg-orange-500 rounded-sm w-2.5 h-2.5" />
                <h2 className="font-bold text-lg text-gray-700">سبد خرید</h2>
            </div>
            <CartErase />
        </div>

        {cart.map(item => (
            <CartItem
                key={item.id}
                {...item}
                onUpdateQuantity={q => onUpdateQuantity(item.id, q)}
                onRemove={() => onRemove(item.id)}
            />
        ))}
    </div>
);

export default CartBasketStep;

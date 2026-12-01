const sampleProducts = [
    {
        id: 1,
        title: "پروژکتور خانگی اپتما HD28E",
        image: "/images/products/hd28e.jpg",
        price: 15490000,
        badge: "پرفروش",
        isOutOfStock: false,
        hasWarranty: true,
        category: "پروژکتور خانگی",
        brand: "اپتما",
    },
    {
        id: 2,
        title: "پروژکتور جیبی شیائومی Mi Smart Projector",
        image: "/images/products/mi-smart.jpg",
        price: 12900000,
        badge: "پیشنهاد دایتک",
        isOutOfStock: false,
        hasWarranty: true,
        category: "پروژکتور خانگی",
        brand: "شیائومی",
    },
    {
        id: 3,
        title: "پروژکتور سالنی BenQ TH685",
        image: "/images/products/th685.jpg",
        price: 19500000,
        badge: "",
        isOutOfStock: true,
        hasWarranty: false,
        category: "پروژکتور سالنی",
        brand: "بنکیو",
    },
    {
        id: 4,
        title: "پروژکتور اداری اپتما W400LVe",
        image: "/images/products/w400.jpg",
        price: 13900000,
        badge: "",
        isOutOfStock: false,
        hasWarranty: true,
        category: "پروژکتور اداری",
        brand: "اپتما",
    },
    {
        id: 5,
        title: "ویدئو پروژکتور Epson EB-E10",
        image: "/images/products/epson-e10.jpg",
        price: 17800000,
        badge: "پرفروش",
        isOutOfStock: false,
        hasWarranty: false,
        category: "پروژکتور اداری",
        brand: "اپسون",
    },
];


export default function handler(req, res) {
    const { page = 1, sort, brand, category, inStock, hasWarranty, min_price, max_price } = req.query;

    let results = sampleProducts;

    // Example filter logic
    if (brand) results = results.filter(p => brand.split(",").includes(p.brand));
    if (category) results = results.filter(p => category.split(",").includes(p.category));
    if (inStock === "true") results = results.filter(p => !p.isOutOfStock);
    if (hasWarranty === "true") results = results.filter(p => p.hasWarranty);
    if (min_price) results = results.filter(p => p.price >= Number(min_price));
    if (max_price) results = results.filter(p => p.price <= Number(max_price));

    const perPage = 10;
    const paged = results.slice((page - 1) * perPage, page * perPage);

    res.status(200).json({
        products: paged,
        pagination: {
            totalItems: results.length,
            totalPages: Math.ceil(results.length / perPage),
            page: Number(page),
        },
    });
}

("./global.css");

const ResultHeader = ({ total }) => (
    <div className="text-sm text-gray-600 font-thin text yekanImp text-[13px] text-nowrap">
        در حال نمایش {total.toLocaleString()} محصول
    </div>
);

export default ResultHeader;

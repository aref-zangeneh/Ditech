const ResultHeader = ({ total = 0 }) => (
    <div className="text-[#6F7285] font-[400] yekanImp text-[13px] text-nowrap">
        در حال نمایش{" "}
        <span className="faNum font-[600] text-[#292A33]">
            {Number(total || 0).toLocaleString("fa-IR")}
        </span>{" "}
        محصول
    </div>
);

export default ResultHeader;

'use client'

import {Pagination, PaginationItem} from "@mui/material";

const PaginationPills = ({ page, count, onChange }) => (
    <div className="flex justify-center pt-6">
        <Pagination
            count={count}
            page={page}
            onChange={(e, val) => onChange(val)}
            variant="outlined"
            shape="rounded"
            color="warning"
            renderItem={(item) => (
                <PaginationItem
                    {...item}
                    components={{ previous: () => <span className={'px-4'}>قبلی</span>, next: () => <span className={'px-4'}>بعدی</span> }}
                />
            )}

            sx={{
                "& .MuiPaginationItem-root": {
                    fontWeight: 600,
                    borderRadius: "12px",
                    color: "#1F293760", // text-gray-800
                    fontFamily: 'faNum'
                },
                "& .Mui-selected": {
                    backgroundColor: "#f97316", // Tailwind orange-500
                    color: "white",
                    "&:hover": {
                        backgroundColor: "#fb923c", // orange-400
                    },
                },
            }}
        />
    </div>
);

export default PaginationPills;

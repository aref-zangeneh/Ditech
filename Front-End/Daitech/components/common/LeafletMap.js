'use client'
import dynamic from 'next/dynamic';

const LeafletMap = dynamic(() => import('./LeafletMapClient'), {
    ssr: false,
    loading: () => (
        <div className="min-h-[140px] w-full rounded-lg bg-gray-100 animate-pulse flex items-center justify-center text-xs text-gray-400">
            در حال بارگذاری نقشه...
        </div>
    ),
});

export default LeafletMap;

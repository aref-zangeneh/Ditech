'use client'
export default function RootLayout({ children }) {
    return(
        <div className={'w-full flex flex-col justify-start items-center'}>
            <div className={'max-w-screen-xl'}>
                {children}
            </div>
        </div>
    )
}

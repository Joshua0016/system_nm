import { Button } from "@/components/ui/button"
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuGroup,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
    DropdownMenuSub,
    DropdownMenuSubTrigger,
    DropdownMenuPortal,
    DropdownMenuSubContent,
} from "@/components/ui/dropdown-menu"
import { useState } from "react"
import { NavLink } from "react-router"

export default function NavigationLinks() {
    const [IsActive, setIsActive] = useState('')
    return (
        <>
            <div className="m-1 w-screen flex gap-1.5">
                <DropdownMenu>
                    {/*Cuenta Corriente */}
                    <DropdownMenuTrigger render={<Button variant={IsActive === 'btn-1' ? 'blue' : 'outline'} className={'cursor-pointer'} />}>
                        Cuenta CxC Corriente
                    </DropdownMenuTrigger>
                    <DropdownMenuContent>
                        <DropdownMenuGroup>
                            <DropdownMenuLabel>Mantenimientos</DropdownMenuLabel>
                            <DropdownMenuItem ><NavLink to={'customerMaster'} onClick={() => setIsActive('btn-1')}>Maestros de cliente</NavLink></DropdownMenuItem>
                            <DropdownMenuItem >Billing</DropdownMenuItem>
                        </DropdownMenuGroup>
                        <DropdownMenuSeparator />
                        <DropdownMenuGroup>
                            <DropdownMenuItem>Team</DropdownMenuItem>
                            <DropdownMenuItem>Subscription</DropdownMenuItem>
                        </DropdownMenuGroup>
                    </DropdownMenuContent>
                </DropdownMenu>
                <DropdownMenu>
                    {/*Caja y recaudaciones */}
                    <DropdownMenuTrigger render={<Button variant={IsActive === 'btn-2' ? 'blue' : 'outline'} className={'cursor-pointer'} onClick={() => setIsActive('btn-2')} />}>
                        Caja y recaudaciones
                    </DropdownMenuTrigger>
                    <DropdownMenuContent>
                        <DropdownMenuGroup>
                            <DropdownMenuLabel>my account</DropdownMenuLabel>
                            <DropdownMenuItem>Profile</DropdownMenuItem>
                            <DropdownMenuItem>Billing</DropdownMenuItem>
                        </DropdownMenuGroup>
                        <DropdownMenuSeparator />
                        <DropdownMenuGroup>
                            <DropdownMenuItem>Team</DropdownMenuItem>
                            <DropdownMenuItem>Subscription</DropdownMenuItem>
                        </DropdownMenuGroup>
                    </DropdownMenuContent>
                </DropdownMenu>
                <DropdownMenu>
                    {/*Inventario */}
                    <DropdownMenuTrigger render={<Button variant={IsActive === 'btn-3' ? 'blue' : 'outline'} className={'cursor-pointer'} />}>
                        Inventario
                    </DropdownMenuTrigger>
                    <DropdownMenuContent>
                        <DropdownMenuGroup>
                            <DropdownMenuLabel>Mantenimientos</DropdownMenuLabel>
                            <DropdownMenuItem className={'cursor-pointer'}><NavLink to={'createProduct'} onClick={() => setIsActive('btn-3')}>Productos</NavLink></DropdownMenuItem>
                            <DropdownMenuItem className={'cursor-pointer'}><NavLink to={'createPurchases'} onClick={() => setIsActive('btn-3')}>Compras</NavLink></DropdownMenuItem>
                            <DropdownMenuItem className={'cursor-pointer'}><NavLink to={'createSuppliers'} onClick={() => setIsActive('btn-3')}>Proveedores</NavLink></DropdownMenuItem>

                            <DropdownMenuSeparator />

                            <DropdownMenuGroup>
                                <DropdownMenuItem>Facturación</DropdownMenuItem>
                            </DropdownMenuGroup>


                        </DropdownMenuGroup>
                    </DropdownMenuContent>
                </DropdownMenu>
                <DropdownMenu>
                    {/*Sistema de seguridad */}
                    <DropdownMenuTrigger render={<Button variant={IsActive === 'btn-4' ? 'blue' : "outline"} />}>
                        Sistema de seguridad
                    </DropdownMenuTrigger>
                    <DropdownMenuContent>
                        <DropdownMenuGroup>
                            <DropdownMenuLabel>Seguridad</DropdownMenuLabel>
                            <DropdownMenuItem><NavLink to={'userManagement'} className={'cursor-pointer'} onClick={() => setIsActive('btn-4')}>Gestión de usuarios</NavLink></DropdownMenuItem>

                        </DropdownMenuGroup>

                    </DropdownMenuContent>
                </DropdownMenu>
            </div>


        </>
    )
}
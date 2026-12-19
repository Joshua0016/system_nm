"use client"
import * as z from "zod"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"

import { motion } from "motion/react";
import { useState, useRef, useEffect } from "react";

import {
    Card,
    CardContent,
    CardFooter,
    CardHeader,
} from "./ui/card";
import {
    Field,
    FieldError,
} from "./ui/field";
import { Button } from "./ui/button";
import { Input } from './ui/input';

import DataTable, { TableColumn, TableStyles } from "react-data-table-component";
import type { Product } from "@renderer/modules/inventory/CreateProduct";
import type { Supplier } from "@renderer/modules/inventory/CreateSuppliers";

const formSchema = z.object({
    search: z.
        string()
        .trim()
})


export default function Search({ setSearch, setElement, target }) {
    const [data, setData] = useState([]);//maneja el arreglo producot/suplidor
    const searchInputRef = useRef<HTMLInputElement>(null);
    const [currentTarget, setTarget] = useState('');//referencia 'product, supplier'
    const [currentColumns, setColumns] = useState<TableColumn<Product>[] | TableColumn<Supplier>[]>([]);
    const form = useForm({
        resolver: zodResolver(formSchema),
        defaultValues: {
            search: ''
        }
    })
    useEffect(() => {
        searchInputRef.current?.focus();
        setTarget(target);
        setColumns(handlerColumns(currentTarget));
    }, [])



    const customStyles: TableStyles = {
        headRow: {
            style: {
                backgroundColor: '#f0f4ff',
                fontWeight: 700,
                fontSize: '14px'

            },
        },
        rows: {
            style: {
                fontSize: '15px',

            },
            selectedHighlightStyle: {
                backgroundColor: '#e0eaff',
            },
        },
        cells: {
            style: {
                paddingLeft: '16px',
                paddingRight: '16px',
            },
        },
    };

    const handlerClick = (data) => {
        setElement(data)
        setSearch(false)
    }
    async function onSubmit(data: z.infer<typeof formSchema>) {
        if (target === 'producto') {
            try {
                const product = await window.api.product.get(data.search);
                if (!product) {
                    throw new Error('Error al recibir los datos del servidor');
                }
                setData(product);
            } catch (error) {
                console.log('Error catch:frontend------> ' + error);
            }
        }
        else if (target === 'supplier') {
            try {
                const supplier = await window.api.supplier.get(data.search);
                if (!supplier) {
                    throw new Error('Error al recibir una respuesta del servidor');
                }
                setData(supplier);
            } catch (error) {
                console.log('Error catch:frontend-----> ' + error);
            }
        }

    }
    return (<>
        <motion.div
            initial={{ opacity: 0, scale: 0.95 }}
            animate={{ opacity: 1, scale: 1 }}
            exit={{ opacity: 0, scale: 0.95 }}
            transition={{ duration: 0.1 }}
            className="absolute inset-0 backdrop-blur-[4px] bg-black/20">

            <div className="sm:min-h-screen flex justify-center items-center p-4">
                <div className="sm:min-w-[70%] ">

                    <Card className="">
                        <CardHeader>

                            <form id="form-rhf-demo" onSubmit={form.handleSubmit(onSubmit)}>
                                <Controller
                                    name="search"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field data-invalid={fieldState.invalid}>
                                            <Input className="sm:max-w-40 m-2"
                                                {...field}
                                                id="form-rhf-demo-search"
                                                aria-invalid={fieldState.invalid}
                                                placeholder="Buscar"
                                                autoComplete="off"
                                                ref={searchInputRef}
                                            />
                                            {fieldState.invalid && (
                                                <FieldError errors={[fieldState.error]} />
                                            )}
                                        </Field>
                                    )}
                                />
                            </form>
                        </CardHeader>

                        <CardContent className="sm:max-h-112.5 overflow-y-auto">

                            <DataTable
                                columns={currentColumns}
                                data={data}
                                customStyles={customStyles}
                                highlightOnHover
                                onRowClicked={handlerClick}
                                pointerOnHover
                            ></DataTable>

                        </CardContent>

                        <CardFooter>
                            <Field orientation="horizontal">
                                <Button type="button" variant={'outline'} onClick={() => setSearch(false)}>Cancelar</Button>

                            </Field>
                        </CardFooter>
                    </Card>

                </div>


            </div>

        </motion.div>
    </>)
}

function handlerColumns(currentTarget: string): TableColumn<Product>[] | TableColumn<Supplier>[] {
    const columnsSupplier: TableColumn<Supplier>[] = [
        { name: 'Codigo', selector: (row) => row.code, sortable: true },
        { name: 'Nombre', selector: (row) => row.name, sortable: true },
        { name: 'Contacto', selector: (row) => row.phoneNumber },
    ]
    const columnsProduct: TableColumn<Product>[] = [
        { name: 'Codigo', selector: (row) => row.code, sortable: true },
        { name: 'Referencia', selector: (row) => row.reference, sortable: true },
        { name: 'Descripción', selector: (row) => row.description, width: '400px', sortable: true },
        { name: 'Cantidad', selector: (row) => row.stock },
        { name: 'Precio', selector: (row) => row.price },
    ];
    if (currentTarget === 'producto') {
        return columnsProduct;
    }
    return columnsSupplier;
}
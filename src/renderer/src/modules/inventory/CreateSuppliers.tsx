"use client"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"
import * as z from "zod"
import { Button } from "@/components/ui/button"

import {
    Card,
    CardContent,
    CardDescription,
    CardFooter,
    CardHeader,
    CardTitle,
} from "@/components/ui/card"
import {
    Field,
    FieldContent,
    FieldError,
    FieldGroup,
    FieldLabel,
    FieldSeparator,

} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { toast, Toaster } from "sonner"
import { FileQuestionMark } from "lucide-react"
import { useEffect, useState } from "react"
import Search from "@renderer/components/ProductSupplierSearch"
import { AnimatePresence } from "motion/react"

const formSchema = z.object({
    name: z
        .string()
        .trim()
        .min(1, "Este campo debe contener al menos un carácter.")
        .max(100, "Este campo solo puede contener 100 caracteres."),
    address: z
        .string()
        .trim()
        .min(3, "Este campo debe contener al menos 3 caracteres.")
        .max(100, "Este campo solo puede contener 100 caracteres."),
    phoneNumber: z
        .string()
        .regex(/^(809|829|849)\d{7}$/, { message: 'Debe ser un número válido: (809-829-849)0000000' }),
    email: z

        .email('Debes insertar un correo electrónico válido')
        .optional()
        .or(z.literal("")),
    taxId: z
        .string()
        .regex(
            /^\d{1,11}$/, { message: 'Debe contener al menos 11 digitos' }
        )
        .or(z.literal(''))
        .optional()
})

const codeSchema = z.object({
    code: z
        .string()
        .trim()
        .min(10, 'Este campo debe contener 10 caracteres')
        .max(10, 'ESTE Campo debe contener 10 caracteres'),
});

export interface Supplier {
    id: number,
    name: string,
    address: string,
    taxId: string,
    code: string,
    phoneNumber: string,
    email: string,

}
export default function CreateSuppliers() {
    const [search, setSearch] = useState(false);
    const [supplier, setSupplier] = useState<Supplier>();
    const form = useForm({
        resolver: zodResolver(formSchema),
        defaultValues: {
            name: "",
            address: "",
            phoneNumber: "",
            email: "",
            taxId: '',
        }
    });
    const formCodeInput = useForm({
        resolver: zodResolver(codeSchema),
        defaultValues: {
            code: ''
        }
    });

    useEffect(() => {

        if (supplier?.id) {
            form.reset({
                name: supplier.name,
                address: supplier.address,
                phoneNumber: supplier.phoneNumber,
                email: supplier.email ?? '',
                taxId: supplier.taxId ?? ''
            });
            formCodeInput.reset({
                code: supplier.code
            })
        }
        else {
            form.reset({
                name: "",
                address: "",
                phoneNumber: "",
                email: "",
                taxId: '',
            });
            formCodeInput.reset({
                code: ''
            })
        }
    }, [supplier, form])

    async function onSubmitCode(data: z.infer<typeof codeSchema>) {
        try {
            const result = await window.api.supplier.getCode(data.code.toUpperCase());
            if (!result) {
                throw new Error('Error al recibir una respuesta del servidor');
            }
            else if (result === 409) {
                toast.error(`Ya existe un proveedor con el RNC/cédula ${data.code}`);
                setSupplier(undefined);
                formCodeInput.reset();
                return;
            }
            setSupplier(result);
        } catch (error) {
            console.log('Error catch:frontend -----> ' + error);
        }
    }

    function onSubmit(data: z.infer<typeof formSchema>) {
        if (supplier?.id) {
            //logica de actualizacion
            toast.promise(
                async () => {
                    const result = await window.api.supplier.update(supplier.id, data);
                    if (!result) {
                        throw new Error('Error al recibri una respuesta del servidor');
                    }
                    return result;
                },
                {
                    position: 'top-center',
                    loading: 'Cargando...',
                    success: (result) => { setSupplier(undefined); form.reset(); formCodeInput.reset(); return `${result.name} ha sido actualizado` },
                    error: (err) => { console.log('Error al realizar la actualizacion ---> ' + err); return `No se ha podido realizar la operación ${err}` }
                }
            )
        } else {
            toast.promise(
                async () => {
                    try {
                        const result = await window.api.supplier.create(data);
                        if (!result) {
                            throw new Error('Error al recibir una respuesta del servidor');
                        }
                        return result;
                    } catch (error) {
                        console.log('Error trycatch frontend-------> ' + error);
                    }

                },
                {
                    position: 'top-center',
                    loading: 'Cargando...',
                    success: (result) => { setSupplier(undefined); form.reset(); formCodeInput.reset(); return `${result.name} ha sido creado correctamente` },
                    error: (err) => { console.log('Error al realizar la operación---> ' + err); return 'No se ha podido realizar la operación' }
                }
            )
        }

    }
    return (
        <>

            <div className="flex min-h-screen justify-center items-center p-4">
                <Card className="w-full sm:max-w-lg">
                    <CardHeader>
                        <CardTitle>Registrar Proveedor</CardTitle>
                        <CardDescription>
                            Inserta los valores adecuados para el proveedor
                        </CardDescription>
                    </CardHeader>

                    <CardContent>
                        <form id="form-rhf-code" onSubmit={formCodeInput.handleSubmit(onSubmitCode)}>
                            <Controller
                                name="code"
                                control={formCodeInput.control}
                                render={({ field, fieldState }) => (
                                    <FieldContent data-invalid={fieldState.invalid}>

                                        <div className="flex flex-row gap-2 mb-4">
                                            <FieldLabel htmlFor="form-rhf-demo-code">
                                                Codigo
                                            </FieldLabel>

                                            <Input
                                                {...field}
                                                id="form-rhf-demo-code"
                                                aria-invalid={fieldState.invalid}
                                                placeholder="SUP-000000"
                                                autoComplete="off"
                                                className="sm:max-w-25"

                                            />
                                            <Button className='sm:max-w-8 cursor-pointer' onClick={() => setSearch(true)}>
                                                <FileQuestionMark />
                                            </Button>
                                        </div>

                                        {fieldState.invalid && (
                                            <FieldError errors={[fieldState.error]} />
                                        )}
                                    </FieldContent>

                                )}
                            />
                        </form>

                        <FieldSeparator className="mb-2"></FieldSeparator>

                        <form id="form-rhf-demo" onSubmit={form.handleSubmit(onSubmit)}>
                            <FieldGroup>
                                <Controller
                                    name="name"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field data-invalid={fieldState.invalid}>
                                            <FieldLabel htmlFor="form-rhf-demo-name">
                                                Nombre
                                            </FieldLabel>
                                            <Input
                                                {...field}
                                                id="form-rhf-demo-name"
                                                aria-invalid={fieldState.invalid}
                                                placeholder="Nombre proveedor"
                                                autoComplete="off"
                                            />
                                            {fieldState.invalid && (
                                                <FieldError errors={[fieldState.error]} />
                                            )}
                                        </Field>
                                    )}
                                />
                                <Controller
                                    name="address"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field data-invalid={fieldState.invalid}>
                                            <FieldLabel htmlFor="form-rhf-demo-address">
                                                Dirección
                                            </FieldLabel>
                                            <Input
                                                {...field}
                                                id="form-rhf-demo-address"
                                                aria-invalid={fieldState.invalid}
                                                placeholder="Dirección local"
                                                autoComplete="off"
                                            />
                                            {fieldState.invalid && (
                                                <FieldError errors={[fieldState.error]} />
                                            )}
                                        </Field>
                                    )}
                                />
                                <Controller
                                    name="phoneNumber"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field data-invalid={fieldState.invalid}>
                                            <FieldLabel htmlFor="form-rhf-demo-phoneNumber">
                                                Número de teléfono
                                            </FieldLabel>
                                            <Input
                                                {...field}
                                                id="form-rhf-demo-phoneNumber"
                                                aria-invalid={fieldState.invalid}
                                                placeholder="Número de teléfono"
                                                autoComplete="off"
                                            />
                                            {fieldState.invalid && (
                                                <FieldError errors={[fieldState.error]} />
                                            )}
                                        </Field>
                                    )}
                                />
                                <Controller
                                    name="taxId"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field data-invalid={fieldState.invalid}>
                                            <FieldLabel htmlFor="form-rhf-demo-taxId">
                                                RNC o Cédula
                                            </FieldLabel>
                                            <Input
                                                {...field}
                                                id="form-rhf-demo-taxId"
                                                aria-invalid={fieldState.invalid}
                                                placeholder="RNC o Cédula"
                                                autoComplete="off"
                                            />
                                            {fieldState.invalid && (
                                                <FieldError errors={[fieldState.error]} />
                                            )}
                                        </Field>
                                    )}
                                />
                                <Controller
                                    name="email"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field data-invalid={fieldState.invalid}>
                                            <FieldLabel htmlFor="form-rhf-demo-email">
                                                email
                                            </FieldLabel>
                                            <Input
                                                {...field}
                                                id="form-rhf-demo-email"
                                                type="email"
                                                aria-invalid={fieldState.invalid}
                                                placeholder="Correo electrónico"
                                                autoComplete="off"
                                            />
                                            {fieldState.invalid && (
                                                <FieldError errors={[fieldState.error]} />
                                            )}
                                        </Field>
                                    )}
                                />
                            </FieldGroup>
                        </form>

                    </CardContent>
                    <CardFooter>
                        <Field orientation="horizontal">
                            <Button type="button" variant="outline" onClick={() => {
                                setSupplier(undefined);
                                form.reset();
                                formCodeInput.reset()
                            }}>
                                Reiniciar
                            </Button>
                            <Button type="submit" form="form-rhf-demo">
                                Guardar
                            </Button>
                        </Field>
                    </CardFooter>
                </Card>
                <AnimatePresence>
                    {search && <Search setSearch={setSearch} setElement={setSupplier} target='supplier'></Search>}
                </AnimatePresence>
                <Toaster></Toaster>
            </div >
        </>
    )
}
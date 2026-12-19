"use client"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"
import { useState, useEffect, useRef } from "react"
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
    FieldDescription,


} from "@/components/ui/field"
import {
    Select,
    SelectContent,
    SelectItem,
    SelectSeparator,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"
import { Input } from "@/components/ui/input"
import { toast, Toaster } from "sonner"
import { FileQuestionMark } from "lucide-react"
import { AnimatePresence } from "motion/react"
import Search from "@renderer/components/CustomerInvoiceSearch"

const taxpayerType = [
    { label: "Fisica", value: "Fisica" },
    { label: "Juridica", value: "Juridica" },
    { label: "Gubernamental", value: "Gubernamental" },
    { label: "Especial", value: "Especial" },

]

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
        .regex(/^(809|829|849)\d{7}$/, { message: 'Debe ser un número válido: (809-829-849)0000000' })
        .or(z.literal("")),

    taxId: z
        .string()
        .regex(
            /^\d{9,11}$/, { message: 'Debe tener 9 o 11 digitos' }
        )
        .or(z.literal(''))
        .optional(),

    email: z
        .email('Debes insertar un correo electrónico válido')
        .optional()
        .or(z.literal("")),

    taxpayerType: z
        .string()
        .min(1, 'Por favor selecciona un tipo de NCF')
        .refine((val) => val !== 'auto', {
            message: 'Auto-detección no es permitido. Por favor seleccionar una opción válida'
        }),

    city: z
        .string()
        .trim(),

    creditLimit: z
        .string()
        .transform((val) => (val === '' ? 0 : Number(val)))
        .pipe(
            z.number({ message: 'Solo puede ingresar números' })
                .nonnegative({ message: 'El valor debe ser igual o mayor a 0' }),

        )
});

//code
const codeSchema = z.object({
    code: z
        .string()
        .trim()
        .min(10, 'Este campo debe contener 10 caracteres')
        .max(10, 'ESTE Campo debe contener 10 caracteres'),
});

export interface Customer {
    id: number,
    name: string,
    address: string,
    phoneNumber: string,
    taxId: string,
    email: string,
    taxpayerType: string,
    city: string,
    creditLimit: string,
    code: string
}

export default function CustomerMaster() {
    const [customer, setCustomer] = useState<Customer>();
    const [search, setSearchCustomerInvoice] = useState(false);
    const inputName = useRef<HTMLInputElement>(null);

    const form = useForm({
        resolver: zodResolver(formSchema),
        defaultValues: {
            name: '',
            address: '',
            phoneNumber: '',
            taxId: '',
            email: '',
            taxpayerType: '',
            city: '',
            creditLimit: '',
        }
    });
    const formCodeInput = useForm({
        resolver: zodResolver(codeSchema),
        defaultValues: {
            code: ''
        }
    });

    useEffect(() => {
        inputName.current?.focus();
        if (customer) {
            form.reset({
                name: customer.name,
                address: customer.address,
                phoneNumber: customer.phoneNumber ?? '',
                taxId: customer.taxId ?? '',
                city: customer.city ?? '',
                creditLimit: String(customer.creditLimit),
                taxpayerType: customer.taxpayerType,
                email: customer.email ?? ''

            });
            formCodeInput.reset({
                code: customer.code
            })
        }
        else {
            form.reset({
                name: '',
                address: '',
                phoneNumber: '',
                taxId: '',
                email: '',
                taxpayerType: '',
                city: '',
                creditLimit: '',
            });
            formCodeInput.reset({
                code: ''
            })
        }
    }, [customer, form]);

    async function onSubmitCode(data: z.infer<typeof codeSchema>) {
        try {
            const result = await window.api.customer.getCode(data.code.toUpperCase());
            if (!result) {
                setCustomer(undefined);
                toast.error('No se ha podido encontrar al cliente')
                throw new Error('Error al recibir los datos del servidor');
            } else {
                setCustomer(result);
            }

        } catch (error) {
            console.log('Error catch:frontend-----> ' + error);
        }
    };

    function onSubmit(data: z.infer<typeof formSchema>) {
        if (customer?.id) {//actualiacion
            toast.promise(
                async () => {
                    try {
                        const result = await window.api.customer.update(customer.id, data);
                        if (!result) {
                            toast.error('Error al realizar la operación');
                            setCustomer(undefined);
                            throw new Error('Error al recibir una respuesta del servidor');
                        }
                        return result;
                    } catch (error) {
                        console.log('Error catch:fronted -------> ' + error);
                    }
                },
                {
                    position: 'top-center',
                    loading: 'Cargando...',
                    success: (result) => { setCustomer(undefined); form.reset(); formCodeInput.reset(); return `${result.name} ha sido actualizado` },
                    error: (err) => { console.log('Error frontend:actualizar-------> ' + err); return 'Error al actualizar al cliente...' }
                }

            )
        }
        else {//creacion
            toast.promise(
                async () => {
                    try {
                        const result = await window.api.customer.create(data);
                        if (!result) {
                            throw new Error('Error al recibir una respuesta del servidor');
                        }
                        return result;
                    } catch (error) {
                        console.log('Error al realizar la operacion-----> ' + error);
                    }
                },
                {
                    position: 'top-center',
                    loading: 'Cargado...',
                    success: (result) => { setCustomer(undefined); formCodeInput.reset(); form.reset(); return `${result.name} ha sido creado con exito` },
                    error: (err) => { console.log('Error catch frontend------> ' + err); return 'No se ha podido realizar la operación' }
                }
            )
        }

    }

    return (
        <>
            <div className="flex min-h-screen justify-center items-center p-4">
                <Card className="w-full sm:max-w-lg">
                    <CardHeader>
                        <CardTitle>Registrar Cliente</CardTitle>
                        <CardDescription>
                            Inserta los valores adecuados para el cliente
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
                                                placeholder="CLI-000000"
                                                autoComplete="off"
                                                className="sm:max-w-25"

                                            />
                                            <Button className='sm:max-w-8 cursor-pointer' onClick={() => setSearchCustomerInvoice(true)}>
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
                                <div className="flex gap-2">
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
                                                    ref={inputName}
                                                    id="form-rhf-demo-name"
                                                    aria-invalid={fieldState.invalid}
                                                    placeholder="Nombre cliente"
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
                                </div>
                                <div className="flex gap-2">
                                    <Controller
                                        name="city"
                                        control={form.control}
                                        render={({ field, fieldState }) => (
                                            <Field data-invalid={fieldState.invalid}>
                                                <FieldLabel htmlFor="form-rhf-demo-city">
                                                    Ciudad
                                                </FieldLabel>
                                                <Input
                                                    {...field}
                                                    id="form-rhf-demo-city"

                                                    aria-invalid={fieldState.invalid}
                                                    placeholder="Ciudad"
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
                                </div>
                                <Controller
                                    name="taxpayerType"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field

                                            data-invalid={fieldState.invalid}
                                        >
                                            <FieldContent>
                                                <FieldLabel htmlFor="form-rhf-select-taxpayerType">
                                                    NCF
                                                </FieldLabel>
                                                <FieldDescription>
                                                    Selecciona el tipo de NCF
                                                </FieldDescription>
                                                {fieldState.invalid && (
                                                    <FieldError errors={[fieldState.error]} />
                                                )}
                                            </FieldContent>
                                            <Select
                                                name={field.name}
                                                value={field.value}
                                                onValueChange={field.onChange}
                                            >
                                                <SelectTrigger
                                                    id="form-rhf-select-taxpayerType"
                                                    aria-invalid={fieldState.invalid}
                                                    className="min-w-30"
                                                >
                                                    <SelectValue placeholder="Select" />
                                                </SelectTrigger>
                                                <SelectContent side="left" >
                                                    <SelectItem value="auto">auto</SelectItem>
                                                    <SelectSeparator />
                                                    {taxpayerType.map((taxpayerType) => (
                                                        <SelectItem key={taxpayerType.value} value={taxpayerType.value}>
                                                            {taxpayerType.label}
                                                        </SelectItem>
                                                    ))}
                                                </SelectContent>
                                            </Select>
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
                                <Controller
                                    name="creditLimit"
                                    control={form.control}
                                    render={({ field, fieldState }) => (
                                        <Field
                                            data-invalid={fieldState.invalid}
                                        >

                                            <FieldContent>
                                                <FieldLabel htmlFor="form-rhf-demo-creditLimit">
                                                    Limite de credito
                                                </FieldLabel>
                                                <FieldDescription>
                                                    Define el limite del credito disponible
                                                </FieldDescription>
                                                {fieldState.invalid && (
                                                    <FieldError errors={[fieldState.error]} />
                                                )}
                                            </FieldContent>

                                            <Input
                                                {...field}
                                                className="sm:max-w-20"
                                                id="form-rhf-demo-creditLimit"
                                                aria-invalid={fieldState.invalid}
                                                onFocus={(e) => e.target.select()}
                                                placeholder="0.00"
                                                autoComplete="off"

                                            />

                                        </Field>
                                    )}
                                />

                            </FieldGroup>
                        </form>

                    </CardContent>
                    <CardFooter>
                        <Field orientation="horizontal">
                            <Button type="button" variant="outline" onClick={() => {
                                setCustomer(undefined);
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
                    {search && <Search setSearch={setSearchCustomerInvoice} setElement={setCustomer} target='customer'></Search>}
                </AnimatePresence>
                <Toaster></Toaster>
            </div >

        </>
    )
}
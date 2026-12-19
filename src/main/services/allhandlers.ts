import login from "./auth.service";
import customer from "./customer/customer";
import products from "./products/product";
import supplier from "./supplier/supplier";
import users from "./users/users";

export default function registerAllHandlers() {
    login();
    users();
    products();
    supplier();
    customer();
}
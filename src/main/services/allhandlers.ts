import login from "./auth.service";
import products from "./products/product";
import supplier from "./supplier/supplier";
import users from "./users/users";

export default function registerAllHandlers() {
    login();
    users();
    products();
    supplier();
}
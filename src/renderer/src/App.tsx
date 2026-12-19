
import { Routes, Route } from 'react-router'
import LoginPage from './pages/login/Login'
import HomePage from './pages/home/HomePage'
import CreateProduct from './modules/inventory/CreateProduct'
import CreateSuppliers from './modules/inventory/CreateSuppliers'
import CreatePurchases from './modules/inventory/CreatePurchases'
import UserManagment from './modules/sistem_security/UserManagement'
import CustomerMaster from './modules/checking_account/CustomerMaster'
function App(): React.JSX.Element {


  return (
    <>
      <Routes>
        <Route path='/' element={<LoginPage />}></Route>
        <Route path='/home' element={<HomePage />}>
          {/* {inventory} */}
          <Route path='createProduct' element={<CreateProduct />}></Route>
          <Route path='createSuppliers' element={<CreateSuppliers />}></Route>
          <Route path='createPurchases' element={<CreatePurchases />}></Route>
          {/**sistem_security */}
          <Route path='userManagement' element={<UserManagment />}></Route>
          {/* checking_account */}
          <Route path='customerMaster' element={<CustomerMaster />}></Route>
        </Route>

      </Routes>


    </>
  )
}

export default App

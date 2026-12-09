import axios from "axios"
import { ipcMain } from "electron"
import { getToken } from "../auth.service"

export default function supplier() {
    ipcMain.handle('supplier:create', async (_event, data) => {
        try {
            const response = axios.post('http://localhost:5125/api/suppliers', data, {
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${getToken()}`
                }
            });
            return (await response).data;
        } catch (error) {
            console.log('Error main:process-----> ' + error);
        }
    });
    ipcMain.handle('supplier:get', async (_event, dto) => {
        try {
            const response = axios.get('http://localhost:5125/api/suppliers', {
                params: {
                    search: dto
                },
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${getToken()}`
                }
            });

            return (await response).data
        } catch (error) {
            console.log('Error main:process------> ' + error);
        }
    });
    ipcMain.handle('supplier:update', async (_event, id, dto) => {
        try {
            const response = axios.put(`http://localhost:5125/api/suppliers/${id}`, dto, {
                headers: {
                    'Content-Type': "application/json",
                    'Authorization': `Bearer ${getToken()}`
                }
            });

            return (await response).data;
        } catch (error) {
            if (axios.isAxiosError(error)) {

                const problemDetails = error.response?.data?.detail;
                throw new Error(problemDetails);
            }
            console.log('Error main:process -----> ' + error);
        }
    });
    ipcMain.handle('supplier:getCode', async (_event, data) => {
        try {
            const response = await axios.get(`http://localhost:5125/api/suppliers/by-code/${data}`, {
                headers: {
                    'Content-Type': "application/json",
                    'Authorization': `Bearer ${getToken()}`
                },
            });
            return response.data;
        } catch (error) {
            console.log('Error main:process-------> ' + error);
        }
    })
}
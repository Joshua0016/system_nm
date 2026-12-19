import axios from "axios";
import { ipcMain } from "electron";
import { getToken } from "../auth.service";

export default function customer() {
    ipcMain.handle('customer:create', async (_event, dto) => {
        try {
            const response = axios.post('http://localhost:5125/api/clients', dto, {
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${getToken()}`
                }
            });
            return (await response).data;
        } catch (error) {
            console.log('Error main:process-------> ' + error);
        }
    });

    ipcMain.handle('customer:getCode', async (_event, dto) => {
        try {
            const response = axios.get(`http://localhost:5125/api/clients/by-code/${dto}`, {
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${getToken()}`
                }
            });
            return (await response).data;
        } catch (error) {
            console.log('Error main:process-------> ' + error);
        }
    });

    ipcMain.handle('customer:update', async (_event, id, dto) => {
        try {
            const response = axios.put(`http://localhost:5125/api/clients/${id}`, dto, {
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${getToken()}`
                }
            });
            return (await response).data;
        } catch (error) {
            console.log('Error main:process--------> ' + error);
        }


    });

    ipcMain.handle('customer:get', async (_event, dto) => {
        try {
            const response = axios.get("http://localhost:5125/api/clients", {
                params: {
                    search: dto
                },
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${getToken()}`
                }
            });
            return (await response).data;
        } catch (error) {
            console.log('Error main:process--------> ' + error);
        }
    })
}
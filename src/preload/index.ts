import { contextBridge, ipcRenderer } from 'electron'
import { electronAPI } from '@electron-toolkit/preload'

// Custom APIs for renderer
export const api = {
  auth: {
    login: (dto) => ipcRenderer.invoke('auth:login', dto)
  },
  user: {
    get: (id: number) => ipcRenderer.invoke('user:get', id),
    getAll: () => ipcRenderer.invoke('user:getAll'),
    create: (dto) => ipcRenderer.invoke('user:create', dto),
    updateNameRole: (id: number, dto) => ipcRenderer.invoke('user:updateNameRole', id, dto),
    updatePassword: (id: number, dto) => ipcRenderer.invoke('user:updatePassword', id, dto),
    activate: (id: number) => ipcRenderer.invoke('user:activate', id),
    desactivate: (id: number) => ipcRenderer.invoke('user:desactivate', id)
  },
  product: {
    getCode: (dto) => ipcRenderer.invoke('product:getCode', dto),
    create: (dto) => ipcRenderer.invoke('product:create', dto),
    update: (id: number, dto) => ipcRenderer.invoke('product:update', id, dto),
    get: (dto: string) => ipcRenderer.invoke('product:get', dto),
  },
  supplier: {
    create: (dto) => ipcRenderer.invoke('supplier:create', dto),
    get: (dto) => ipcRenderer.invoke('supplier:get', dto),
    getCode: (dto) => ipcRenderer.invoke('supplier:getCode', dto),
    update: (id: number, dto) => ipcRenderer.invoke('supplier:update', id, dto)
  },
  customer: {
    create: (dto) => ipcRenderer.invoke('customer:create', dto),
    getCode: (dto) => ipcRenderer.invoke('customer:getCode', dto),
    update: (id: number, dto) => ipcRenderer.invoke('customer:update', id, dto),
    get: (dto) => ipcRenderer.invoke('customer:get', dto),
  }
}
export const CustomApi = typeof api;

// Use `contextBridge` APIs to expose Electron APIs to
// renderer only if context isolation is enabled, otherwise
// just add to the DOM global.
if (process.contextIsolated) {
  try {
    contextBridge.exposeInMainWorld('electron', electronAPI)
    contextBridge.exposeInMainWorld('api', api)
  } catch (error) {
    console.error(error)
  }
} else {
  // @ts-ignore (define in dts)
  window.electron = electronAPI
  // @ts-ignore (define in dts)
  window.api = api
}

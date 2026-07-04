import axios from 'axios';
export const api=axios.create({baseURL:import.meta.env.VITE_API_URL??'/api'});
api.interceptors.request.use(c=>{const token=localStorage.getItem('token');if(token)c.headers.Authorization=`Bearer ${token}`;return c});
api.interceptors.response.use(r=>r,e=>{if(e.response?.status===401){localStorage.clear();window.location.href='/login'}return Promise.reject(e)});
export type Role='Admin'|'Crew'|'Vendor'|'Security'|'Regulator';
export interface User { id:string; email:string; displayName:string; role:Role }
export interface Metrics { flights:number;crew:number;activePasses:number;transportAssignments:number;hotelBookings:number;alerts:number }

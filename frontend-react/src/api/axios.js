import axios from "axios"

console.log("DEBUG API URL:", import.meta.env.VITE_API_URL);
const API_BASE_URL = import.meta.env.VITE_API_URL || "";

export default axios.create({
    baseURL: `${API_BASE_URL}/api`
});
import axios from "axios"

console.log("DEBUG API URL:", process.env.REACT_APP_API_URL);
const API_BASE_URL = process.env.REACT_APP_API_URL || "";

export default axios.create({
    baseURL: `${API_BASE_URL}/api`
});
import axios from "axios"

const BASE_URL = "https://localhost:7043";
export default axios.create({
    baseURL: BASE_URL
});
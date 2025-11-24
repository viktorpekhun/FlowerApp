import axios from "./axios";

const FLOWER_PATH = "api/Flower";

export const identify = (file) => {
    const formData = new FormData();
    formData.append('file', file);
    return axios.post(`${FLOWER_PATH}/identify`, formData, {
        headers: {
            'Content-Type': 'multipart/form-data',
        },
    });
};
import { useState } from 'react'
import styles from './FlowerModule.module.css'
import { identify } from '../../api/flowerApi.js'
import { flowerTranslations } from '../../assets/flowerTranslations.js'

const FlowerModule = () => {
    const [file, setFile] = useState(null);
    const [preview, setPreview] = useState(null);
    const [result, setResult] = useState(null);
    const [loading, setLoading] = useState(null);
    const [error, setError] = useState(null);

    const handleFileChange = (e) => {
        const selectedFile = e.target.files[0];
        if (selectedFile) {
            setFile(selectedFile);
            setPreview(URL.createObjectURL(selectedFile));
            setResult(null);
            setError(null);
        }
    };
    
    const handleUpload = async () => {
        if (!file) return;
        
        setLoading(true);
        setError(null);

        try {
            const response = await identify(file);
            setResult(response.data);
        } catch (err) {
            console.error(err)
            setError(err);
        } finally {
            setLoading(false);
        }
    };

    const getUkrainianName = (englishName) => {
        const key = englishName.toLowerCase();;
        return flowerTranslations[key] || englishName;
    };

    return (
        <div className={styles["container"]}>
            <h1>Розпізнавач квіток</h1>

            <div className={styles["upload-section"]}>
                <input
                    type="file"
                    accept="image/*"
                    onChange={handleFileChange}
                />
            </div>

            {preview && (
                <div className={styles["preview-container"]}>
                    <img src={preview} alt="Selected" className={styles["image-preview"]} />
                </div>
            )}

            <button
                onClick={handleUpload}
                disabled={!file || loading}
                className={styles["predict-btn"]}
            >
                {loading ? "Аналіз..." : "Розпізнати"}
            </button>

            {error && <p className={styles["error-msg"]}>{error}</p>}

            {result && (
                <div className={styles["result-card"]}>
                    <h2>Це: <span className={styles["flower-name"]}>
                        {getUkrainianName(result.flowerName)}
                    </span></h2>
                    <p>Точність: <b>{(result.confidence * 100).toFixed(1)}%</b></p>
                </div>
            )}
        </div>
    );
}

export default FlowerModule;
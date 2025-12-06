import { useState, useRef, useEffect } from 'react'
import styles from './FlowerModule.module.css'
import { identify } from '../../api/flowerApi.js'
import { flowerTranslations } from '../../assets/flowerTranslations.js'

const FlowerModule = () => {
    const [file, setFile] = useState(null);
    const [preview, setPreview] = useState(null);
    const [result, setResult] = useState(null);
    const [loading, setLoading] = useState(null);
    const [error, setError] = useState(null);
    
    const fileInputRef = useRef(null);

    const handleFileChange = (e) => {
        const selectedFile = e.target.files[0];
        if (selectedFile) {
            setFile(selectedFile);
            setPreview(URL.createObjectURL(selectedFile));
            setResult(null);
            setError(null);
        }
    };
    
    const handleDeletePhoto = () => {
        setPreview(null);
        setFile(null);
        setResult(null);
        if (fileInputRef.current) {
            fileInputRef.current.value = ""; 
        }
    }

    const triggerFileSelect = () => {
        fileInputRef.current.click();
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

    useEffect(() => {
        const handleGlobalPaste = (e) => {
            if (e.clipboardData && e.clipboardData.files.length > 0) {
                const pastedFile = e.clipboardData.files[0];

                if (pastedFile.type.startsWith('image/')) {
                    e.preventDefault();

                    setFile(pastedFile);
                    setPreview(URL.createObjectURL(pastedFile));
                    setResult(null);
                    setError(null);
                }
            }
        };

        window.addEventListener('paste', handleGlobalPaste);
        return () => {
            window.removeEventListener('paste', handleGlobalPaste);
        };
    }, []);

    return (
        <div className={styles["container"]}>
            <h1>Розпізнавач квіток</h1>

            <div className={styles["upload-section"]}>
                { preview ?
                (
                    <div className={styles["preview-container"]}>
                        <img src={preview} alt="Selected" className={styles["image-preview"]} />
                        <button className={styles["delete-photo-button"]} onClick={handleDeletePhoto}>
                            <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" fill="currentColor" className="bi bi-x-lg" viewBox="0 0 16 16">
                                <path d="M2.146 2.854a.5.5 0 1 1 .708-.708L8 7.293l5.146-5.147a.5.5 0 0 1 .708.708L8.707 8l5.147 5.146a.5.5 0 0 1-.708.708L8 8.707l-5.146 5.147a.5.5 0 0 1-.708-.708L7.293 8 2.146 2.854Z"/>
                            </svg>
                        </button>
                    </div>
                ) : (
                    <div className={styles["upload-controls"]}>
                        <input
                            type="file"
                            accept="image/*"
                            onChange={handleFileChange}
                            ref={fileInputRef}
                            style={{ display: 'none' }}
                        />

                        <div className={styles["placeholder-box"]}>
                            <p>Завантажте фото квітки</p>
                            
                            <div className={styles["button-group"]}>
                                <button onClick={triggerFileSelect} className={styles["action-button"]}>
                                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" className="bi bi-folder2-open" viewBox="0 0 16 16">
                                        <path d="M1 3.5A1.5 1.5 0 0 1 2.5 2h2.764c.958 0 1.76.56 2.311 1.184C7.985 3.648 8.48 4 9 4h4.5A1.5 1.5 0 0 1 15 5.5v.64c.57.265.94.876.856 1.546l-.64 5.124A2.5 2.5 0 0 1 12.733 15H3.266a2.5 2.5 0 0 1-2.481-2.19l-.64-5.124A1.5 1.5 0 0 1 1 6.14zM2 6h12v-.5a.5.5 0 0 0-.5-.5H9c-.964 0-1.71-.629-2.174-1.154C6.374 3.334 5.82 3 5.264 3H2.5a.5.5 0 0 0-.5.5zm-.367 1a.5.5 0 0 0-.496.562l.64 5.124A1.5 1.5 0 0 0 3.266 14h9.468a1.5 1.5 0 0 0 1.489-1.314l.64-5.124A.5.5 0 0 0 14.367 7z"/>
                                    </svg>
                                    Вибрати файл
                                </button>            
                            </div>
                        </div>
                    </div>
                )}
            </div>

            <button
                onClick={handleUpload}
                disabled={!file || loading}
                className={styles["predict-btn"]}
            >
                {loading ? "Аналіз..." : "Розпізнати"}
            </button>

            {error && <p className={styles["error-msg"]}>Помилка розпізнавання</p>}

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
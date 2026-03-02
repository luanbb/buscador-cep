body {
    font-family: Arial, sans-serif;
    background-color: #f4f4.f9;
    display: flex;
    justify-content: center;
    align-items: center;
    height: 100vh;
    margin: 0;
}

.container {
    background: white;
    padding: 2rem;
    border-radius: 10px;
    box-shadow: 0 4px 6px rgba(0,0,0,0.1);
    width: 350px;
}

h1 { font-size: 1.5rem; text-align: center; color: #333; }

.search-box { display: flex; gap: 10px; margin-bottom: 20px; }

input {
    flex: 1;
    padding: 10px;
    border: 1px solid #ccc;
    border-radius: 5px;
}

button {
    padding: 10px;
    background-color: #007bff;
    color: white;
    border: none;
    border-radius: 5px;
    cursor: pointer;
}

button:hover { background-color: #0056b3; }

.result-area p {
    margin: 10px 0;
    border-bottom: 1px solid #eee;
    padding-bottom: 5px;
}
import { useState, useEffect } from 'react';
import Heading from './components/Heading';
import BowlerTable from './components/BowlerTable';
import './App.css';

const API_BASE = 'http://localhost:5102';

function App() {
  const [bowlers, setBowlers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch(`${API_BASE}/api/bowlers`)
      .then((res) => {
        if (!res.ok) throw new Error(res.statusText);
        return res.json();
      })
      .then((data) => {
        setBowlers(data);
        setError(null);
      })
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, []);

  return (
    <main className="app">
      <Heading />
      <BowlerTable bowlers={bowlers} loading={loading} error={error} />
    </main>
  );
}

export default App;

import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import Navbar from './components/Navbar/Navbar';
import HomePage from './pages/HomePage';
import BooksPage from './pages/BooksPage';
import StudentsPage from './pages/StudentsPage';
import UserPage from './pages/UserPage';
import './App.css';

function App() {
    return (
        <Router>
            <div className="app">
                <Navbar />
                <main className="main-content">
                    <Routes>
                        <Route path="/" element={<HomePage />} />
                        <Route path="/books" element={<BooksPage />} />
                        <Route path="/students" element={<StudentsPage />} />
                        <Route path="/users" element={<UserPage />} />
                    </Routes>
                </main>
            </div>
        </Router>
    );
}

export default App; 
import React from 'react';
import { Link } from 'react-router-dom';
import './HomePage.css';

const HomePage = () => {
    return (
        <div className="home-page">
            <div className="hero-section">
                <h1>Welcome to Library</h1>
                <p>Manage your books efficiently and keep track of your reading habits.</p>
            </div>

            <div className="features-section">
                <h2>Features</h2>
                <div className="features-grid">
                    <div className="feature-card">
                        <h3>Books</h3>
                        <p>Organize your collection by books for better tracking.</p>
                        <Link to="/books" className="feature-link">
                            Go to Books
                        </Link>
                    </div>

                    <div className="feature-card">
                        <h3>Students</h3>
                        <p>Manage students to monitor their reading progress.</p>
                        <Link to="/students" className="feature-link">
                            Go to Students
                        </Link>
                    </div>

                    <div className="feature-card">
                        <h3>Users</h3>
                        <p>Register and manage users for the library system.</p>
                        <Link to="/users" className="feature-link">
                            Register User
                        </Link>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default HomePage;

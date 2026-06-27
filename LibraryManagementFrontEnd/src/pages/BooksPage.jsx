import React, { useState } from 'react';
import BookList from '../components/BookList/BookList';
import CreateBookForm from '../components/CreateBookForm/CreateBookForm';
import './BooksPage.css';

const BooksPage = () => {
    const [showCreateForm, setShowCreateForm] = useState(false);
    const [editingBook, setEditingBook] = useState(null);

    const handleCreateSuccess = () => {
        window.location.reload();
    };

    const handleEdit = (book) => {
        setEditingBook(book);
        setShowCreateForm(true);
    };

    const handleFormClose = () => {
        setShowCreateForm(false);
        setEditingBook(null);
    };

    return (
        <div className="books-page">
            <div className="page-header">
                <h1>Books</h1>
                <button
                    className="create-button"
                    onClick={() => setShowCreateForm(true)}
                >
                    Create Book
                </button>
            </div>

            <BookList onEdit={handleEdit} />

            {showCreateForm && (
                <CreateBookForm
                    onClose={handleFormClose}
                    onSuccess={handleCreateSuccess}
                    bookId={editingBook?.id}
                    initialData={editingBook}
                />
            )}
        </div>
    );
};

export default BooksPage;


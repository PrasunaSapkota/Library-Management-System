/* eslint-disable react-hooks/exhaustive-deps */
import React, { useState, useEffect } from 'react';
import { bookService } from '../../Services/bookService';
import ConfirmationModal from '../ConfirmationModal/ConfirmationModal';
import './BookList.css';

const BookList = ({ onEdit }) => {
    const [books, setBooks] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);
    const [filters, setFilters] = useState({
        name: '',
        code: ''
    });
    const [deleteModal, setDeleteModal] = useState({
        isOpen: false,
        book: null
    });

    const fetchBooks = async () => {
        setLoading(true);
        setError(null);
        try {
            const response = await bookService.getAllBooks(
                filters.name,
                filters.code
            );

            if (response && response.success && Array.isArray(response.books)) {
                setBooks(response.books);
            } else {
                throw new Error('Invalid response format from API');
            }
        } catch (err) {
            setError('Failed to fetch books');
            console.error('Error:', err);
            setBooks([]);
        } finally {
            setLoading(false);
        }
    };

    // eslint-disable-next-line react-hooks/exhaustive-deps
    useEffect(() => {
        fetchBooks();
    }, []);

    const handleFilterChange = (e) => {
        const { name, value } = e.target;
        setFilters(prev => ({
            ...prev,
            [name]: value
        }));
    };

    const handleFilterSubmit = (e) => {
        e.preventDefault();
        fetchBooks();
    };

    const handleEdit = (book) => {
        onEdit(book);
    };

    const handleDelete = (book) => {
        setDeleteModal({
            isOpen: true,
            book
        });
    };

    const confirmDelete = async () => {
        try {
            const response = await bookService.deleteBook(deleteModal.book.id);
            if (response.success) {
                alert(response.message);
                fetchBooks();
            } else {
                throw new Error('Failed to delete book');
            }
        } catch (err) {
            console.error('Error deleting book:', err);
            setError('Failed to delete book');
        } finally {
            setDeleteModal({
                isOpen: false,
                book: null
            });
        }
    };

    const closeDeleteModal = () => {
        setDeleteModal({
            isOpen: false,
            book: null
        });
    };

    if (loading) return <div>Loading books...</div>;
    if (error) return <div className="error">{error}</div>;

    return (
        <div className="book-list-container">
            <h2>Books</h2>

            {/* Filter Form */}
            <form onSubmit={handleFilterSubmit} className="filter-form">
                <div className="filter-group">
                    <label htmlFor="name">Name:</label>
                    <input
                        type="text"
                        id="name"
                        name="name"
                        value={filters.name}
                        onChange={handleFilterChange}
                        placeholder="Enter book name"
                    />
                </div>
                <div className="filter-group">
                    <label htmlFor="code">Code:</label>
                    <input
                        type="text"
                        id="code"
                        name="code"
                        value={filters.code}
                        onChange={handleFilterChange}
                        placeholder="Enter book code"
                    />
                </div>
                <button type="submit">Apply Filters</button>
            </form>

            {/* Books Table */}
            <div className="books-table">
                <table>
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Name</th>
                            <th>Code</th>
                            <th>Description</th>
                            <th>Is Active</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        {books && books.length > 0 ? (
                            books.map((book) => (
                                <tr key={book.id}>
                                    <td>{book.id}</td>
                                    <td>{book.name}</td>
                                    <td>{book.code}</td>
                                    <td>{book.description}</td>
                                    <td>{book.isActive ? 'Yes' : 'No'}</td>
                                    <td className="actions-cell">
                                        <button
                                            className="action-button edit-button"
                                            onClick={() => handleEdit(book)}
                                            title="Edit"
                                        >
                                            ✎
                                        </button>
                                        <button
                                            className="action-button delete-button"
                                            onClick={() => handleDelete(book)}
                                            title="Delete"
                                        >
                                            ×
                                        </button>
                                    </td>
                                </tr>
                            ))
                        ) : (
                            <tr>
                                <td colSpan="6" className="no-data">No books found</td>
                            </tr>
                        )}
                    </tbody>
                </table>
            </div>

            {/* Delete Confirmation Modal */}
            <ConfirmationModal
                isOpen={deleteModal.isOpen}
                onClose={closeDeleteModal}
                onConfirm={confirmDelete}
                title="Delete Book"
                message={`Are you sure you want to delete the book "${deleteModal.book?.name}"?`}
            />
        </div>
    );
};

export default BookList;
/* eslint-enable react-hooks/exhaustive-deps */


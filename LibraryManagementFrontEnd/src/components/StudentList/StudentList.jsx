/* eslint-disable react-hooks/exhaustive-deps */
import React, { useState, useEffect } from 'react';
import { studentService } from '../../Services/studentService';
import ConfirmationModal from '../ConfirmationModal/ConfirmationModal';
import './StudentList.css';

const StudentList = ({ onEdit }) => {
    const [students, setStudents] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);
    const [filters, setFilters] = useState({
        name: '',
        code: ''
    });
    const [deleteModal, setDeleteModal] = useState({
        isOpen: false,
        student: null
    });

    const fetchStudents = async () => {
        setLoading(true);
        setError(null);
        try {
            const response = await studentService.getAllStudents(
                filters.name,
                filters.code
            );

            if (response && response.success && Array.isArray(response.students)) {
                setStudents(response.students);
            } else {
                throw new Error('Invalid response format from API');
            }
        } catch (err) {
            setError('Failed to fetch students');
            console.error('Error:', err);
            setStudents([]);
        } finally {
            setLoading(false);
        }
    };

    // eslint-disable-next-line react-hooks/exhaustive-deps
    useEffect(() => {
        fetchStudents();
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
        fetchStudents();
    };

    const handleDelete = (student) => {
        setDeleteModal({
            isOpen: true,
            student: student
        });
    };

    const confirmDelete = async () => {
        try {
            const response = await studentService.deleteStudent(deleteModal.student.id);
            if (response.success) {
                alert(response.message);
                fetchStudents();
            } else {
                throw new Error('Failed to delete student');
            }
        } catch (err) {
            console.error('Error deleting student:', err);
            setError('Failed to delete student');
        } finally {
            closeDeleteModal();
        }
    };

    const closeDeleteModal = () => {
        setDeleteModal({
            isOpen: false,
            student: null
        });
    };

    if (loading) return <div className="loading">Loading students...</div>;
    if (error) return <div className="error">{error}</div>;

    return (
        <div className="student-list-container">
            <h2>Students</h2>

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
                        placeholder="Enter student name"
                    />
                </div>
                <div className="filter-group">
                    <label htmlFor="code">Roll Number:</label>
                    <input
                        type="text"
                        id="code"
                        name="code"
                        value={filters.code}
                        onChange={handleFilterChange}
                        placeholder="Enter student roll number"
                    />
                </div>
                <button type="submit" className="filter-button">
                    Apply Filters
                </button>
            </form>

            {/* Students Table */}
            <div className="students-table">
                <table>
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Name</th>
                            <th>Roll Number</th>
                            <th>Description</th>
                            <th>Is Active</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        {students && students.length > 0 ? (
                            students.map((student) => (
                                <tr key={student.id}>
                                    <td>{student.id}</td>
                                    <td>{student.name}</td>
                                    <td>{student.code}</td>
                                    <td>{student.description}</td>
                                    <td>{student.isActive ? 'Yes' : 'No'}</td>
                                    <td className="actions-cell">
                                        <button
                                            className="action-button edit-button"
                                            onClick={() => onEdit(student)}
                                            title="Edit"
                                        >
                                            ✎
                                        </button>
                                        <button
                                            className="action-button delete-button"
                                            onClick={() => handleDelete(student)}
                                            title="Delete"
                                        >
                                            ×
                                        </button>
                                    </td>
                                </tr>
                            ))
                        ) : (
                            <tr>
                                <td colSpan="6" className="no-data">No students found</td>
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
                title="Delete Student"
                message={`Are you sure you want to delete the student "${deleteModal.student?.name}"?`}
            />
        </div>
    );
};

export default StudentList;
/* eslint-enable react-hooks/exhaustive-deps */


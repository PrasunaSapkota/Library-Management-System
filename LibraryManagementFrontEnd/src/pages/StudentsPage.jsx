import React, { useState } from 'react';
import StudentList from '../components/StudentList/StudentList';
import CreateStudentForm from '../components/CreateStudentForm/CreateStudentForm';
import './StudentsPage.css';

const StudentsPage = () => {
    const [showCreateForm, setShowCreateForm] = useState(false);
    const [editingStudent, setEditingStudent] = useState(null);

    const handleCreateSuccess = () => {
        setShowCreateForm(false);
    };

    const handleEdit = (student) => {
        setEditingStudent(student);
        setShowCreateForm(true);
    };

    const handleFormClose = () => {
        setShowCreateForm(false);
        setEditingStudent(null);
    };

    return (
        <div className="students-page">
            <div className="page-header">
                <h1>Students</h1>
                <button
                    className="create-button"
                    onClick={() => setShowCreateForm(true)}
                >
                    Create Student
                </button>
            </div>

            <StudentList onEdit={handleEdit} />

            {showCreateForm && (
                <CreateStudentForm
                    onClose={handleFormClose}
                    onSuccess={handleCreateSuccess}
                    initialData={editingStudent}
                />
            )}
        </div>
    );
};

export default StudentsPage;


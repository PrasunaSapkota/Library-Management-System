const API_URL = 'https://localhost:7122/api';

export const studentService = {
    getAllStudents: async (name = '', rollNumber = '') => {
        try {
            const response = await fetch(`${API_URL}/Students/GetAllStudents?name=${name}&code=${rollNumber}`);
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            const data = await response.json();
            const students =
                data?.students ||
                data?.status ||
                data?.data ||
                (Array.isArray(data) ? data : []);

            return {
                success: data?.success ?? Array.isArray(students),
                students: Array.isArray(students) ? students : []
            };
        } catch (error) {
            console.error('Error fetching students:', error);
            throw error;
        }
    },

    registerStudent: async (studentData) => {
        try {
            const response = await fetch(`${API_URL}/Students/RegisterStudents`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(studentData)
            });

            if (!response.ok) {
                throw new Error('Network response was not ok');
            }

            const message = await response.text();
            return { success: true, message };
        } catch (error) {
            console.error('Error registering student:', error);
            throw error;
        }
    },

    deleteStudent: async (id) => {
        try {
            const response = await fetch(`${API_URL}/Students/DeleteStudents?id=${id}`);
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }

            const message = await response.text();
            return { success: true, message };
        } catch (error) {
            console.error('Error deleting student:', error);
            throw error;
        }
    }
};


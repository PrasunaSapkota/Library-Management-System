const API_BASE_URL = 'https://localhost:7122/api';

export const bookService = {
    // Get all books with optional filters
    getAllBooks: async (name, code) => {
        try {
            const queryParams = new URLSearchParams({
                name: name || '',
                code: code || ''
            });

            const response = await fetch(`${API_BASE_URL}/Books/GetAllBooks?${queryParams}`);
            if (!response.ok) {
                throw new Error('Failed to fetch books');
            }
            const data = await response.json();

            // Backend returns: { success: boolean, books: [...] }
            return {
                success: !!data?.success,
                books: Array.isArray(data?.books) ? data.books : []
            };
        } catch (error) {
            console.error('Error fetching books:', error);
            throw error;
        }
    },

    // Get a single book by ID
    getBookById: async (id) => {
        try {
            const response = await fetch(`${API_BASE_URL}/Books/GetBooksById?id=${id}`);
            if (!response.ok) {
                throw new Error('Failed to fetch book');
            }
            const data = await response.json();
            // Normalize single item response
            return data?.book || data?.books || data;
        } catch (error) {
            console.error('Error fetching book:', error);
            throw error;
        }
    },

    // Save book (create or update)
    saveBook: async (bookData) => {
        try {
            console.log('Saving book with data:', bookData); // Debug log

            const response = await fetch(`${API_BASE_URL}/Books/RegisterBooks`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    id: bookData.id || 0,
                    name: bookData.name,
                    code: bookData.code,
                    description: bookData.description,
                    isActive: bookData.isActive
                })
            });

            console.log('Response status:', response.status); // Debug log

            if (!response.ok) {
                throw new Error('Failed to save book');
            }

            // Read the response text
            const responseText = await response.text();
            console.log('Response text:', responseText); // Debug log

            return {
                success: true,
                message: responseText
            };
        } catch (error) {
            console.error('Error saving book:', error);
            throw error;
        }
    },

    // Delete a book
    deleteBook: async (id) => {
        try {
            const response = await fetch(`${API_BASE_URL}/Books/DeleteBooks?id=${id}`, {
                method: 'GET'
            });

            if (!response.ok) {
                throw new Error('Failed to delete book');
            }

            // Read the response text which is the message
            const message = await response.text();
            return {
                success: true,
                message: message
            };
        } catch (error) {
            console.error('Error deleting book:', error);
            throw error;
        }
    }
};


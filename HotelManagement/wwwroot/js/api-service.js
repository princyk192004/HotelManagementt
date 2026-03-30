/**
 * LuxeHotels API Service
 * Centralized logic for all backend communication
 */
const apiService = {
    BASE_URL: window.location.origin + '/api',

    async getHotels(location = '') {
        const url = location 
            ? `${this.BASE_URL}/hotel?location=${encodeURIComponent(location)}`
            : `${this.BASE_URL}/hotel`;
        
        const response = await fetch(url);
        if (!response.ok) throw new Error(await response.text() || 'Failed to fetch hotels');
        return await response.json();
    },

    async getRooms(hotelId) {
        const response = await fetch(`${this.BASE_URL}/room/${hotelId}`);
        if (!response.ok) throw new Error(await response.text() || 'Failed to fetch rooms');
        return await response.json();
    },

    async bookRoom(bookingData) {
        const response = await fetch(`${this.BASE_URL}/booking`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(bookingData)
        });
        
        if (!response.ok) throw new Error(await response.text() || 'Booking failed');
        return await response.json();
    },

    async getBookings(email) {
        if (!email) return [];
        const response = await fetch(`${this.BASE_URL}/booking?email=${encodeURIComponent(email)}`);
        if (!response.ok) throw new Error(await response.text() || 'Failed to fetch bookings');
        return await response.json();
    },

    async cancelBooking(id) {
        const response = await fetch(`${this.BASE_URL}/booking/${id}`, {
            method: 'DELETE'
        });
        
        if (!response.ok) throw new Error(await response.text() || 'Cancellation failed');
        return await response.json();
    },

    async login(email, password) {
        const response = await fetch(`${this.BASE_URL}/auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password })
        });
        
        if (!response.ok) throw new Error(await response.text() || 'Login failed');
        return await response.json();
    },

    async register(userData) {
        const response = await fetch(`${this.BASE_URL}/auth/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(userData)
        });
        
        if (!response.ok) throw new Error(await response.text() || 'Registration failed');
        return await response.json();
    }
};

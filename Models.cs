using System;
using System.Collections.Generic;
using System.Drawing;

namespace CinemaApp.Models
{
    public enum UserRole { Client, Admin }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
    }

    public class Film
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int DurationMinutes { get; set; }
        public string Description { get; set; }
        public Image Poster { get; set; }   // <-- новое поле  
    }

    public class Hall
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
    }

    public class Session
    {
        public int Id { get; set; }
        public Film Film { get; set; }
        public Hall Hall { get; set; }
        public DateTime StartTime { get; set; }
        public decimal Price { get; set; }
        public List<Booking> Bookings { get; set; } = new List<Booking>();
        public List<List<bool>> SeatMap { get; set; } = new List<List<bool>>();

        public void InitSeatMap()
        {
            SeatMap.Clear();
            for (int i = 0; i < Hall.Rows; i++)
            {
                var row = new List<bool>();
                for (int j = 0; j < Hall.Columns; j++) row.Add(false);
                SeatMap.Add(row);
            }
        }

        public bool IsSeatAvailable(int row, int col)
        {
            return row >= 0 && row < Hall.Rows && col >= 0 && col < Hall.Columns && !SeatMap[row][col];
        }

        public bool BookSeat(int row, int col, User user)
        {
            if (IsSeatAvailable(row, col))
            {
                SeatMap[row][col] = true;
                Bookings.Add(new Booking
                {
                    Id = DataStore.NextBookingId++,
                    Session = this,
                    User = user,
                    Row = row,
                    Column = col,
                    BookingTime = DateTime.Now,
                    IsPaid = false
                });
                return true;
            }
            return false;
        }
    }

    public class Booking
    {
        public int Id { get; set; }
        public Session Session { get; set; }
        public User User { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public DateTime BookingTime { get; set; }
        public bool IsPaid { get; set; }
    }

    public class Notification
    {
        public int UserId { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
    }
}

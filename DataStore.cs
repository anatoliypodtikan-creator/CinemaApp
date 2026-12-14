using System;
using System.Collections.Generic;
using System.Linq;
using CinemaApp.Models;

namespace CinemaApp
{
    public static class DataStore
    {
        public static List<User> Users = new List<User>();
        public static List<Film> Films = new List<Film>();
        public static List<Hall> Halls = new List<Hall>();
        public static List<Session> Sessions = new List<Session>();
        public static List<Booking> AllBookings = new List<Booking>();
        public static List<Notification> Notifications = new List<Notification>();

        public static int NextUserId = 1, NextFilmId = 1, NextHallId = 1,
                           NextSessionId = 1, NextBookingId = 1;

        public static void Seed()
        {
            Users.Add(new User
            {
                Id = NextUserId++,
                Username = "admin",
                Password = "12345678",
                FullName = "Администратор",
                Role = UserRole.Admin
            });

            var hall1 = new Hall { Id = NextHallId++, Name = "Зал №1 (Красный)", Rows = 5, Columns = 8 };
            var hall2 = new Hall { Id = NextHallId++, Name = "Зал №2 (Синий)", Rows = 6, Columns = 10 };
            var hall3 = new Hall { Id = NextHallId++, Name = "Зал №3 (VIP)", Rows = 4, Columns = 6 };
            Halls.AddRange(new[] { hall1, hall2, hall3 });

            var films = new List<Film>
            {
                new Film { Id = NextFilmId++, Title = "Человек-паук",         Genre = "Фантастика", DurationMinutes = 130, Description = "Новая история героя Нью-Йорка." },
                new Film { Id = NextFilmId++, Title = "Аватар",               Genre = "Фантастика", DurationMinutes = 162, Description = "Путь воды: продолжение саги о Пандоре." },
                new Film { Id = NextFilmId++, Title = "Заря",                 Genre = "Драма",      DurationMinutes = 120, Description = "История о силе духа и выборе." },
                new Film { Id = NextFilmId++, Title = "Зелёная книга",         Genre = "Комедия",    DurationMinutes = 130, Description = "Путешествие двух непохожих людей." },
                new Film { Id = NextFilmId++, Title = "Бабушка лёгкого поведения 2", Genre = "Комедия", DurationMinutes = 110, Description = "Продолжение семейной комедии." },
                new Film { Id = NextFilmId++, Title = "Аквамен",               Genre = "Боевик",     DurationMinutes = 143, Description = "Владыка морей возвращается." }
            };

            for (int i = 0; i < films.Count; i++)
            {
                films[i].Poster = PosterHelper.CreatePlaceholder(films[i].Title, films[i].Genre, i);
                Films.Add(films[i]);
            }

            int sessionId = NextSessionId;
            for (int i = 0; i < films.Count; i++)
            {
                var session = new Session
                {
                    Id = sessionId++,
                    Film = films[i],
                    Hall = (i % 3 == 0) ? hall1 : (i % 3 == 1 ? hall2 : hall3),
                    StartTime = DateTime.Now.Date.AddDays(1 + (i % 5)).AddHours(12 + (i % 6)).AddMinutes(30),
                    Price = 400 + i * 50
                };
                session.InitSeatMap();
                Sessions.Add(session);
            }
            NextSessionId = sessionId;
        }

        public static User Authenticate(string login, string password)
            => Users.FirstOrDefault(u => u.Username == login && u.Password == password);

        public static void CancelBooking(Booking booking)
        {
            if (booking == null) return;
            var session = booking.Session;
            if (session != null)
            {
                session.SeatMap[booking.Row][booking.Column] = false;
                session.Bookings.Remove(booking);
            }
            AllBookings.Remove(booking);
        }
    }
}

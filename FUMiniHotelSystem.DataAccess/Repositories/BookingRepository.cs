using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using System.Linq.Expressions;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private static BookingRepository? _instance;
        private static readonly object _lock = new object();
        private List<Booking> _bookings;
        private int _nextId = 1;

        private BookingRepository()
        {
            _bookings = new List<Booking>();
            InitializeDefaultData();
        }

        public static BookingRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new BookingRepository();
                        }
                    }
                }
                return _instance;
            }
        }

        private void InitializeDefaultData()
        {
            var customers = CustomerRepository.Instance.GetAll();
            var rooms = RoomRepository.Instance.GetAll();

            if (customers.Count > 1 && rooms.Count > 0)
            {
                // Sample booking for John Doe
                Add(new Booking
                {
                    CustomerID = customers.First(c => c.EmailAddress == "john.doe@email.com").CustomerID,
                    RoomID = rooms.First().RoomID,
                    CheckInDate = DateTime.Now.AddDays(-5),
                    CheckOutDate = DateTime.Now.AddDays(-2),
                    TotalAmount = 150.00m,
                    BookingStatus = "Completed",
                    BookingDate = DateTime.Now.AddDays(-10)
                });

                // Sample booking for Jane Smith
                Add(new Booking
                {
                    CustomerID = customers.First(c => c.EmailAddress == "jane.smith@email.com").CustomerID,
                    RoomID = rooms.Skip(1).First().RoomID,
                    CheckInDate = DateTime.Now.AddDays(2),
                    CheckOutDate = DateTime.Now.AddDays(5),
                    TotalAmount = 240.00m,
                    BookingStatus = "Confirmed",
                    BookingDate = DateTime.Now.AddDays(-3)
                });
            }
        }

        public List<Booking> GetAll()
        {
            return _bookings.ToList();
        }

        public Booking? GetById(int id)
        {
            return _bookings.FirstOrDefault(b => b.BookingID == id);
        }

        public List<Booking> GetByCustomerId(int customerId)
        {
            return _bookings.Where(b => b.CustomerID == customerId).ToList();
        }

        public List<Booking> Search(Expression<Func<Booking, bool>> predicate)
        {
            return _bookings.AsQueryable().Where(predicate).ToList();
        }

        public void Add(Booking booking)
        {
            booking.BookingID = _nextId++;
            _bookings.Add(booking);
        }

        public void Update(Booking booking)
        {
            var existingBooking = _bookings.FirstOrDefault(b => b.BookingID == booking.BookingID);
            if (existingBooking != null)
            {
                var index = _bookings.IndexOf(existingBooking);
                _bookings[index] = booking;
            }
        }

        public void Delete(int id)
        {
            var booking = _bookings.FirstOrDefault(b => b.BookingID == id);
            if (booking != null)
            {
                _bookings.Remove(booking);
            }
        }

        public bool Exists(int id)
        {
            return _bookings.Any(b => b.BookingID == id);
        }
    }
}

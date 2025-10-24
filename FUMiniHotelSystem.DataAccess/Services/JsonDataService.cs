using System.Text.Json;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.DataAccess.Services
{
    public class JsonDataService
    {
        private readonly string _dataFilePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public JsonDataService()
        {
            // Tìm file PhuData.Json trong thư mục gốc của solution
            var currentDir = Directory.GetCurrentDirectory();
            var solutionDir = currentDir;
            
            // Tìm thư mục chứa file .sln
            while (solutionDir != null && !Directory.GetFiles(solutionDir, "*.sln").Any())
            {
                solutionDir = Path.GetDirectoryName(solutionDir);
            }
            
            if (solutionDir == null)
            {
                solutionDir = currentDir; // Fallback to current directory
            }
            
            _dataFilePath = Path.Combine(solutionDir, "PhuData.Json");
            
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public List<Customer> LoadCustomers()
        {
            if (!File.Exists(_dataFilePath))
            {
                return GetDefaultCustomers();
            }

            try
            {
                var json = File.ReadAllText(_dataFilePath);
                var data = JsonSerializer.Deserialize<PhuData>(json, _jsonOptions);
                return data?.Customers ?? GetDefaultCustomers();
            }
            catch
            {
                return GetDefaultCustomers();
            }
        }

        public void SaveCustomers(List<Customer> customers)
        {
            var data = LoadAllData();
            data.Customers = customers;
            SaveAllData(data);
        }

        public List<RoomType> LoadRoomTypes()
        {
            if (!File.Exists(_dataFilePath))
            {
                return GetDefaultRoomTypes();
            }

            try
            {
                var json = File.ReadAllText(_dataFilePath);
                var data = JsonSerializer.Deserialize<PhuData>(json, _jsonOptions);
                return data?.RoomTypes ?? GetDefaultRoomTypes();
            }
            catch
            {
                return GetDefaultRoomTypes();
            }
        }

        public void SaveRoomTypes(List<RoomType> roomTypes)
        {
            var data = LoadAllData();
            data.RoomTypes = roomTypes;
            SaveAllData(data);
        }

        public List<Room> LoadRooms()
        {
            if (!File.Exists(_dataFilePath))
            {
                return GetDefaultRooms();
            }

            try
            {
                var json = File.ReadAllText(_dataFilePath);
                var data = JsonSerializer.Deserialize<PhuData>(json, _jsonOptions);
                return data?.Rooms ?? GetDefaultRooms();
            }
            catch
            {
                return GetDefaultRooms();
            }
        }

        public void SaveRooms(List<Room> rooms)
        {
            var data = LoadAllData();
            data.Rooms = rooms;
            SaveAllData(data);
        }

        public List<Booking> LoadBookings()
        {
            if (!File.Exists(_dataFilePath))
            {
                return GetDefaultBookings();
            }

            try
            {
                var json = File.ReadAllText(_dataFilePath);
                var data = JsonSerializer.Deserialize<PhuData>(json, _jsonOptions);
                return data?.Bookings ?? GetDefaultBookings();
            }
            catch
            {
                return GetDefaultBookings();
            }
        }

        public void SaveBookings(List<Booking> bookings)
        {
            var data = LoadAllData();
            data.Bookings = bookings;
            SaveAllData(data);
        }

        private PhuData LoadAllData()
        {
            if (!File.Exists(_dataFilePath))
            {
                return new PhuData
                {
                    Customers = GetDefaultCustomers(),
                    RoomTypes = GetDefaultRoomTypes(),
                    Rooms = GetDefaultRooms(),
                    Bookings = GetDefaultBookings()
                };
            }

            try
            {
                var json = File.ReadAllText(_dataFilePath);
                return JsonSerializer.Deserialize<PhuData>(json, _jsonOptions) ?? new PhuData();
            }
            catch
            {
                return new PhuData
                {
                    Customers = GetDefaultCustomers(),
                    RoomTypes = GetDefaultRoomTypes(),
                    Rooms = GetDefaultRooms(),
                    Bookings = GetDefaultBookings()
                };
            }
        }

        private void SaveAllData(PhuData data)
        {
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(_dataFilePath, json);
        }

        private List<Customer> GetDefaultCustomers()
        {
            return new List<Customer>
            {
                new Customer
                {
                    CustomerID = 1,
                    CustomerFullName = "System Administrator",
                    EmailAddress = "admin@FUMiniHotelSystem.com",
                    Password = "@@abc123@@",
                    Telephone = "0123456789",
                    CustomerBirthday = new DateTime(1990, 1, 1),
                    CustomerStatus = 1,
                    IsAdmin = true
                },
                new Customer
                {
                    CustomerID = 2,
                    CustomerFullName = "John Doe",
                    EmailAddress = "john.doe@email.com",
                    Password = "password123",
                    Telephone = "0987654321",
                    CustomerBirthday = new DateTime(1985, 5, 15),
                    CustomerStatus = 1,
                    IsAdmin = false
                },
                new Customer
                {
                    CustomerID = 3,
                    CustomerFullName = "Jane Smith",
                    EmailAddress = "jane.smith@email.com",
                    Password = "password123",
                    Telephone = "0123456789",
                    CustomerBirthday = new DateTime(1992, 8, 22),
                    CustomerStatus = 1,
                    IsAdmin = false
                }
            };
        }

        private List<RoomType> GetDefaultRoomTypes()
        {
            return new List<RoomType>
            {
                new RoomType { RoomTypeID = 1, RoomTypeName = "Single Room", TypeDescription = "A room with one single bed", TypeNote = "Perfect for solo travelers" },
                new RoomType { RoomTypeID = 2, RoomTypeName = "Twin Room", TypeDescription = "A room with two single beds", TypeNote = "Ideal for friends or business travelers" },
                new RoomType { RoomTypeID = 3, RoomTypeName = "Studio Room", TypeDescription = "A room with a small kitchenette", TypeNote = "Great for extended stays" },
                new RoomType { RoomTypeID = 4, RoomTypeName = "Deluxe Room", TypeDescription = "A spacious room with premium amenities", TypeNote = "Enhanced comfort and luxury" },
                new RoomType { RoomTypeID = 5, RoomTypeName = "Suite", TypeDescription = "A large room with separate living area", TypeNote = "Premium accommodation" },
                new RoomType { RoomTypeID = 6, RoomTypeName = "President Suite", TypeDescription = "The most luxurious room in the hotel", TypeNote = "Ultimate luxury experience" },
                new RoomType { RoomTypeID = 7, RoomTypeName = "Connecting Room", TypeDescription = "Two rooms connected by a door", TypeNote = "Perfect for families" }
            };
        }

        private List<Room> GetDefaultRooms()
        {
            var rooms = new List<Room>();
            int roomId = 1;

            // Single Rooms (101-110)
            for (int i = 101; i <= 110; i++)
            {
                rooms.Add(new Room
                {
                    RoomID = roomId++,
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Single room with city view",
                    RoomMaxCapacity = 1,
                    RoomStatus = 1,
                    RoomPricePerDate = 50.00m,
                    RoomTypeID = 1
                });
            }

            // Twin Rooms (201-210)
            for (int i = 201; i <= 210; i++)
            {
                rooms.Add(new Room
                {
                    RoomID = roomId++,
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Twin room with garden view",
                    RoomMaxCapacity = 2,
                    RoomStatus = 1,
                    RoomPricePerDate = 80.00m,
                    RoomTypeID = 2
                });
            }

            // Studio Rooms (301-305)
            for (int i = 301; i <= 305; i++)
            {
                rooms.Add(new Room
                {
                    RoomID = roomId++,
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Studio room with kitchenette",
                    RoomMaxCapacity = 2,
                    RoomStatus = 1,
                    RoomPricePerDate = 120.00m,
                    RoomTypeID = 3
                });
            }

            // Deluxe Rooms (401-405)
            for (int i = 401; i <= 405; i++)
            {
                rooms.Add(new Room
                {
                    RoomID = roomId++,
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Deluxe room with premium amenities",
                    RoomMaxCapacity = 2,
                    RoomStatus = 1,
                    RoomPricePerDate = 150.00m,
                    RoomTypeID = 4
                });
            }

            // Suites (501-503)
            for (int i = 501; i <= 503; i++)
            {
                rooms.Add(new Room
                {
                    RoomID = roomId++,
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Suite with separate living area",
                    RoomMaxCapacity = 4,
                    RoomStatus = 1,
                    RoomPricePerDate = 250.00m,
                    RoomTypeID = 5
                });
            }

            // President Suite (601)
            rooms.Add(new Room
            {
                RoomID = roomId++,
                RoomNumber = "601",
                RoomDescription = "President Suite - Ultimate luxury",
                RoomMaxCapacity = 6,
                RoomStatus = 1,
                RoomPricePerDate = 500.00m,
                RoomTypeID = 6
            });

            return rooms;
        }

        private List<Booking> GetDefaultBookings()
        {
            return new List<Booking>
            {
                new Booking
                {
                    BookingID = 1,
                    CustomerID = 2,
                    RoomID = 1,
                    CheckInDate = DateTime.Now.AddDays(-5),
                    CheckOutDate = DateTime.Now.AddDays(-2),
                    TotalAmount = 150.00m,
                    BookingStatus = "Completed",
                    BookingDate = DateTime.Now.AddDays(-10)
                },
                new Booking
                {
                    BookingID = 2,
                    CustomerID = 3,
                    RoomID = 2,
                    CheckInDate = DateTime.Now.AddDays(2),
                    CheckOutDate = DateTime.Now.AddDays(5),
                    TotalAmount = 240.00m,
                    BookingStatus = "Confirmed",
                    BookingDate = DateTime.Now.AddDays(-3)
                }
            };
        }
    }
}

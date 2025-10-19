using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using System.Linq.Expressions;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private static RoomRepository? _instance;
        private static readonly object _lock = new object();
        private List<Room> _rooms;
        private int _nextId = 1;

        private RoomRepository()
        {
            _rooms = new List<Room>();
            InitializeDefaultData();
        }

        public static RoomRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new RoomRepository();
                        }
                    }
                }
                return _instance;
            }
        }

        private void InitializeDefaultData()
        {
            var roomTypes = RoomTypeRepository.Instance.GetAll();
            
            // Single Rooms (101-110)
            for (int i = 101; i <= 110; i++)
            {
                Add(new Room
                {
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Single room with city view",
                    RoomMaxCapacity = 1,
                    RoomStatus = 1,
                    RoomPricePerDate = 50.00m,
                    RoomTypeID = roomTypes.First(rt => rt.RoomTypeName == "Single Room").RoomTypeID
                });
            }

            // Twin Rooms (201-210)
            for (int i = 201; i <= 210; i++)
            {
                Add(new Room
                {
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Twin room with garden view",
                    RoomMaxCapacity = 2,
                    RoomStatus = 1,
                    RoomPricePerDate = 80.00m,
                    RoomTypeID = roomTypes.First(rt => rt.RoomTypeName == "Twin Room").RoomTypeID
                });
            }

            // Studio Rooms (301-305)
            for (int i = 301; i <= 305; i++)
            {
                Add(new Room
                {
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Studio room with kitchenette",
                    RoomMaxCapacity = 2,
                    RoomStatus = 1,
                    RoomPricePerDate = 120.00m,
                    RoomTypeID = roomTypes.First(rt => rt.RoomTypeName == "Studio Room").RoomTypeID
                });
            }

            // Deluxe Rooms (401-405)
            for (int i = 401; i <= 405; i++)
            {
                Add(new Room
                {
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Deluxe room with premium amenities",
                    RoomMaxCapacity = 2,
                    RoomStatus = 1,
                    RoomPricePerDate = 150.00m,
                    RoomTypeID = roomTypes.First(rt => rt.RoomTypeName == "Deluxe Room").RoomTypeID
                });
            }

            // Suites (501-503)
            for (int i = 501; i <= 503; i++)
            {
                Add(new Room
                {
                    RoomNumber = i.ToString(),
                    RoomDescription = $"Suite with separate living area",
                    RoomMaxCapacity = 4,
                    RoomStatus = 1,
                    RoomPricePerDate = 250.00m,
                    RoomTypeID = roomTypes.First(rt => rt.RoomTypeName == "Suite").RoomTypeID
                });
            }

            // President Suite (601)
            Add(new Room
            {
                RoomNumber = "601",
                RoomDescription = "President Suite - Ultimate luxury",
                RoomMaxCapacity = 6,
                RoomStatus = 1,
                RoomPricePerDate = 500.00m,
                RoomTypeID = roomTypes.First(rt => rt.RoomTypeName == "President Suite").RoomTypeID
            });
        }

        public List<Room> GetAll()
        {
            return _rooms.Where(r => r.RoomStatus == 1).ToList();
        }

        public Room? GetById(int id)
        {
            return _rooms.FirstOrDefault(r => r.RoomID == id && r.RoomStatus == 1);
        }

        public List<Room> Search(Expression<Func<Room, bool>> predicate)
        {
            return _rooms.Where(r => r.RoomStatus == 1).AsQueryable().Where(predicate).ToList();
        }

        public void Add(Room room)
        {
            room.RoomID = _nextId++;
            _rooms.Add(room);
        }

        public void Update(Room room)
        {
            var existingRoom = _rooms.FirstOrDefault(r => r.RoomID == room.RoomID);
            if (existingRoom != null)
            {
                var index = _rooms.IndexOf(existingRoom);
                _rooms[index] = room;
            }
        }

        public void Delete(int id)
        {
            var room = _rooms.FirstOrDefault(r => r.RoomID == id);
            if (room != null)
            {
                room.RoomStatus = 2; // Soft delete
            }
        }

        public bool Exists(int id)
        {
            return _rooms.Any(r => r.RoomID == id && r.RoomStatus == 1);
        }
    }
}

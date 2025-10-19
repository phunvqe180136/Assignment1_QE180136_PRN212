using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Services;
using System.Linq.Expressions;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        private static RoomTypeRepository? _instance;
        private static readonly object _lock = new object();
        private List<RoomType> _roomTypes;
        private readonly JsonDataService _jsonDataService;
        private int _nextId = 1;

        private RoomTypeRepository()
        {
            _jsonDataService = new JsonDataService();
            _roomTypes = _jsonDataService.LoadRoomTypes();
            
            // Initialize _nextId based on existing data
            if (_roomTypes.Any())
            {
                _nextId = _roomTypes.Max(rt => rt.RoomTypeID) + 1;
            }
        }

        public static RoomTypeRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new RoomTypeRepository();
                        }
                    }
                }
                return _instance;
            }
        }

        private void InitializeDefaultData()
        {
            Add(new RoomType
            {
                RoomTypeName = "Single Room",
                TypeDescription = "A room with one single bed",
                TypeNote = "Perfect for solo travelers"
            });

            Add(new RoomType
            {
                RoomTypeName = "Twin Room",
                TypeDescription = "A room with two single beds",
                TypeNote = "Ideal for friends or business travelers"
            });

            Add(new RoomType
            {
                RoomTypeName = "Studio Room",
                TypeDescription = "A room with a small kitchenette",
                TypeNote = "Great for extended stays"
            });

            Add(new RoomType
            {
                RoomTypeName = "Deluxe Room",
                TypeDescription = "A spacious room with premium amenities",
                TypeNote = "Enhanced comfort and luxury"
            });

            Add(new RoomType
            {
                RoomTypeName = "Suite",
                TypeDescription = "A large room with separate living area",
                TypeNote = "Premium accommodation"
            });

            Add(new RoomType
            {
                RoomTypeName = "President Suite",
                TypeDescription = "The most luxurious room in the hotel",
                TypeNote = "Ultimate luxury experience"
            });

            Add(new RoomType
            {
                RoomTypeName = "Connecting Room",
                TypeDescription = "Two rooms connected by a door",
                TypeNote = "Perfect for families"
            });
        }

        public List<RoomType> GetAll()
        {
            return _roomTypes.ToList();
        }

        public RoomType? GetById(int id)
        {
            return _roomTypes.FirstOrDefault(rt => rt.RoomTypeID == id);
        }

        public List<RoomType> Search(Expression<Func<RoomType, bool>> predicate)
        {
            return _roomTypes.AsQueryable().Where(predicate).ToList();
        }

        public void Add(RoomType roomType)
        {
            roomType.RoomTypeID = _nextId++;
            _roomTypes.Add(roomType);
            _jsonDataService.SaveRoomTypes(_roomTypes);
        }

        public void Update(RoomType roomType)
        {
            var existingRoomType = _roomTypes.FirstOrDefault(rt => rt.RoomTypeID == roomType.RoomTypeID);
            if (existingRoomType != null)
            {
                var index = _roomTypes.IndexOf(existingRoomType);
                _roomTypes[index] = roomType;
                _jsonDataService.SaveRoomTypes(_roomTypes);
            }
        }

        public void Delete(int id)
        {
            var roomType = _roomTypes.FirstOrDefault(rt => rt.RoomTypeID == id);
            if (roomType != null)
            {
                _roomTypes.Remove(roomType);
                _jsonDataService.SaveRoomTypes(_roomTypes);
            }
        }

        public bool Exists(int id)
        {
            return _roomTypes.Any(rt => rt.RoomTypeID == id);
        }
    }
}

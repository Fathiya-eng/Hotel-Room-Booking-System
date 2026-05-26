namespace Hotel_Room_Booking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Room> rooms = new List<Room>
            {
                new Room { Id = 1, RoomNumber = "101", Type = "Single", PricePerNight = 500, IsBooked = false, Floor = 1 },

                new Room { Id = 2, RoomNumber = "102", Type = "Double", PricePerNight = 800, IsBooked = true, Floor = 1 },

                new Room { Id = 3, RoomNumber = "201", Type = "Suite", PricePerNight = 1500, IsBooked = false, Floor = 2 },

                new Room { Id = 4, RoomNumber = "202", Type = "Single", PricePerNight = 550, IsBooked = true, Floor = 2 },

                new Room { Id = 5, RoomNumber = "301", Type = "Double", PricePerNight = 900, IsBooked = false, Floor = 3 },

                new Room { Id = 6, RoomNumber = "302", Type = "Suite", PricePerNight = 1700, IsBooked = true, Floor = 3 },

                new Room { Id = 7, RoomNumber = "401", Type = "Single", PricePerNight = 600, IsBooked = false, Floor = 4 },

                new Room { Id = 8, RoomNumber = "402", Type = "Double", PricePerNight = 950, IsBooked = false, Floor = 4 }
            };



            //=========================================================
            // Get all available rooms
            //=========================================================

            var AvailableRooms = rooms.Where(x => x.IsBooked == false).ToList();

            Console.WriteLine("========== Available Rooms ==========");

            foreach (var room in AvailableRooms)
            {
                Console.WriteLine(room.RoomNumber);
            }


            //=========================================================
            // Display only room numbers
            //=========================================================

            var RoomNumbers = rooms.Select(x => x.RoomNumber).ToList();

            Console.WriteLine("\n========== Room Numbers ==========");

            foreach (var room in RoomNumbers)
            {
                Console.WriteLine(room);
            }


            //=========================================================
            // Get the first available suite room
            //=========================================================

            var FirstSuiteRoom = rooms.FirstOrDefault(x =>x.Type == "Suite" && x.IsBooked == false);

            Console.WriteLine("\n========== First Available Suite ==========");

            Console.WriteLine($"{FirstSuiteRoom.RoomNumber} | {FirstSuiteRoom.Type}");


            //=========================================================
            // Sort rooms by price
            //=========================================================

            var SortedRooms = rooms.OrderBy(x => x.PricePerNight).ToList();

            Console.WriteLine("\n========== Sorted By Price ==========");

            foreach (var room in SortedRooms)
            {
                Console.WriteLine($"{room.RoomNumber} | {room.PricePerNight}");
            }


            //=========================================================
            // Count booked rooms
            //=========================================================

            var BookedRoomsCount = rooms.Count(x => x.IsBooked == true);

            Console.WriteLine($"\nBooked Rooms Count : {BookedRoomsCount}");


            //=========================================================
            // Calculate average room price
            //=========================================================

            var AveragePrice = rooms.Average(x => x.PricePerNight);

            Console.WriteLine($"\nAverage Price : {AveragePrice}");


            //=========================================================
            // Get the most expensive room
            //=========================================================

            var MaxPrice = rooms.Max(x => x.PricePerNight);

            var MostExpensiveRoom = rooms.FirstOrDefault(x => x.PricePerNight == MaxPrice);

            Console.WriteLine("\n========== Most Expensive Room ==========");

            Console.WriteLine($"Room {MostExpensiveRoom.RoomNumber} - {MostExpensiveRoom.Type}");



            //=========================================================
            // BONUS TASKS
            //=========================================================


           // // Display rooms on specific floor
           //var FloorRooms = rooms.Where(x => x.Floor == 2).ToList();

           // foreach (var room in FloorRooms)
           // {
           //     Console.WriteLine(room.RoomNumber);
           // }


           // // Search rooms by type
           // var SearchRooms = rooms.Where(x => x.Type == "Single").ToList();

           // foreach (var room in SearchRooms)
           // {
           //     Console.WriteLine(room.RoomNumber);
           // }


           // // Group rooms by type
           // var GroupRooms = rooms.GroupBy(x => x.Type);

           // foreach (var group in GroupRooms)
           // {
           //     Console.WriteLine($"\nType : {group.Key}");

           //     foreach (var room in group)
           //     {
           //         Console.WriteLine(room.RoomNumber);
           //     }
           // }


           // // Available rooms sorted by price
           //var AvailableSortedRooms = rooms.Where(x => x.IsBooked == false).OrderBy(x => x.PricePerNight).ToList();

           // foreach (var room in AvailableSortedRooms)
           // {
           //     Console.WriteLine($"{room.RoomNumber} | {room.PricePerNight}");
           // }


           // // Find cheapest room
           //var CheapestRoom = rooms.OrderBy(x => x.PricePerNight).FirstOrDefault();

           // Console.WriteLine($"{CheapestRoom.RoomNumber} | {CheapestRoom.PricePerNight}");


           // // Find all rooms with price > 1000
           // var ExpensiveRooms = rooms.Where(x => x.PricePerNight > 1000).ToList();

           // foreach (var room in ExpensiveRooms)
           // {
           //     Console.WriteLine($"{room.RoomNumber} | {room.PricePerNight}");
           // }
        }
    }
}

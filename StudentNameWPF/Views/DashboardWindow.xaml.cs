using System.Windows;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;
using System.Collections.ObjectModel;

namespace StudentNameWPF.Views
{
    public partial class DashboardWindow : Window
    {
        private readonly CustomerService _customerService;
        private readonly RoomService _roomService;
        private readonly BookingService _bookingService;

        public DashboardWindow()
        {
            InitializeComponent();
            
            _customerService = new CustomerService();
            _roomService = new RoomService();
            _bookingService = new BookingService();
            
            LoadDashboardData();
            SetupRecentActivities();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Load statistics
                var customers = _customerService.GetAllCustomers();
                var rooms = _roomService.GetAllRooms();
                var bookings = _bookingService.GetAllBookings();
                
                // Update statistics cards
                TotalCustomersText.Text = customers.Count.ToString();
                TotalRoomsText.Text = rooms.Count.ToString();
                ActiveBookingsText.Text = bookings.Count(b => b.BookingStatus == "Confirmed" || b.BookingStatus == "Active").ToString();
                
                // Calculate monthly revenue
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var monthlyRevenue = bookings
                    .Where(b => b.BookingDate.Month == currentMonth && b.BookingDate.Year == currentYear)
                    .Sum(b => b.TotalAmount);
                MonthlyRevenueText.Text = monthlyRevenue.ToString("C");
                
                // Calculate occupancy rate
                var totalRooms = rooms.Count;
                var occupiedRooms = bookings.Count(b => 
                    b.BookingStatus == "Confirmed" && 
                    b.CheckInDate <= DateTime.Now && 
                    b.CheckOutDate >= DateTime.Now);
                var occupancyRate = totalRooms > 0 ? (double)occupiedRooms / totalRooms * 100 : 0;
                OccupancyRateText.Text = $"{occupancyRate:F1}%";
                
                // Calculate booking trend (simplified)
                var lastMonthBookings = bookings.Count(b => 
                    b.BookingDate.Month == currentMonth - 1 && b.BookingDate.Year == currentYear);
                var thisMonthBookings = bookings.Count(b => 
                    b.BookingDate.Month == currentMonth && b.BookingDate.Year == currentYear);
                var trend = lastMonthBookings > 0 ? 
                    ((double)(thisMonthBookings - lastMonthBookings) / lastMonthBookings * 100) : 0;
                TrendText.Text = trend >= 0 ? $"+{trend:F1}%" : $"{trend:F1}%";
                
                // Update last updated time
                LastUpdatedText.Text = DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetupRecentActivities()
        {
            var activities = new ObservableCollection<ActivityItem>
            {
                new ActivityItem 
                { 
                    Time = DateTime.Now.AddMinutes(-5).ToString("HH:mm"), 
                    Activity = "New customer registered", 
                    User = "System", 
                    Status = "Success" 
                },
                new ActivityItem 
                { 
                    Time = DateTime.Now.AddMinutes(-15).ToString("HH:mm"), 
                    Activity = "Room booking created", 
                    User = "Admin", 
                    Status = "Success" 
                },
                new ActivityItem 
                { 
                    Time = DateTime.Now.AddMinutes(-30).ToString("HH:mm"), 
                    Activity = "Customer profile updated", 
                    User = "Admin", 
                    Status = "Success" 
                },
                new ActivityItem 
                { 
                    Time = DateTime.Now.AddHours(-1).ToString("HH:mm"), 
                    Activity = "Room status changed", 
                    User = "Admin", 
                    Status = "Success" 
                },
                new ActivityItem 
                { 
                    Time = DateTime.Now.AddHours(-2).ToString("HH:mm"), 
                    Activity = "Report generated", 
                    User = "Admin", 
                    Status = "Success" 
                }
            };
            
            RecentActivitiesGrid.ItemsSource = activities;
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboardData();
            MessageBox.Show("Dashboard data refreshed successfully!", "Refresh", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public class ActivityItem
    {
        public string Time { get; set; } = string.Empty;
        public string Activity { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}

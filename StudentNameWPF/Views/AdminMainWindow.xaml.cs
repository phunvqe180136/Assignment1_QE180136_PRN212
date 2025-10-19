using System.Windows;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.Business.Services;
using System.Windows.Controls;
using System.Linq;
using StudentNameWPF.ViewModels;

namespace StudentNameWPF.Views
{
    public partial class AdminMainWindow : Window
    {
        private readonly CustomerManagementViewModel _customerViewModel;
        private readonly RoomManagementViewModel _roomViewModel;
        private readonly BookingService _bookingService;

        public AdminMainWindow()
        {
            InitializeComponent();
            
            _customerViewModel = new CustomerManagementViewModel();
            _roomViewModel = new RoomManagementViewModel();
            _bookingService = new BookingService();
            
            LoadCurrentUser();
            SetupEventHandlers();
            LoadCustomerData();
            LoadRoomData();
        }

        private void SetupEventHandlers()
        {
            // Customer Management Events
            AddCustomerButton.Click += (s, e) => _customerViewModel.AddCommand.Execute(null);
            EditCustomerButton.Click += (s, e) => _customerViewModel.EditCommand.Execute(null);
            DeleteCustomerButton.Click += (s, e) => _customerViewModel.DeleteCommand.Execute(null);
            CustomerSearchButton.Click += (s, e) => 
            {
                _customerViewModel.SearchTerm = CustomerSearchBox.Text;
                _customerViewModel.SearchCommand.Execute(null);
            };
            CustomerRefreshButton.Click += (s, e) => _customerViewModel.RefreshCommand.Execute(null);
            
            // Room Management Events
            AddRoomButton.Click += (s, e) => _roomViewModel.AddCommand.Execute(null);
            EditRoomButton.Click += (s, e) => _roomViewModel.EditCommand.Execute(null);
            DeleteRoomButton.Click += (s, e) => _roomViewModel.DeleteCommand.Execute(null);
            RoomSearchButton.Click += (s, e) => 
            {
                _roomViewModel.SearchTerm = RoomSearchBox.Text;
                _roomViewModel.SearchCommand.Execute(null);
            };
            RoomRefreshButton.Click += (s, e) => _roomViewModel.RefreshCommand.Execute(null);
            FilterByTypeButton.Click += (s, e) => _roomViewModel.FilterByTypeCommand.Execute(null);
        }

        private void LoadCustomerData()
        {
            try
            {
                CustomerDataGrid.ItemsSource = _customerViewModel.Customers;
                CustomerStatusMessage.Text = $"Loaded {_customerViewModel.Customers.Count} customers";
            }
            catch (Exception ex)
            {
                CustomerStatusMessage.Text = $"Error loading customers: {ex.Message}";
            }
        }

        private void LoadRoomData()
        {
            try
            {
                RoomDataGrid.ItemsSource = _roomViewModel.Rooms;
                RoomTypeFilter.ItemsSource = _roomViewModel.RoomTypes;
                RoomStatusMessage.Text = $"Loaded {_roomViewModel.Rooms.Count} rooms";
            }
            catch (Exception ex)
            {
                RoomStatusMessage.Text = $"Error loading rooms: {ex.Message}";
            }
        }

        private void LoadCurrentUser()
        {
            if (Application.Current.Properties["CurrentUser"] is Customer currentUser)
            {
                var welcomeText = this.FindName("WelcomeText") as System.Windows.Controls.TextBlock;
                if (welcomeText != null)
                {
                    welcomeText.Text = currentUser.CustomerFullName;
                }
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Properties["CurrentUser"] = null;
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var startDate = StartDatePicker.SelectedDate ?? DateTime.Today.AddDays(-30);
                var endDate = EndDatePicker.SelectedDate ?? DateTime.Today;
                
                var bookings = _bookingService.GetBookingsByDateRange(startDate, endDate);
                
                ReportDataGrid.ItemsSource = bookings.Select(b => new
                {
                    BookingID = b.BookingID,
                    CustomerName = b.Customer?.CustomerFullName ?? "Unknown",
                    RoomNumber = b.Room?.RoomNumber ?? "Unknown",
                    CheckInDate = b.CheckInDate.ToString("yyyy-MM-dd"),
                    CheckOutDate = b.CheckOutDate.ToString("yyyy-MM-dd"),
                    TotalAmount = b.TotalAmount.ToString("C"),
                    Status = b.BookingStatus,
                    BookingDate = b.BookingDate.ToString("yyyy-MM-dd")
                }).ToList();
                
                MessageBox.Show($"Report generated for {bookings.Count} bookings from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}", 
                    "Report Generated", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

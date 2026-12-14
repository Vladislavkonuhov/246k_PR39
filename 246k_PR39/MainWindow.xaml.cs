using _246k_PR39.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _246k_PR39
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private static readonly HttpClient
        client = new()
        {
            BaseAddress = new Uri("http://172.16.0.13:5000/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        public MainWindow()
        {
            InitializeComponent();
            client.DefaultRequestHeaders.Add("X-Student-Id", "student10");

            LoadAll();
        }


        // Относительный маршрут
        // api/games

        async Task LoadAll()
        {
            var result = await client.
            GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment");

            // Проверка успешности запроса
            if (result.Success == false)
            {
                MessageBox.Show(result.Message);
                return;
            }

            tableEq.ItemsSource = result.Data;

            FooterText.Text = $"Получено записей: {result.Data.Count}";

            var r_cat = await client.
                GetFromJsonAsync<ApiResponse<List<string>>>("api/categories");

            ListCat.ItemsSource = r_cat.Data;
        }

        async private void GetAll_Click(object sender, RoutedEventArgs e)
        {
            LoadAll();
        }

        async void GetFree_Click(object sender, RoutedEventArgs e)
        {


            var result = await client.
            GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment/available");

            // Проверка успешности запроса
            if (result.Success == false)
            {
                MessageBox.Show(result.Message);
                return;
            }

            tableEq.ItemsSource = result.Data;

            FooterText.Text = $"Получено записей: {result.Data.Count}";

        }
        async void GetRented_Click(object sender, RoutedEventArgs e)
        {


            var result = await client.
            GetFromJsonAsync<ApiResponse<List<Equipment>>>("api/equipment/rented");

            // Проверка успешности запроса
            if (result.Success == false)
            {
                MessageBox.Show(result.Message);
                return;
            }

            tableEq.ItemsSource = result.Data;
            FooterText.Text = $"Получено записей: {result.Data.Count}";
        }

       async private void FilterCat_Click(object sender, RoutedEventArgs e) 
        {
            string cat = ListCat.SelectedItem.ToString();

            var result = await client.
           GetFromJsonAsync<ApiResponse<List<Equipment>>>($"api/equipment/search?category={cat}");

            tableEq.ItemsSource = result.Data;
            FooterText.Text = $"Получено записей: {result.Data.Count}";
        }


        async private void FilterPrice_Click(object sender, RoutedEventArgs e) 
        {
            int price = Convert.ToInt32(TxtPrice.Text);

            var result = await client.
           GetFromJsonAsync<ApiResponse<List<Equipment>>>($"api/equipment/filter?maxPrice={price}");

            tableEq.ItemsSource = result.Data;
            FooterText.Text = $"Получено записей: {result.Data.Count}";
        }

        async private void About_Click(object sender, RoutedEventArgs e)
        {
            if (tableEq.SelectedItem is Equipment eq)
            {
                var result = await client.
                    GetFromJsonAsync<ApiResponse<Equipment>>($"api/equipment/{eq.Id}");

                MessageBox.Show($"{result.Data.Title}\n" + $"{result.Data.Description}");
            }
        }
    }
}
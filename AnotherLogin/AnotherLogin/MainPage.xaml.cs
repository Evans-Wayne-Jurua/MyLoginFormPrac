using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace AnotherLogin
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = UserPasswordBox.Password;
            string connectionString = "Data Source=DESKTOP-BMA8DCK;Initial Catalog=FROGUSER;User ID=sa;Password=Data;Encrypt=False";

            using (SqlConnection connectMyDB = new SqlConnection(connectionString))
            {
                connectMyDB.Open();

                string query = "SELECT COUNT(*) FROM FROGPEOPLE WHERE Username=@user AND password=@pass";

                SqlCommand useThis = new SqlCommand(query, connectMyDB);
                useThis.Parameters.AddWithValue("@user", username);
                useThis.Parameters.AddWithValue("@pass", password);

                int result = (int)useThis.ExecuteScalar();

                if(result > 0)
                {
                    ContentDialog success = new ContentDialog {
                        Title="Login Successful",
                        Content="Welcome Back, "+ username,
                        CloseButtonText="OKAY"
                    };
                    _ = success.ShowAsync();
                }
                else
                {
                    ContentDialog unsuccessful = new ContentDialog
                    {
                        Title = "Login failed",
                        Content = "Username or Password or Username and Password Invalid",
                        CloseButtonText = "CLOSE"
                    };
                    _ = unsuccessful.ShowAsync();
                }


               
            };
        }
    }
}

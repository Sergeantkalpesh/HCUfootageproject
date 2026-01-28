using HCU.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace HCU
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CameraManager _cameraManager = new CameraManager();
        private Camera _currentCamera;

        public MainWindow()
        {
            InitializeComponent();
            cmbSdk.SelectedIndex = 0;
            cmbChannel.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            CameraType type = (CameraType)Enum.Parse(typeof(CameraType),(cmbSdk.SelectedItem as ComboBoxItem).Content.ToString(),true);
            _currentCamera = new Camera
            {
                Name = "Camera1",
                IP = txtIp.Text,
                Port = int.Parse(txtPort.Text),
                Username = txtUser.Text,
                Password = txtPwd.Password,
                Channel = int.Parse((cmbChannel.SelectedItem as ComboBoxItem).Content.ToString()),
                Type = type
            };

            _cameraManager.AddCamera(_currentCamera);
            Log("Camera added & SDK initialized");
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCamera == null)
            {
                Log("Login first");
                return;
            }

            bool ok = _cameraManager.StartCamera(_currentCamera, videoHost);
            Log(ok ? "Preview started" : "Preview failed");
        }

        private void btnCapture_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCamera == null)
            {
                Log("Login & Play first");
                return;
            }

            string folder = @"D:\Capture";
            Directory.CreateDirectory(folder);

            string file = Path.Combine(
                folder,
                $"{_currentCamera.Type}_{_currentCamera.IP}_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");

            bool ok = _cameraManager.Capture(_currentCamera, file);
            Log(ok ? $"Snapshot saved: {file}" : "Snapshot failed");
        }


        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCamera != null)
            {
                _cameraManager.RemoveCamera(_currentCamera);
                _currentCamera = null;
                Log("Logged out");
            }
        }

        private void Log(string msg)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
            txtLog.ScrollToEnd();
        }

        
    }
}

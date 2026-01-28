using System;
using System.Windows.Forms;

namespace HCU.Core
{
    public interface ICameraSdk
    {
        bool Init();

        bool Login( string ip, int port, string username, string password);

        bool StartRealPlay( int channel, IntPtr playHandle);

        void StopRealPlay();

        void Logout();

        void Cleanup();

        bool CaptureSnapshot(string savePath);
    }
    public enum CameraType
    {
        Hikvision,
        Uniview,
        Cpplus
    }

    public class Camera
    {
        public string Name { get; set;}
        public string IP { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int Channel { get; set; }
        public CameraType Type { get; set; }
        public ICameraSdk Sdk { get; set; }
    }

}

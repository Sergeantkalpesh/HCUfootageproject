using HCU.Core;
using NetSDKCS;
using System;
using System.Net;

namespace HCU.sdk.cpplus
{
    public class cpplusSdk : ICameraSdk
    {
        private IntPtr _loginId = IntPtr.Zero;
        private IntPtr _realPlayId = IntPtr.Zero;

        public bool Init()
        {
            return NETClient.Init(null, IntPtr.Zero, null);
        }

        public bool Login(string ip, int port, string username, string password)
        {
            NET_DEVICEINFO_Ex info = new NET_DEVICEINFO_Ex();
            _loginId = NETClient.LoginWithHighLevelSecurity(
                ip,
                (ushort)port,
                username,
                password,
                EM_LOGIN_SPAC_CAP_TYPE.TCP,
                IntPtr.Zero,
                ref info
            );

            return _loginId != IntPtr.Zero;
        }

        public bool StartRealPlay(int channel, IntPtr playHandle)
        {
            if (_loginId == IntPtr.Zero) return false;

            _realPlayId = NETClient.RealPlay(
                _loginId,
                channel - 1, // CPPLUS 0
                playHandle,
                EM_RealPlayType.EM_A_RType_Realplay
            );

            return _realPlayId != IntPtr.Zero;
        }

        public bool CaptureSnapshot(string savePath)
        {
            if (_realPlayId == IntPtr.Zero)
                return false;

            bool ret = NETClient.CapturePicture(
                _realPlayId,
                savePath,
                EM_NET_CAPTURE_FORMATS.JPEG
            );

            return ret;
        }


        public void StopRealPlay()
        {
            if (_realPlayId != IntPtr.Zero)
            {
                NETClient.StopRealPlay(_realPlayId);
                _realPlayId = IntPtr.Zero;
            }
        }

        public void Logout()
        {
            if (_loginId != IntPtr.Zero)
            {
                NETClient.Logout(_loginId);
                _loginId = IntPtr.Zero;
            }
        }

        public void Cleanup()
        {
            NETClient.Cleanup();
        }
    }
}

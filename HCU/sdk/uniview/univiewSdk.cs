using HCU.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UniviewSDK.NETSDKHelper;

namespace HCU.sdk.uniview
{
    public class univiewSdk : ICameraSdk
    {
        private IntPtr _loginHandle = IntPtr.Zero;
        private IntPtr _realPlayHandle = IntPtr.Zero;

        public bool Init()
        {
            int ret = NETDEVSDK.NETDEV_Init();
            return ret == NETDEVSDK.TRUE;
        }

        public bool Login(string ip, int port, string username, string password)
        {
            NETDEV_DEVICE_LOGIN_INFO_S loginInfo = new NETDEV_DEVICE_LOGIN_INFO_S
            {
                szIPAddr = ip,
                dwPort = port,
                szUserName = username,
                szPassword = password,
                dwLoginProto = (int)NETDEV_LOGIN_PROTO_E.NETDEV_LOGIN_PROTO_ONVIF
            };

            NETDEV_SELOG_INFO_S seLogInfo = new NETDEV_SELOG_INFO_S();

            _loginHandle = NETDEVSDK.NETDEV_Login_V30(ref loginInfo, ref seLogInfo);

            return _loginHandle != IntPtr.Zero;
        }

        public bool StartRealPlay(int channel, IntPtr playHandle)
        {
            if (_loginHandle == IntPtr.Zero || playHandle == IntPtr.Zero)
                return false;

            NETDEV_PREVIEWINFO_S previewInfo = new NETDEV_PREVIEWINFO_S
            {
                dwChannelID = channel,
                dwStreamType = (int)NETDEV_LIVE_STREAM_INDEX_E.NETDEV_LIVE_STREAM_INDEX_MAIN,
                dwLinkMode = (int)NETDEV_PROTOCAL_E.NETDEV_TRANSPROTOCAL_RTPTCP,
                hPlayWnd = playHandle
            };

            _realPlayHandle = NETDEVSDK.NETDEV_RealPlay(
                _loginHandle,
                ref previewInfo,
                IntPtr.Zero,
                IntPtr.Zero);

            return _realPlayHandle != IntPtr.Zero;
        }

        public bool CaptureSnapshot(string savePath)
        {
            if (_realPlayHandle == IntPtr.Zero)
                return false;

            byte[] pathBuffer = new byte[NETDEVSDK.NETDEV_LEN_260];
            byte[] tmp = Encoding.UTF8.GetBytes(savePath);
            Array.Copy(tmp, pathBuffer, tmp.Length);

            int ret = NETDEVSDK.NETDEV_CapturePicture(
                _realPlayHandle,
                pathBuffer,
                (int)NETDEV_PICTURE_FORMAT_E.NETDEV_PICTURE_JPG
            );

            return ret == NETDEVSDK.TRUE;
        }


        public void StopRealPlay()
        {
            if (_realPlayHandle != IntPtr.Zero)
            {
                NETDEVSDK.NETDEV_StopRealPlay(_realPlayHandle);
                _realPlayHandle = IntPtr.Zero;
            }
        }

        public void Logout()
        {
            if (_loginHandle != IntPtr.Zero)
            {
                NETDEVSDK.NETDEV_Logout(_loginHandle);
                _loginHandle = IntPtr.Zero;
            }
        }

        public void Cleanup()
        {
            StopRealPlay();
            Logout();
            NETDEVSDK.NETDEV_Cleanup();
        }
    }
}
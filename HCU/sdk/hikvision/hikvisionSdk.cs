using HCU.Core;
using HikvisionAndCpplus;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using static HikvisionAndCpplus.CHCNetSDK;

namespace HCU.sdk.hikvision
{
    public class hikvisionSdk : ICameraSdk
    {
        private static bool _sdkInitialized = false;

        private int _userId = -1;
        private int _realHandle = -1;
        private int _currentChannel = -1;
        private REALDATACALLBACK _realDataCallback;
        private PlayCtrl.DECCBFUN m_fDisplayFun = null;
        private string str;
        private uint iLastErr = 0;

        public delegate void MyDebugInfo(string str);
        private IntPtr m_ptrRealHandle;

        private CHCNetSDK.REALDATACALLBACK RealData = null;
        private Int32 m_lPort = -1;


        private NET_DVR_DEVICEINFO_V30 _deviceInfo;

        public bool Init()
        {
            if (!_sdkInitialized)
            {
                _sdkInitialized = NET_DVR_Init();
                if (_sdkInitialized)
                {
                    NET_DVR_SetLogToFile(3, @"C:\SdkLog\", true);
                }
            }
            return _sdkInitialized;
        }

        public bool Login(string ip, int port, string username, string password)
        {
            if (_userId >= 0)
                return true;

            _deviceInfo = new NET_DVR_DEVICEINFO_V30();

            _userId = NET_DVR_Login_V30(
                ip,
                (short)port,
                username,
                password,
                ref _deviceInfo
            );

            return _userId >= 0;
        }

        private void DecCallbackFUN(int nPort, IntPtr pBuf, int nSize, ref PlayCtrl.FRAME_INFO pFrameInfo, int nReserved1, int nReserved2)
        {
            
            if (pFrameInfo.nType == 3) //#define T_YV12	3
            {
                FileStream fs = null;
                BinaryWriter bw = null;
                try
                {
                    fs = new FileStream("DecodedVideo.yuv", FileMode.Append);
                    bw = new BinaryWriter(fs);
                    byte[] byteBuf = new byte[nSize];
                    Marshal.Copy(pBuf, byteBuf, 0, nSize);
                    bw.Write(byteBuf);
                    bw.Flush();
                }
                catch (System.Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.ToString());
                }
                finally
                {
                    bw.Close();
                    fs.Close();
                }
            }
        }

        public void RealDataCallBack(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        {
            try
            {
                
                //MyDebugInfo AlarmInfo = new MyDebugInfo(DebugInfo);
                switch (dwDataType)
                {
                    case CHCNetSDK.NET_DVR_SYSHEAD:     // sys head
                        if (dwBufSize > 0)
                        {
                            if (m_lPort >= 0)
                            {
                                return;
                            }

                            //Get the port to play
                            if (!PlayCtrl.PlayM4_GetPort(ref m_lPort))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_GetPort failed, error code= " + iLastErr;
                                Console.WriteLine(str);
                                break;
                            }

                            // Set the stream mode: real-time stream mode
                            if (!PlayCtrl.PlayM4_SetStreamOpenMode(m_lPort, PlayCtrl.STREAME_REALTIME))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "Set STREAME_REALTIME mode failed, error code= " + iLastErr;
                                Console.WriteLine(str);
                            }

                            //打开码流，送入头数据 Open stream
                            if (!PlayCtrl.PlayM4_OpenStream(m_lPort, pBuffer, dwBufSize, 2 * 1024 * 1024))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_OpenStream failed, error code= " + iLastErr;
                                Console.WriteLine(str);
                                break;
                            }


                            //Set the display buffer number
                            if (!PlayCtrl.PlayM4_SetDisplayBuf(m_lPort, 15))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_SetDisplayBuf failed, error code= " + iLastErr;
                                Console.WriteLine(str);
                            }

                            //Set the display mode
                            if (!PlayCtrl.PlayM4_SetOverlayMode(m_lPort, 0, 0/* COLORREF(0)*/)) //play off screen 
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_SetOverlayMode failed, error code= " + iLastErr;
                                Console.WriteLine(str);
                            }

                            //Set callback function of decoded data
                            m_fDisplayFun = new PlayCtrl.DECCBFUN(DecCallbackFUN);
                            if (!PlayCtrl.PlayM4_SetDecCallBackEx(m_lPort, m_fDisplayFun, IntPtr.Zero, 0))
                            {
                                Console.WriteLine("PlayM4_SetDisplayCallBack fail");
                            }

                            // Start to play                       
                            if (!PlayCtrl.PlayM4_Play(m_lPort, m_ptrRealHandle))
                            {
                                iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                str = "PlayM4_Play failed, error code= " + iLastErr;
                                Console.WriteLine(str);
                                break;
                            }
                        }
                        break;
                    case CHCNetSDK.NET_DVR_STREAMDATA:     // video stream data
                        if (dwBufSize > 0 && m_lPort != -1)
                        {
                            for (int i = 0; i < 999; i++)
                            {
                                //Input the stream data to decode
                                if (!PlayCtrl.PlayM4_InputData(m_lPort, pBuffer, dwBufSize))
                                {
                                    iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                    str = "PlayM4_InputData failed, error code= " + iLastErr;
                                    Thread.Sleep(2);
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        break;
                    default:
                        if (dwBufSize > 0 && m_lPort != -1)
                        {
                            // Input the other data
                            for (int i = 0; i < 999; i++)
                            {
                                if (!PlayCtrl.PlayM4_InputData(m_lPort, pBuffer, dwBufSize))
                                {
                                    iLastErr = PlayCtrl.PlayM4_GetLastError(m_lPort);
                                    str = "PlayM4_InputData failed, error code= " + iLastErr;
                                    Thread.Sleep(2);
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("An error occurred in the RealDataCallBack RealDataCallBack Error" + ex.Message);
            }

        }

        public bool StartRealPlay(int channel, IntPtr playHandle)
        {
            if (_userId < 0) return false;
            channel = 33;

            NET_DVR_PREVIEWINFO preview = new NET_DVR_PREVIEWINFO
            {
                hPlayWnd = IntPtr.Zero,  
                lChannel = channel,    
                dwStreamType = 0,
                dwLinkMode = 0,
                bBlocked = true,
                dwDisplayBufNum = 15    
            };

            m_ptrRealHandle = playHandle;
            RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);
            _realHandle = CHCNetSDK.NET_DVR_RealPlay_V40(
                _userId,
                ref preview,
                RealData,
                IntPtr.Zero
            );

            if (_realHandle < 0)
            {
                uint err = CHCNetSDK.NET_DVR_GetLastError();
                Console.WriteLine($"RealPlay failed, error={err}");
                return false;
            }

            return true;
        }

        public bool CaptureSnapshot(string savePath)
        {
                // Ensure login is valid
                if (_userId < 0)
                {
                    MessageBox.Show("Please login the device first!");
                }

                int lChannel = 33;

                CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
                lpJpegPara.wPicQuality = 2;
                lpJpegPara.wPicSize = 0;

                //string dvrIp = txtIp.Text.Trim();
                //string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                //string folderPath = @"D:\HikvisionIMG";
                //Directory.CreateDirectory(folderPath);
                //savePath = System.IO.Path.Combine(folderPath, $"{dvrIp}_{timestamp}.jpg");

                bool success = false;

                if (CHCNetSDK.NET_DVR_CaptureJPEGPicture(_userId, lChannel, ref lpJpegPara, savePath))
                {
                    str = $"NET_DVR_CaptureJPEGPicture succ! Saved file: {savePath}";
                    //DebugInfo(str);
                    success = true;
                }
                else
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = $"NET_DVR_CaptureJPEGPicture failed, error code= {iLastErr}. Trying fallback...";
                    //DebugInfo(str);
                }

                if (!success)
                {
                    uint iBuffSize = 400000;
                    byte[] byJpegPicBuffer = new byte[iBuffSize];
                    uint dwSizeReturned = 0;

                    if (CHCNetSDK.NET_DVR_CaptureJPEGPicture_NEW(_userId, lChannel, ref lpJpegPara, byJpegPicBuffer, iBuffSize, ref dwSizeReturned))
                    {
                        using (FileStream fs = new FileStream(savePath, FileMode.Create))
                        {
                            fs.Write(byJpegPicBuffer, 0, (int)dwSizeReturned);
                        }

                        str = $"NET_DVR_CaptureJPEGPicture_NEW succ! Saved file: {savePath}";
                        //DebugInfo(str);
                        success = true;
                    }
                    else
                    {
                        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                        str = $"NET_DVR_CaptureJPEGPicture_NEW failed, error code= {iLastErr}";
                        //DebugInfo(str);
                    }
                }

                if (!success)
                {
                    System.Windows.MessageBox.Show("Failed to capture JPEG picture using both methods.");
                }
            return true;
        }


        public void StopRealPlay()
        {
            if (_realHandle >= 0)
            {
                NET_DVR_StopRealPlay(_realHandle);
                _realHandle = -1;
            }
        }


        public void Logout()
        {
            StopRealPlay();

            if (_userId >= 0)
            {
                NET_DVR_Logout(_userId);
                _userId = -1;
            }
        }


        public void Cleanup()
        {
            // ❗ DO NOT CLEAN SDK HERE
            // Call NET_DVR_Cleanup only ON APPLICATION EXIT
        }
    }
}

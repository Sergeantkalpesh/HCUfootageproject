using HCU.Core;
using HCU.sdk.cpplus;
using HCU.sdk.hikvision;
using HCU.sdk.uniview;
using System;
using System.Collections.Generic;
using System.Windows.Forms.Integration;

public class CameraManager
{
    private List<Camera> _cameras = new List<Camera>();

    public void AddCamera(Camera camera)
    {
        switch (camera.Type)
        {
            case CameraType.Hikvision:
                camera.Sdk = new hikvisionSdk();
                break;
            case CameraType.Uniview:
                camera.Sdk = new univiewSdk();
                break;
            case CameraType.Cpplus:
                camera.Sdk = new cpplusSdk();
                break;
        }

        if (camera.Sdk.Init())
        {
            _cameras.Add(camera);
        }
    }

    public bool StartCamera(Camera camera, WindowsFormsHost host)
    {
        if (camera?.Sdk == null || host?.Child == null)
            return false;

        if (!camera.Sdk.Login(camera.IP, camera.Port, camera.Username, camera.Password))
            return false;

        host.Child.CreateControl(); // 🔥 CRITICAL
        IntPtr handle = host.Child.Handle;

        return camera.Sdk.StartRealPlay(camera.Channel, handle);
    }

    public void StopCamera(Camera camera)
    {
        camera.Sdk.StopRealPlay();
        camera.Sdk.Logout();
    }

    public void RemoveCamera(Camera camera)
    {
        StopCamera(camera);
        camera.Sdk.Cleanup();
        _cameras.Remove(camera);
    }

    public bool Capture(Camera camera, string savePath)
    {
        if (camera?.Sdk == null)
            return false;

        return camera.Sdk.CaptureSnapshot(savePath);
    }

}

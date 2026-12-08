/*
Read frame info from the Zivid camera.

The frame info consists of the version information for installed software at the time of capture,
information about the system that captured the frame, the time stamp of the capture, the capture
metrics, and whether any data was lost in transfer.
*/

using System;
using Zivid.NET;
using Zivid.NET.Calibration;
using Zivid.NET.CaptureAssistant;

class Program
{
    static int Main()
    {
        try
        {
            var zivid = new Zivid.NET.Application();

            Console.WriteLine("Connecting to camera");
            var camera = zivid.ConnectCamera();

            var settings = new Zivid.NET.Settings
            {
                Acquisitions = { new Zivid.NET.Settings.Acquisition { } },
                Color = new Zivid.NET.Settings2D { Acquisitions = { new Zivid.NET.Settings2D.Acquisition { } } }
            };

            using (var frame = camera.Capture2D3D(settings))
            {

                var frameInfo = frame.Info;

                Console.WriteLine("The version information for installed software at the time of image capture:");
                Console.WriteLine(frameInfo.SoftwareVersion);

                Console.WriteLine("Information about the system that captured this frame:");
                Console.WriteLine(frameInfo.SystemInfo);

                Console.WriteLine("The time of frame capture:");
                Console.WriteLine(frameInfo.TimeStamp);

                Console.WriteLine("Acquisition time:");
                Console.WriteLine(frameInfo.Metrics.AcquisitionTime.Milliseconds + " ms");

                Console.WriteLine("Thermal throttling time:");
                Console.WriteLine(frameInfo.Metrics.ThrottlingTime.Milliseconds + " ms");

                Console.WriteLine("Transfer time:");
                var transferTime = frameInfo.Metrics.TransferTime;
                if (transferTime.HasValue)
                {
                    Console.WriteLine(transferTime.Value.Milliseconds + " ms");
                }
                else
                {
                    Console.WriteLine("Not available for this frame");
                }

                Console.WriteLine("Packet loss:");
                Console.WriteLine(frameInfo.Diagnostics.PacketLoss ? "yes" : "no");

                Console.WriteLine("Kernel compute time:");
                Console.WriteLine(frameInfo.Metrics.KernelComputeTime.Milliseconds + " ms");

                Console.WriteLine("Capture time:");
                Console.WriteLine(frameInfo.Metrics.CaptureTime.Milliseconds + " ms");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.ToString());
            return 1;
        }
        return 0;
    }
}

using System;
using System.Globalization;
using System.Threading;
using Microsoft.WindowsAPICodePack.Sensors;

namespace AmbientLightConsole
{
    internal static class Program
    {
        private static int Main()
        {
            try
            {
                using (var exitRequested = new ManualResetEventSlim(false))
                using (var ambientLight = new AmbientLightSensorReader())
                {
                    ConsoleCancelEventHandler cancelHandler = delegate(object sender, ConsoleCancelEventArgs args)
                    {
                        args.Cancel = true;
                        exitRequested.Set();
                    };

                    Console.CancelKeyPress += cancelHandler;

                    try
                    {
                        if (!ambientLight.HasAmbientLightSensor())
                        {
                            Console.WriteLine("No ambient light sensors detected.");
                            return 1;
                        }

                        Console.WriteLine("Initial ambient light readings:");
                        foreach (var reading in ambientLight.ReadAll())
                        {
                            Console.WriteLine(FormatReading("initial", reading));
                        }

                        ambientLight.ReadingChanged += delegate(object sender, AmbientLightReadingChangedEventArgs args)
                        {
                            Console.WriteLine(FormatReading("changed", args.Reading));
                        };

                        ambientLight.StartListening();

                        ThreadPool.QueueUserWorkItem(delegate
                        {
                            Console.ReadLine();
                            exitRequested.Set();
                        });

                        Console.WriteLine("Listening for ambient light changes. Press Enter or Ctrl+C to exit.");
                        exitRequested.Wait();
                    }
                    finally
                    {
                        Console.CancelKeyPress -= cancelHandler;
                    }
                }

                return 0;
            }
            catch (SensorPlatformException ex)
            {
                Console.Error.WriteLine("Sensor platform error: " + ex.Message);
                return 2;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Unexpected error: " + ex);
                return 3;
            }
        }

        private static string FormatReading(string label, AmbientLightReading reading)
        {
            var lux = reading.Lux.HasValue
                ? reading.Lux.Value.ToString("0.###", CultureInfo.InvariantCulture) + " lux"
                : "no light value";

            var sensorId = reading.SensorId.HasValue
                ? reading.SensorId.Value.ToString()
                : "unknown";

            return string.Format(
                CultureInfo.InvariantCulture,
                "[{0:O}] {1}: {2}; sensor=\"{3}\"; state={4}; id={5}",
                reading.Timestamp,
                label,
                lux,
                reading.SensorName,
                reading.State,
                sensorId);
        }
    }
}

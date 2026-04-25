using System;
using System.Collections.Generic;
using Microsoft.WindowsAPICodePack.Sensors;

namespace AmbientLightConsole
{
    internal sealed class AmbientLightSensorReader : IDisposable
    {
        private readonly SensorList<AmbientLightSensor> sensors;
        private bool listening;
        private bool disposed;

        public AmbientLightSensorReader()
        {
            sensors = SensorManager.GetSensorsByTypeId<AmbientLightSensor>();
        }

        public event Action<AmbientLightReading>? ReadingChanged;

        public int SensorCount
        {
            get
            {
                ThrowIfDisposed();
                return sensors.Count;
            }
        }

        public bool IsListening
        {
            get
            {
                ThrowIfDisposed();
                return listening;
            }
        }

        public bool HasSensor
        {
            get
            {
                ThrowIfDisposed();
                return sensors.Count > 0;
            }
        }

        public AmbientLightReading ReadCurrent()
        {
            ThrowIfDisposed();

            if (sensors.Count == 0)
            {
                throw new InvalidOperationException("No ambient light sensor was found.");
            }

            return ReadSensor(sensors[0], refresh: true);
        }

        public bool TryReadCurrent(out AmbientLightReading? reading)
        {
            ThrowIfDisposed();

            if (sensors.Count == 0)
            {
                reading = null;
                return false;
            }

            reading = ReadSensor(sensors[0], refresh: true);
            return true;
        }

        public IReadOnlyList<AmbientLightReading> ReadAll()
        {
            ThrowIfDisposed();

            var readings = new List<AmbientLightReading>(sensors.Count);
            foreach (var sensor in sensors)
            {
                readings.Add(ReadSensor(sensor, refresh: true));
            }

            return readings.AsReadOnly();
        }

        public void StartListening()
        {
            ThrowIfDisposed();

            if (sensors.Count == 0)
            {
                throw new InvalidOperationException("No ambient light sensor was found.");
            }

            if (listening)
            {
                return;
            }

            foreach (var sensor in sensors)
            {
                sensor.AutoUpdateDataReport = true;
                sensor.DataReportChanged += OnDataReportChanged;
            }

            listening = true;
        }

        public void StopListening()
        {
            ThrowIfDisposed();
            StopListeningCore();
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            StopListeningCore();

            disposed = true;
        }

        private void OnDataReportChanged(Sensor sensor, EventArgs args)
        {
            if (sensor is not AmbientLightSensor ambientLightSensor)
            {
                return;
            }

            ReadingChanged?.Invoke(ReadSensor(ambientLightSensor, refresh: false));
        }

        private static AmbientLightReading ReadSensor(AmbientLightSensor sensor, bool refresh)
        {
            if (refresh)
            {
                sensor.TryUpdateData();
            }

            var report = sensor.DataReport;
            var intensity = sensor.CurrentLuminousIntensity;

            return new AmbientLightReading(
                sensor.SensorId,
                GetSensorName(sensor),
                intensity == null ? (float?)null : intensity.Intensity,
                report == null ? DateTime.Now : report.TimeStamp,
                sensor.State);
        }

        private static string GetSensorName(AmbientLightSensor sensor)
        {
            if (!string.IsNullOrWhiteSpace(sensor.FriendlyName))
            {
                return sensor.FriendlyName;
            }

            if (!string.IsNullOrWhiteSpace(sensor.Description))
            {
                return sensor.Description;
            }

            return "Ambient light sensor";
        }

        private void StopListeningCore()
        {
            if (!listening)
            {
                return;
            }

            foreach (var sensor in sensors)
            {
                sensor.DataReportChanged -= OnDataReportChanged;
                sensor.AutoUpdateDataReport = false;
            }

            listening = false;
        }

        private void ThrowIfDisposed()
        {
            if (disposed)
            {
                throw new ObjectDisposedException(GetType().FullName);
            }
        }
    }

    internal sealed record AmbientLightReading(
        Guid? SensorId,
        string SensorName,
        float? Lux,
        DateTime Timestamp,
        SensorState State);
}

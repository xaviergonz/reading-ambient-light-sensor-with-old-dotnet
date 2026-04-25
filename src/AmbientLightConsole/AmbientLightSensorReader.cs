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

        public event EventHandler<AmbientLightReadingChangedEventArgs> ReadingChanged;

        public int SensorCount
        {
            get { return sensors.Count; }
        }

        public bool HasAmbientLightSensor()
        {
            ThrowIfDisposed();

            return sensors.Count > 0;
        }

        public IReadOnlyList<AmbientLightReading> ReadAll()
        {
            ThrowIfDisposed();

            var readings = new List<AmbientLightReading>();
            foreach (var sensor in sensors)
            {
                readings.Add(ReadSensor(sensor, refresh: true));
            }

            return readings.AsReadOnly();
        }

        public void StartListening()
        {
            ThrowIfDisposed();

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

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            if (listening)
            {
                foreach (var sensor in sensors)
                {
                    sensor.DataReportChanged -= OnDataReportChanged;
                }
            }

            disposed = true;
        }

        private void OnDataReportChanged(Sensor sensor, EventArgs args)
        {
            var ambientLightSensor = sensor as AmbientLightSensor;
            if (ambientLightSensor == null)
            {
                return;
            }

            var handler = ReadingChanged;
            if (handler != null)
            {
                handler(this, new AmbientLightReadingChangedEventArgs(ReadSensor(ambientLightSensor, refresh: false)));
            }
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

        private void ThrowIfDisposed()
        {
            if (disposed)
            {
                throw new ObjectDisposedException(GetType().FullName);
            }
        }
    }

    internal sealed class AmbientLightReading
    {
        public AmbientLightReading(
            Guid? sensorId,
            string sensorName,
            float? lux,
            DateTime timestamp,
            SensorState state)
        {
            SensorId = sensorId;
            SensorName = sensorName;
            Lux = lux;
            Timestamp = timestamp;
            State = state;
        }

        public Guid? SensorId { get; private set; }

        public string SensorName { get; private set; }

        public float? Lux { get; private set; }

        public DateTime Timestamp { get; private set; }

        public SensorState State { get; private set; }
    }

    internal sealed class AmbientLightReadingChangedEventArgs : EventArgs
    {
        public AmbientLightReadingChangedEventArgs(AmbientLightReading reading)
        {
            Reading = reading;
        }

        public AmbientLightReading Reading { get; private set; }
    }
}

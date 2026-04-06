using System;
using System.Threading;
using IRSDKSharper;
using ShiftBeep.Models;

namespace ShiftBeep
{
    public sealed class IRacingTelemetryReader : ITelemetryReader
    {
        private static readonly TelemetrySnapshot Disconnected =
            new TelemetrySnapshot(false, "", 0, 0f);

        private readonly IRacingSdk _sdk;
        private TelemetrySnapshot _latest = Disconnected;
        private string _carPath = "";

        public IRacingTelemetryReader()
        {
            _sdk = new IRacingSdk();
            _sdk.OnConnected    += () => { };
            _sdk.OnDisconnected += () => Interlocked.Exchange(ref _latest, Disconnected);
            _sdk.OnSessionInfo  += OnSessionInfo;
            _sdk.OnTelemetryData += OnTelemetryData;
            _sdk.Start();
        }

        private void OnSessionInfo()
        {
            try
            {
                var drivers = _sdk.Data?.SessionInfo?.DriverInfo?.Drivers;
                var idx     = _sdk.Data?.SessionInfo?.DriverInfo?.DriverCarIdx ?? 0;
                _carPath = drivers?[idx]?.CarPath ?? "";
            }
            catch { _carPath = ""; }
        }

        private void OnTelemetryData()
        {
            try
            {
                var rpm  = _sdk.Data.GetFloat("RPM");
                var gear = _sdk.Data.GetInt("Gear");
                Interlocked.Exchange(ref _latest,
                    new TelemetrySnapshot(true, _carPath, gear, rpm));
            }
            catch { }
        }

        public TelemetrySnapshot Read() => _latest;

        public void Dispose() => _sdk.Stop();
    }
}

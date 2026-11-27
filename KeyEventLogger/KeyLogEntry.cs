using System;

namespace KeyEventLogger
{
    // Tek bir tuş olayının kaydını tutan sınıf: zaman, olay türü ve tuş adı.
    public class KeyLogEntry
    {
        private DateTime time;
        private string eventType;
        private string keyName;

        public KeyLogEntry(DateTime time, string eventType, string keyName)
        {
            this.time = time;
            this.eventType = eventType;
            this.keyName = keyName;
        }

        public DateTime Time
        {
            get { return time; }
        }

        public string EventType
        {
            get { return eventType; }
        }

        public string KeyName
        {
            get { return keyName; }
        }

        // Kayıt formatı: [27.11.2026 14:05:31] KeyDown : A
        public override string ToString()
        {
            return "[" + time.ToString("dd.MM.yyyy HH:mm:ss") + "] " + eventType + " : " + keyName;
        }
    }
}
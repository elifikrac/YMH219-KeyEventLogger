using System;
using System.Collections;

namespace KeyEventLogger
{
    // Kayıt durumunu (başlat / durdur) ve alınan tuş kayıtlarını yöneten sınıf.
    // Sadece formun kendisine gelen tuş olaylarını kaydeder; başka programları dinlemez.
    public class KeyRecorder
    {
        private ArrayList entries;
        private bool isRecording;

        public KeyRecorder()
        {
            entries = new ArrayList();
            isRecording = false;
        }

        public bool IsRecording
        {
            get { return isRecording; }
        }

        // Toplam kayıt sayısı
        public int Count
        {
            get { return entries.Count; }
        }

        // İndeksleyici: recorder[i] ile i. kayda erişilir.
        public KeyLogEntry this[int index]
        {
            get { return (KeyLogEntry)entries[index]; }
        }

        public void Start()
        {
            isRecording = true;
        }

        public void Stop()
        {
            isRecording = false;
        }

        public void Clear()
        {
            entries.Clear();
        }

        // Kayıt açıksa yeni kaydı ekler ve geri döndürür, kapalıysa null döndürür.
        public KeyLogEntry Add(string eventType, string keyName)
        {
            if (!isRecording)
                return null;

            KeyLogEntry entry = new KeyLogEntry(DateTime.Now, eventType, keyName);
            entries.Add(entry);
            return entry;
        }
    }
}
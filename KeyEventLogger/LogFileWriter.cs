using System.IO;

namespace KeyEventLogger
{
    // Kayıtları yerel bir .txt dosyasına yazan sınıf.
    public static class LogFileWriter
    {
        // Kayıtları dosyaya yazar ve dosyanın tam yolunu döndürür.
        // Dosya yazılamazsa oluşan hata (exception) formda yakalanır.
        public static string Save(string fileName, KeyRecorder recorder)
        {
            string fullPath = Path.GetFullPath(fileName);

            StreamWriter writer = new StreamWriter(fullPath);
            writer.WriteLine("Key Event Logger - Tuş Kayıtları");
            writer.WriteLine("Toplam kayıt: " + recorder.Count);
            writer.WriteLine("----------------------------------------");
            for (int i = 0; i < recorder.Count; i++)
            {
                writer.WriteLine(recorder[i].ToString());
            }
            writer.Close();

            return fullPath;
        }
    }
}
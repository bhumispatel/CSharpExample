using System.IO;

public class FileInfoOperation
{
    public static void Main()
    {
        FileInfo fileInfo = new FileInfo("file.txt");
        FileStream fileToRead = fileInfo.Open(FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
        FileStream fileToWrite = fileInfo.Open(FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);

        StreamWriter sw = new StreamWriter(fileToWrite);
        sw.WriteLine("Hello World");
        sw.Close();

        StreamReader sr = new StreamReader(fileToRead);
        Console.WriteLine(sr.ReadToEnd());
        sr.Close();
        
        fileToRead.Close();
        fileToWrite.Close();
    }
}

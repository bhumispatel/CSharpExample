public class FileDownloadDelegate
{
    public delegate void DownloadFileHandler(string name);

    public static void DownloadFile(string name, DownloadFileHandler handler)
    {
        Console.WriteLine("Downloading file: " + name);
        Thread.Sleep(1000);
        handler(name);
    }
    public static void Main()
    {
        DownloadFile("file.txt", OnDownLoadComplete);
    }
    public static void OnDownLoadComplete(string name)
    {
        Console.WriteLine("Download complete: " + name);
    }
}
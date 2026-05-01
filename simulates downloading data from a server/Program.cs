// See https://aka.ms/new-console-template for more information
class Program
{
    static async Task Main()
    {
        Console.WriteLine("Start Downloading....");

        var cts = new CancellationTokenSource();
        var cancelTask = Task.Run(() => 
        {
            Console.ReadKey(true);
            cts.Cancel();
        });

        try
        {
            string result = await DownloadDataAsync(cts.Token);
            Console.WriteLine( result);
        }
        catch(OperationCanceledException)
        {
            Console.WriteLine("\ndownload was cancele");
        }
        Console.ReadKey();
    }
    private static async Task<string> DownloadDataAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(2000, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        return "Data downloaded";
    }
}

namespace POC_Hangfire
{
    public static class MyAsyncJob
    {
        public static void Execute(bool throwexception)
        {
            Thread.Sleep(5000);
            if (throwexception) throw new Exception("I'm an exception");
            Console.WriteLine("Hello from Hangfire!");
        }
    }
}

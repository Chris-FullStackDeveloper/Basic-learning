namespace AccessModifiers
{
    internal class Program
    {
        // public è un access modifier, e rende il membro accessibile da qualsiasi altra classe nel progetto ma non da progetti esterni.
        public static string publicString = string.Empty;
        // private rende il membro accessibile solo all'interno della classe in cui è dichiarato.
        private static string privateString = string.Empty;
        // internal rende il membro accessibile solo all'interno dello stesso assembly (progetto). Rispetto a public, è più restrittivo perchè non permette l'accesso da progetti esterni.
        internal static string internalString = string.Empty;
        // protected rende il membro accessibile solo all'interno della classe in cui è dichiarato e dalle classi derivate (sottoclassi).
        protected static string protectedString = string.Empty;
        int num = 0;

        // static void Main è il punto di ingresso dell'applicazione. Static indica che il metodo appartiene alla classe stessa piuttosto che a un'istanza della classe.
        static void Main(string[] args)
        {
            Console.WriteLine(publicString);
        }
    }
}

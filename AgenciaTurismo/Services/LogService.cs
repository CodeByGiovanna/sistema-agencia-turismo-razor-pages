namespace AgenciaTurismo.Services;

public class LogService
{
    private readonly string _arquivoLog;
    private readonly List<string> _memoria = new();
    private readonly object _lock = new();

    public Action<string> Registrar { get; }

    public LogService(IWebHostEnvironment env)
    {
        var pasta = Path.Combine(env.ContentRootPath, "Logs");
        Directory.CreateDirectory(pasta);
        _arquivoLog = Path.Combine(pasta, "operacoes.log");

        // multicast: uma chamada executa os três métodos em sequência
        Action<string> log = LogToConsole;
        log += LogToFile;
        log += LogToMemory;
        Registrar = log;
    }

    public IReadOnlyList<string> LogsEmMemoria
    {
        get { lock (_lock) return _memoria.ToList(); }
    }

    public string CaminhoArquivo => _arquivoLog;

    private static string Formatar(string mensagem) => $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {mensagem}";

    public void LogToConsole(string mensagem) => Console.WriteLine("[LOG CONSOLE] " + Formatar(mensagem));

    public void LogToFile(string mensagem)
    {
        lock (_lock) File.AppendAllText(_arquivoLog, Formatar(mensagem) + Environment.NewLine);
    }

    public void LogToMemory(string mensagem)
    {
        lock (_lock) _memoria.Add(Formatar(mensagem));
    }
}

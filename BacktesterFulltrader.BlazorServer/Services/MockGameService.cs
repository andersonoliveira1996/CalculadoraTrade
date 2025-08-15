using System.ComponentModel.DataAnnotations;

namespace Services;

public class MockGameService
{
    private readonly List<Game> _all;

    public MockGameService()
    {
        // A inicialização da lista agora está no construtor.
        // A instância de MockGameService já existe aqui, então podemos chamar o método.
        _all = new List<Game>
        {
            new Game{ Id=1, Campeonato="Brasileirão", Casa="Flamengo", Fora="Palmeiras", Placar="1–2",
                OddBack=GeraOddRandomica(), OddLay=GeraOddRandomica(), Resultado="green", Data=new DateTime(2025,8,13),
                Mercado = "Ambas Marcam"},

            new Game{ Id=2, Campeonato="La Liga", Casa="Real Madrid", Fora="Barcelona", Placar="0–0",
                OddBack=GeraOddRandomica(), OddLay=GeraOddRandomica(), Resultado="red", Data=new DateTime(2025,8,13),
                Mercado = "Match Odds Casa"},

            new Game{ Id=3, Campeonato="Premier League", Casa="Arsenal", Fora="Chelsea", Placar="2–1",
                OddBack=1.95, OddLay=1.92, Resultado="green", Data=new DateTime(2025,8,12),
                Mercado = "Over 0.5 HT"},

            new Game{ Id=4, Campeonato="Serie B", Casa="Araujo FC", Fora="Belinzona AC", Placar="2–2",
                OddBack=GeraOddRandomica(), OddLay=GeraOddRandomica(), Resultado="green", Data=new DateTime(2025,8,13),
                Mercado = "Over 0.5 FT"},
        };
    }

    public List<Game> GetByPeriodo(string periodo)
    {
        var today = new DateTime(2025, 8, 13);
        DateTime from = DateTime.MinValue;
        if (periodo == "Hoje") from = today;
        if (periodo == "Últimos 7 dias") from = today.AddDays(-6);
        if (periodo == "Últimos 30 dias") from = today.AddDays(-29);
        return _all.Where(g => g.Data.Date >= from.Date).OrderByDescending(g => g.Data).ToList();
    }

    public double GeraOddRandomica()
    {
        double max = 10; // Corrigido, max deve ser maior que min
        double min = 1.0;
        Random random = new Random();
        var oddRandom = random.NextDouble() * (max - min) + min;

        return Math.Round(oddRandom, 2); // Arredondado para 2 casas decimais para ser mais realista
    }
}

public class Game
{
    public int Id { get; set; }
    public string Campeonato { get; set; } = "";
    public string Casa { get; set; } = "";
    public string Fora { get; set; } = "";
    public string Placar { get; set; } = "";
    public double OddBack { get; set; }
    public double OddLay { get; set; }
    public string Resultado { get; set; } = "green"; // green|red
    public DateTime Data { get; set; }
    public string Mercado { get; set; } = "";
}
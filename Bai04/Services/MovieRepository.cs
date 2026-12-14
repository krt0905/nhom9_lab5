using System.Text.Json;
using Bai04.Models;

namespace Bai04.Services
{
    public sealed class MovieRepository
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private readonly string _moviesFilePath;
        private readonly string _postersDirectory;

        public MovieRepository()
        {
            string baseDir = AppContext.BaseDirectory;
            _moviesFilePath = Path.Combine(baseDir, "movies.json");
            _postersDirectory = Path.Combine(baseDir, "Posters");
        }

        public List<Movie> LoadMovies()
        {
            if (File.Exists(_moviesFilePath))
            {
                try
                {
                    string json = File.ReadAllText(_moviesFilePath);
                    var loaded = JsonSerializer.Deserialize<List<Movie>>(json);
                    if (loaded != null && loaded.Count > 0)
                    {
                        EnsurePostersExist(loaded);
                        return loaded;
                    }
                }
                catch
                {
                    // Fall back to default dataset if JSON file is corrupted.
                }
            }

            List<Movie> defaultMovies = CreateDefaultMovies();
            SaveMovies(defaultMovies);
            return defaultMovies;
        }

        public void SaveMovies(List<Movie> movies)
        {
            string json = JsonSerializer.Serialize(movies, JsonOptions);
            File.WriteAllText(_moviesFilePath, json);
        }

        private List<Movie> CreateDefaultMovies()
        {
            return new List<Movie>
            {
                new Movie
                {
                    Title = "Đào, phở và piano",
                    BasePrice = 45000m,
                    Rooms = new List<int> { 1, 2, 3 },
                    PosterPath = PosterGenerator.EnsureDefaultPoster(
                        _postersDirectory,
                        "dao_pho_va_piano.png",
                        "Đào, phở và piano",
                        "Lịch sử • Tình cảm • Chiến tranh",
                        Color.FromArgb(128, 28, 36),
                        Color.FromArgb(32, 18, 28))
                },
                new Movie
                {
                    Title = "Mai",
                    BasePrice = 100000m,
                    Rooms = new List<int> { 2, 3 },
                    PosterPath = PosterGenerator.EnsureDefaultPoster(
                        _postersDirectory,
                        "mai.png",
                        "Mai",
                        "Tâm lý • Tình cảm",
                        Color.FromArgb(148, 56, 86),
                        Color.FromArgb(36, 20, 48))
                },
                new Movie
                {
                    Title = "Gặp lại chị bầu",
                    BasePrice = 70000m,
                    Rooms = new List<int> { 1 },
                    PosterPath = PosterGenerator.EnsureDefaultPoster(
                        _postersDirectory,
                        "gap_lai_chi_bau.png",
                        "Gặp lại chị bầu",
                        "Hài hước • Gia đình • Xuyên không",
                        Color.FromArgb(24, 112, 128),
                        Color.FromArgb(18, 42, 68))
                },
                new Movie
                {
                    Title = "Tarot",
                    BasePrice = 90000m,
                    Rooms = new List<int> { 3 },
                    PosterPath = PosterGenerator.EnsureDefaultPoster(
                        _postersDirectory,
                        "tarot.png",
                        "Tarot",
                        "Kinh dị • Bí ẩn",
                        Color.FromArgb(52, 24, 92),
                        Color.FromArgb(14, 12, 26))
                }
            };
        }

        private void EnsurePostersExist(List<Movie> movies)
        {
            foreach (Movie movie in movies)
            {
                if (string.IsNullOrWhiteSpace(movie.PosterPath))
                {
                    continue;
                }

                bool isUrl = Uri.TryCreate(movie.PosterPath, UriKind.Absolute, out Uri? uri)
                             && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

                if (!isUrl && !File.Exists(movie.PosterPath))
                {
                    string safeName = string.Concat(movie.Title.Where(char.IsLetterOrDigit)) + ".png";
                    movie.PosterPath = PosterGenerator.EnsureDefaultPoster(
                        _postersDirectory,
                        safeName,
                        movie.Title,
                        "UIT Cinema",
                        Color.FromArgb(34, 62, 112),
                        Color.FromArgb(16, 22, 42));
                }
            }
        }
    }
}

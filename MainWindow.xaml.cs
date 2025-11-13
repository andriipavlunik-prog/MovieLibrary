using Microsoft.EntityFrameworkCore; 
using MovieLibrary.Models; 
using System.Linq; 
using System.Windows;
using System.Windows.Controls;

namespace MovieLibrary
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _context = new AppDbContext();

        public MainWindow()
        {
            InitializeComponent();
            _context.Database.EnsureCreated();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGenres();
            LoadDirectors();

            LoadMovies();
        }

        // Методи завантаження даних
        private void LoadMovies()
        {
            var movies = _context.Movies
                                 .Include(m => m.Genre)
                                 .Include(m => m.Director)
                                 .ToList();

            MoviesDataGrid.ItemsSource = movies;
        }

        // Завантажує жанри у випадаючі списки
        private void LoadGenres()
        {
            var genres = _context.Genres.OrderBy(g => g.Name).ToList();

            var allGenres = new Genre { GenreId = 0, Name = "Всі жанри" };
            genres.Insert(0, allGenres);

            CmbGenre.ItemsSource = genres;
            CmbFilterGenre.ItemsSource = genres;

            CmbGenre.SelectedValuePath = "GenreId";
            CmbFilterGenre.SelectedValuePath = "GenreId";
            CmbFilterGenre.SelectedIndex = 0;
        }

        // Завантажує режисерів у випадаючі списки
        private void LoadDirectors()
        {
            var directors = _context.Directors.OrderBy(d => d.Name).ToList();

            var allDirectors = new Director { DirectorId = 0, Name = "Всі режисери" };
            directors.Insert(0, allDirectors);

            CmbDirector.ItemsSource = directors;
            CmbFilterDirector.ItemsSource = directors;

            CmbDirector.SelectedValuePath = "DirectorId";
            CmbFilterDirector.SelectedValuePath = "DirectorId";
            CmbFilterDirector.SelectedIndex = 0;
        }

        // Обробники кнопок (CRUD)

        // Кнопка "Додати"
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text) ||
                string.IsNullOrWhiteSpace(TxtYear.Text) ||
                string.IsNullOrWhiteSpace(TxtRating.Text) ||
                CmbGenre.SelectedValue == null ||     
                CmbDirector.SelectedValue == null)    
            {
                MessageBox.Show("Будь ласка, заповніть всі поля та оберіть жанр і режисера!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newMovie = new Movie
                {
                    Title = TxtTitle.Text,
                    ReleaseYear = int.Parse(TxtYear.Text),
                    Rating = int.Parse(TxtRating.Text),

                    GenreId = (int)CmbGenre.SelectedValue,
                    DirectorId = (int)CmbDirector.SelectedValue
                };

                _context.Movies.Add(newMovie);
                _context.SaveChanges();

                LoadMovies();
                ClearForm();
            }
            catch (FormatException)
            {
                MessageBox.Show("У поля 'Рік' та 'Рейтинг' потрібно вводити лише цифри!", "Помилка формату", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Виникла помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Кнопка "Оновити"
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (MoviesDataGrid.SelectedItem is Movie selectedMovie)
            {
                var movieToUpdate = _context.Movies.Find(selectedMovie.MovieId);
                if (movieToUpdate != null)
                {
                    movieToUpdate.Title = TxtTitle.Text;
                    movieToUpdate.ReleaseYear = int.Parse(TxtYear.Text);
                    movieToUpdate.Rating = int.Parse(TxtRating.Text);
                    movieToUpdate.GenreId = (int)CmbGenre.SelectedValue;
                    movieToUpdate.DirectorId = (int)CmbDirector.SelectedValue;

                    _context.SaveChanges();

                    LoadMovies();
                    ClearForm();
                }
            }
        }

        // Кнопка "Видалити"
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MoviesDataGrid.SelectedItem is Movie selectedMovie)
            {
                var movieToDelete = _context.Movies.Find(selectedMovie.MovieId);
                if (movieToDelete != null)
                {
                    _context.Movies.Remove(movieToDelete);

                    _context.SaveChanges();

                    LoadMovies();
                    ClearForm();
                }
            }
        }

        // Логіка інтерфейсу

        // Кнопка "Очистити форму"
        private void BtnClearForm_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        // Метод для очищення полів форми
        private void ClearForm()
        {
            TxtMovieId.Text = "";
            TxtTitle.Text = "";
            TxtYear.Text = "";
            TxtRating.Text = "";
            CmbGenre.SelectedIndex = -1; 
            CmbDirector.SelectedIndex = -1;
            MoviesDataGrid.SelectedIndex = -1; 
        }

        // Цей метод спрацьовує, коли натискають на рядок у таблиці
        private void MoviesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MoviesDataGrid.SelectedItem is Movie selectedMovie)
            {
                TxtMovieId.Text = selectedMovie.MovieId.ToString();
                TxtTitle.Text = selectedMovie.Title;
                TxtYear.Text = selectedMovie.ReleaseYear.ToString();
                TxtRating.Text = selectedMovie.Rating.ToString();
                CmbGenre.SelectedValue = selectedMovie.GenreId;
                CmbDirector.SelectedValue = selectedMovie.DirectorId;
            }
        }

        // Додавання нових довідників

        // Кнопка "Зберегти Жанр"
        private void BtnAddGenre_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewGenre.Text))
            {
                MessageBox.Show("Введіть назву жанру!");
                return;
            }

            string genreName = TxtNewGenre.Text.Trim();
            var allGenres = _context.Genres.ToList();

            bool exists = allGenres.Any(g => g.Name.Trim().Equals(genreName, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                MessageBox.Show("Такий жанр вже існує!");
                return;
            }

            var newGenre = new Genre { Name = genreName };
            _context.Genres.Add(newGenre);
            _context.SaveChanges();

            LoadGenres();
            TxtNewGenre.Text = "";
            MessageBox.Show("Жанр успішно додано!");
        }

        // Кнопка "Зберегти Режисера"
        private void BtnAddDirector_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewDirector.Text))
            {
                MessageBox.Show("Введіть ім'я режисера!");
                return;
            }

            string directorName = TxtNewDirector.Text.Trim();
            var allDirectors = _context.Directors.ToList();

            bool exists = allDirectors.Any(d => d.Name.Trim().Equals(directorName, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                MessageBox.Show("Такий режисер вже існує!");
                return;
            }

            var newDirector = new Director { Name = directorName };
            _context.Directors.Add(newDirector);
            _context.SaveChanges();

            LoadDirectors();
            TxtNewDirector.Text = "";
            MessageBox.Show("Режисера успішно додано!");
        }

        // Логіка фільтрації 

        // Цей метод спрацьовує, коли змінюють значення у будь-якому з фільтрів
        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            IQueryable<Movie> query = _context.Movies
                                              .Include(m => m.Genre)
                                              .Include(m => m.Director);

            int selectedGenreId = (int?)CmbFilterGenre.SelectedValue ?? 0;
            int selectedDirectorId = (int?)CmbFilterDirector.SelectedValue ?? 0;

            if (selectedGenreId > 0)
            {
                query = query.Where(m => m.GenreId == selectedGenreId);
            }

            if (selectedDirectorId > 0)
            {
                query = query.Where(m => m.DirectorId == selectedDirectorId);
            }

            MoviesDataGrid.ItemsSource = query.ToList();
        }

        // Кнопка "Скинути фільтри"
        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            CmbFilterGenre.SelectedIndex = 0;
            CmbFilterDirector.SelectedIndex = 0;

            LoadMovies();
        }
    }
}


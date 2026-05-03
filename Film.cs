namespace TP_MODUL10_103022400044
{
    public class Film
    {
        public string Judul { get; set; }
        public string Sutradara { get; set; }
        public string Tahun { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }

        public Film(string judul, string sutradara, string tahun, string genre, double rating)
        {
            Judul = judul;
            Sutradara = sutradara;
            Tahun = tahun;
            Genre = genre;
            Rating = rating;
        }
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace pr1_1.Models
{
    public class EveningMovieViewModel
    {
        [Required(ErrorMessage = "Введите название фильма")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Введите жанр")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "Введите время начала")]
        [DataType(DataType.Time)]
        public DateTime StartTime { get; set; }
    }
}
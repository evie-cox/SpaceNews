using SpaceNews.api.Configuration;

namespace SpaceNews.api.Models;

public class PictureOfTheDayRequest
{
    /// <summary>
    /// Allows requesting the picture of the day for a given date
    /// </summary>
    [MinDate("1995-06-16")]
    [MaxDate]
    public DateTime? Date { get; set; }
}
namespace SpaceNews.api.Models;

public class PictureOfTheDayResponse
{
    /// <summary>
    /// The tile of the image
    /// </summary>
    public string? Title { get; init; }
    
    /// <summary>
    /// Describes the image_set or planet that the response illustrates, determined by the structured endpoint
    /// </summary>
    public string? Resource { get; init; }
    
    /// <summary>
    /// The supplied text explanation of the image
    /// </summary>
    public string? Explanation { get; init; }
    
    /// <summary>
    /// The URL of the APOD image or video of the day
    /// </summary>
    public string? Url { get; init; }
    
    /// <summary>
    /// Date of image
    /// </summary>
    public string? Date { get; init; }
}
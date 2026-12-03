using DustyPig.API.v3.MPAA;
using System.Collections.Generic;

namespace DustyPig.MediaMetadata;

public class Series
{
    public string? ImdbId { get; set; }

    public string? ImdbUrl { get; set; }

    public int? TvdbId { get; set; }

    public string? TvdbUrl { get; set; }

    public int? TmdbId { get; set; }

    public string? TmdbUrl { get; set; }

    public string? Title { get; set; }

    public int? Year { get; set; }

    public string? TvdbSlug { get; set; }

    public string? PosterUrl { get; set; }

    public string? BackdropUrl { get; set; }

    public List<string>? Genres { get; set; }

    public string? Overview { get; set; }

    public TVRatings? TVRating { get; set; }

    public bool CompleteMetadata()
    {
        this.Cleanup();
        if (ImdbId == null) return false;
        if (ImdbUrl == null) return false;
        if (TmdbId == null) return false;
        if (TmdbUrl == null) return false;
        if (TvdbId == null) return false;
        if (TvdbUrl == null) return false;
        if (Title == null) return false;
        if (Year == null) return false;
        if (TvdbSlug == null) return false;
        if (Genres == null) return false;
        if (Overview == null) return false;
        if (TVRating == null) return false;
        return true;
    }


}
